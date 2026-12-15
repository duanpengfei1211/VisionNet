using cszmcaux;
using DocumentFormat.OpenXml.Office.CustomDocumentInformationPanel;
using DocumentFormat.OpenXml.Wordprocessing;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision.Tool
{

    /// <summary>
    /// 正运动基础实用类---用于仿真模拟器基础练习使用
    /// </summary>
    public class zmcauxTool
    {
        private static readonly zmcauxTool _zmcauxTool = new zmcauxTool();
        public static zmcauxTool Instance
        {
            get
            {
                return _zmcauxTool;
            }
        }
        public IntPtr g_handle;         //链接返回的句柄，可以作为卡号
        public int nAxis = 0;           //轴号
        int[] axislist = { 0, 1, 2, 3 };

        /// <summary>
        /// 打开板卡
        /// </summary>
        /// <returns></returns>
        public int OnOpen()
        {
            try
            {
                if (g_handle != (IntPtr)0)
                {
                    OnClose();
                }
                return zmcaux.ZAux_FastOpen(2, "127.0.0.1", 1000, out g_handle);
            }
            catch (Exception ex)
            {
                return -1;

            }
        }
        /// <summary>
        /// 断开板卡
        /// </summary>
        public void OnClose()
        {
            try
            {
                zmcaux.ZAux_Close(g_handle);
                g_handle = (IntPtr)0;
            }
            catch (Exception ex)
            {


            }
        }

        /// <summary>
        /// 单轴移动
        /// </summary>
        /// <param name="dir">运动方向</param>
        /// <param name="step">寸动距离</param>
        /// <returns></returns>
        public int Single_Move(int dir, string step)
        {
            try
            {
                return zmcaux.ZAux_Direct_Single_Move(g_handle, nAxis, dir * Convert.ToSingle(step));
            }
            catch (Exception ex)
            {
                return -1;

            }
        }

        /// <summary>
        /// 获取当前轴运动完成状态
        /// </summary>
        /// <param name="runstate"></param>
        /// <returns></returns>
        public int GetIfIdle(ref int runstate)
        {
            try
            {
                return zmcaux.ZAux_Direct_GetIfIdle(g_handle, nAxis, ref runstate);
            }
            catch (Exception ex)
            {

                return -1;
            }

        }
        /// <summary>
        /// 获取当前轴运动完成状态
        /// </summary>
        /// <param name="runstate"></param>
        /// <returns></returns>
        /// <summary>
        /// 等待并获取轴停止状态（异步）
        /// </summary>
        /// <param name="NAxis">轴号</param>
        /// <param name="timeOut">超时时间（毫秒）</param>
        /// <returns>true: 在超时前停止了; false: 超时了还在动或读取异常</returns>
        public async Task<bool> GetIfIdleAsync(int NAxis, int timeOut)
        {
            try
            {
                // 使用你之前写的 WaitResultAsync（假设你已经在 TaskUtils 里加了它）
                // 条件：底层 API 读取的状态为 0 (Idle)
                bool isStopped = await TaskUtils.WaitResultAsync(
                    condition: () =>
                    {
                        int runstate = -1;
                        int ret = zmcaux.ZAux_Direct_GetIfIdle(g_handle, NAxis, ref runstate);
                        return ret == 0 && runstate == 0;
                    },
                    timeoutMs: timeOut
                );

                return isStopped;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// 获取当前轴点位
        /// </summary>
        /// <param name="runstate"></param>
        /// <returns></returns>
        public int GetDpos(ref float curpos)
        {
            try
            {
                return zmcaux.ZAux_Direct_GetDpos(g_handle, nAxis, ref curpos);
            }
            catch (Exception ex)
            {

                return -1;
            }
        }
        /// <summary>
        /// 获取当前轴点位
        /// </summary>
        /// <param name="runstate"></param>
        /// <returns></returns>
        public int GetDpos(int NAxis, ref float curpos)
        {
            try
            {
                return zmcaux.ZAux_Direct_GetDpos(g_handle, NAxis, ref curpos);
            }
            catch (Exception ex)
            {

                return -1;
            }
        }


        /// <summary>
        /// 获取当前轴移动速度
        /// </summary>
        /// <param name="runstate"></param>
        /// <returns></returns>
        public int GetVpSpeed(ref float curspeed)
        {
            try
            {
                return zmcaux.ZAux_Direct_GetVpSpeed(g_handle, nAxis, ref curspeed);
            }
            catch (Exception ex)
            {

                return -1;
            }

        }

        #region 获取单轴规划位置
        public double Axis_GetCmdPos(int nAxis)
        {
            //定义规划位置
            float prfPosf = 0;

            //读取规划位置
            int sRtn = zmcaux.ZAux_Direct_GetDpos(g_handle, nAxis, ref prfPosf);

            //返回规划位置
            return prfPosf;
        }
        #endregion
        //运动顺序：为了防止撞机，z轴先运动到安全位置，u轴运动，然后xy轴运动；xy运动到位，再z运动
        public void Move4D(double X, double Y, double Z,double R = 0)
        {

            //Z轴先到安全位置
            zmcaux.ZAux_Direct_Single_MoveAbs(g_handle, 2, (float)70);
            GetIfIdleAsync(2, 20);

            zmcaux.ZAux_Direct_Single_MoveAbs(g_handle, 3, (float)R);
            GetIfIdleAsync(3, 20);
            //运动X、Y轴
            zmcaux.ZAux_Direct_Single_MoveAbs(g_handle, 0, (float)X);
            zmcaux.ZAux_Direct_Single_MoveAbs(g_handle, 1, (float)Y);
            GetIfIdleAsync(0, 20);
            GetIfIdleAsync(1, 20);

            zmcaux.ZAux_Direct_Single_MoveAbs(g_handle, 2, (float)Z);
            GetIfIdleAsync(2, 20);


        }

        public async Task<bool> Move(double X, double Y, double Z=0,double R = 0)
        {
            zmcaux.ZAux_Direct_Single_MoveAbs(g_handle, 3, (float)R);
            GetIfIdleAsync(3, 100);
            //运动X、Y轴
            zmcaux.ZAux_Direct_Single_MoveAbs(g_handle, 0, (float)X);
            zmcaux.ZAux_Direct_Single_MoveAbs(g_handle, 1, (float)Y);
            GetIfIdleAsync(0, 100);
            GetIfIdleAsync(1, 100);

            if (Z==0)
            {
                return true;
            }
            //运动Z轴
            zmcaux.ZAux_Direct_Single_MoveAbs(g_handle, 2, (float)Z);
            GetIfIdleAsync(2, 100);
            return true;
            //int sta = zmcaux.ZAux_Direct_MoveAbs(g_handle,4, axislist,new float[] { (float)X, (float)Y, 0, (float)Z });
            //return sta == 0;
        }

        public async Task<bool> ZAux_Direct_Move(int[] piAxislist, float[] pfDposlist) 
        {
            try
            {
                zmcaux.ZAux_Direct_Move(g_handle, 4, piAxislist, pfDposlist);
                GetIfIdleAsync(0, 100);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }  
            
        }
        public async Task<bool> ZAux_Direct_MoveAbs(int[] piAxislist, float[] pfDposlist)
        {
            try
            {
                zmcaux.ZAux_Direct_MoveAbs(g_handle, 4, piAxislist, pfDposlist);
                GetIfIdleAsync(0, 100);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }

        }

        #region 设置轴的参数
        /// <summary>
        /// 设置轴对应的数据
        /// </summary>
        /// <returns></returns>
        public void SetAxisData(string units, string lspeed, string speed, string accel, string decel, string sramp)
        {
            //设置轴参数
            zmcaux.ZAux_Direct_SetAtype(g_handle, nAxis, 1);
            zmcaux.ZAux_Direct_SetUnits(g_handle, nAxis, Convert.ToSingle(units));
            zmcaux.ZAux_Direct_SetLspeed(g_handle, nAxis, Convert.ToSingle(lspeed));
            zmcaux.ZAux_Direct_SetSpeed(g_handle, nAxis, Convert.ToSingle(speed));
            zmcaux.ZAux_Direct_SetAccel(g_handle, nAxis, Convert.ToSingle(accel));
            zmcaux.ZAux_Direct_SetDecel(g_handle, nAxis, Convert.ToSingle(decel));
            zmcaux.ZAux_Direct_SetSramp(g_handle, nAxis, Convert.ToSingle(sramp));
        }

        #endregion



    }
}
