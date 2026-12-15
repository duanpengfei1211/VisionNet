using Cognex.VisionPro;
using Cognex.VisionPro.ImageFile;
using Cognex.VisionPro.ToolBlock;
using DocumentFormat.OpenXml.Vml.Office;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    class ImageTool
    {

        public static Lock m_Lock = new Lock();
        /// <summary>
        /// 根据路径返回VP可支持的图像格式
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static ICogImage returnIcogImage(string path)
        {
            CogImageFileTool tool = new CogImageFileTool();
            tool.Operator.Open(path, CogImageFileModeConstants.Read);
            tool.Run();
            return tool.OutputImage;
        }

        public static CogImage8Grey returnImage8Grey(string path)
        {
            CogImageFile imageFile = new CogImageFile();
            imageFile.Open(path, CogImageFileModeConstants.Read);
            ICogImage rawImage = imageFile[0];
            imageFile.Close();

            // 如果已经是灰度图，直接返回
            CogImage8Grey greyImage = rawImage as CogImage8Grey;
            if (greyImage != null)
                return greyImage;

            // 彩色图转为灰度强度图（x,y,width,height 全传 0 表示转换整张图）
            return CogImageConvert.GetIntensityImage(rawImage, 0, 0, 0, 0);
        }

        public static ICogImage ConvertBitToIcogImage(Bitmap bmp)
        {
            try
            {
                if (bmp == null) return null;

                // 判断图像格式，如果是彩色，用 CogImage24PlanarColor
                if (bmp.PixelFormat == PixelFormat.Format24bppRgb ||
                    bmp.PixelFormat == PixelFormat.Format32bppArgb)
                {
                    return new CogImage24PlanarColor(bmp);
                }
                // 如果是灰度，用 CogImage8Grey
                else
                {
                    return new CogImage8Grey(bmp);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("转换失败: " + ex.Message);
                return null;
            }
        }


        public static void showImage(CogRecordDisplay record, CogToolBlock vpp)
        {
            record.AutoFit = true;
            string str = "CogImageConvertTool1.OutputImage";
            var Vpp = vpp.CreateLastRunRecord();
            record.Record = Vpp.SubRecords[str];
        }

        public static void showImageByNumber(CogRecordDisplay record, CogToolBlock vpp,int Num)
        {
            record.AutoFit = true;
            record.Record = vpp.CreateLastRunRecord().SubRecords[Num];
        }

        public static void DispDetailLabelByList(CogRecordDisplay RecorDis, double X, double Y, string[] text, bool result, int size)
        {
            double x = X;
            double y = Y;
            for (int i = 0; i < text.Length; i++)
            {
                y += 80;
                CogGraphicLabel tempLab = new CogGraphicLabel();
                tempLab.Color = result == true ? CogColorConstants.Green : CogColorConstants.Red;
                tempLab.SetXYText(x, y, text[i] + "\r\n");
                tempLab.Rotation = 0;
                tempLab.Font = new Font("微软雅黑", size);
                tempLab.Alignment = CogGraphicLabelAlignmentConstants.TopLeft;
                RecorDis.StaticGraphics.Add(tempLab, "leftLab" + i);
            }

        }
        public static void DispDetailLabel(CogRecordDisplay RecorDis, double X, double Y, string text, bool result, int size)
        {
            CogGraphicLabel tempLab = new CogGraphicLabel();
            tempLab.Color = result == true ? CogColorConstants.Green : CogColorConstants.Red;
            tempLab.SetXYText(X, Y, text + "\r\n");
            tempLab.Rotation = 0;
            tempLab.Font = new Font("微软雅黑", size);
            tempLab.Alignment = CogGraphicLabelAlignmentConstants.TopLeft;
            RecorDis.StaticGraphics.Add(tempLab, "leftLab");

        }

        /// <summary>
        /// 新保存原图
        /// </summary>
        /// <param name="rootPath">图片根目录</param>
        /// <param name="strResult">运行结果</param>
        /// <param name="nStationIndex">工位序号</param>
        /// <param name="nTriggerIndex">触发位置序号</param>
        /// <param name="iCogImage">图片</param>
        /// <param name="strSN">图片SN，默认空缺</param>
        public static void SaveOriImage(string rootPath, ICogImage iCogImage, string imgName = null)
        {
            try
            {
                lock (m_Lock)
                {
                    rootPath = Path.Combine(rootPath, DateTime.Now.ToString("yyyy年MM月dd日"));
                    if (!Directory.Exists(rootPath)) //判断文件夹是否存在
                    {
                        Directory.CreateDirectory(rootPath);//创建文件夹
                    }
                    //原图文件目录
                    string fileDirPath = Path.Combine(rootPath, "原图");
                    if (!Directory.Exists(fileDirPath))//判断文件夹是否存在
                    {
                        Directory.CreateDirectory(fileDirPath);//创建文件夹
                    }
                    string strImageName = Path.Combine(fileDirPath, imgName + ".bmp");
                    CogImageFile cogImagefileWrite = new CogImageFile();
                    cogImagefileWrite.Open(strImageName, CogImageFileModeConstants.Write);
                    cogImagefileWrite.Append(iCogImage);
                    cogImagefileWrite.Close();
                    GC.Collect();
                }
            }
            catch { }
        }


    }
}
