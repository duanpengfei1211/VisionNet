
using HslCommunication;
using HslCommunication.ModBus;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace Vision.Tool
{
    class ModbusTcpTool
    {
        /// <summary>
        /// ModbusTcpNet实例对象
        /// </summary>
        public static ModbusTcpNet modbusTcpNet;
        /// <summary>
        /// PLC IP
        /// </summary>
        public string IP { get; set; }

        /// <summary>
        /// PLC Port
        /// </summary>
        public int Port { get; set; }

        /// <summary>
        /// PLC是否链接
        /// </summary>
        public static bool IsConnected { get; set; }

        /// <summary>
        /// 注销
        /// </summary>
        /// <returns></returns>
        public bool Dispose() { return true; }

        /// <summary>
        /// 初始化PLC
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <returns></returns>
        public static bool Init(string ip, int port)
        {
            modbusTcpNet = new ModbusTcpNet();
            modbusTcpNet.IpAddress = ip;
            modbusTcpNet.Port = port;


            return true;
        }

        /// <summary>
        /// PLC链接
        /// </summary>
        /// <returns></returns>
        public static bool Connect(out string errMsg)
        {
            try
            {
                OperateResult operateResult = modbusTcpNet.ConnectServer();
                IsConnected = operateResult.IsSuccess;
                errMsg = operateResult.Message;
                modbusTcpNet.DataFormat = HslCommunication.Core.DataFormat.CDAB;
                return operateResult.IsSuccess;
            }
            catch (Exception ex)
            {
                errMsg = ex.Message;
                return false;
            }

        }
        /// <summary>
        /// PLC断开
        /// </summary>
        /// <returns></returns>
        public static bool Close(out string errMsg)
        {
            if (modbusTcpNet == null)
            {
                errMsg = "";
                return false;
            }
            try
            {
                OperateResult operateResult = modbusTcpNet?.ConnectClose();
                if (operateResult.IsSuccess)
                {
                    IsConnected = false;
                }
                errMsg = operateResult.Message;
                return operateResult.IsSuccess;
            }
            catch (Exception ex)
            {

                errMsg = ex.Message;
                return false;
            }


        }

        #region 数值读写
        /// <summary>
        /// PLC写Byte
        /// </summary>
        public static bool WriteByte(string address, byte value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC写Short
        /// </summary>
        public static bool WriteShort(string address, short value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC写INT
        /// </summary>
        public static bool WriteInt(string address, int value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }
        /// <summary>
        /// PLC写Float
        /// </summary>
        public static bool WriteFloat(string address, float value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }
        /// <summary>
        /// PLC写Double
        /// </summary>
        public static bool WriteDouble(string address, double value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC写Bool
        /// </summary>
        public static bool WriteBool(string address, bool value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }


        public static bool WriteString(string address, string value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC读Byte
        /// </summary>
        public static bool ReadByte(string address, out byte value, out string errMsg)
        {
            OperateResult<short> operateResult = modbusTcpNet.ReadInt16(address);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = (byte)operateResult.Content;
                return true;
            }
            else
            {
                value = 0;
                return false;
            }

        }



        /// <summary>
        /// PLC读Short
        /// </summary>
        public static bool ReadShort(string address, out short value, out string errMsg)
        {
            OperateResult<short> operateResult = modbusTcpNet.ReadInt16(address);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = 0;
                return false;
            }
        }

        /// <summary>
        /// PLC读Short
        /// </summary>
        public static bool ReadString(string address, ushort length, out string value, out string errMsg)
        {
            OperateResult<string> operateResult = modbusTcpNet.ReadString(address, (ushort)length);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = "";
                return false;
            }
        }


        /// <summary>
        /// PLC读INT
        /// </summary>
        public static bool ReadInt(string address, out int value, out string errMsg)
        {
            OperateResult<int> operateResult = modbusTcpNet.ReadInt32(address);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = 0;
                return false;
            }
        }

        /// <summary>
        /// PLC读Float
        /// </summary>
        public static bool ReadFloat(string address, out float value, out string errMsg)
        {
            OperateResult<float> operateResult = modbusTcpNet.ReadFloat(address);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = 0;
                return false;
            }
        }

        /// <summary>
        /// PLC读Double
        /// </summary>
        public static bool ReadDouble(string address, out double value, out string errMsg)
        {
            OperateResult<double> operateResult = modbusTcpNet.ReadDouble(address);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = 0;
                return false;
            }
        }

        /// <summary>
        /// PLC读Bool
        /// </summary>
        public static bool ReadBool(string address, out bool value, out string errMsg)
        {
            OperateResult<bool> operateResult = modbusTcpNet.ReadBool(address);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = false;
                return false;
            }
        }

        #endregion

        #region 数组读写
        /// <summary>
        /// PLC写Bytes
        /// </summary>
        public static bool WriteBytes(string address, byte[] value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC写Shorts
        /// </summary>
        public static bool WriteShorts(string address, short[] value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC写INTs
        /// </summary>
        public static bool WriteInts(string address, int[] value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC写Floats
        /// </summary>
        public static bool WriteFloats(string address, float[] value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC写Doubles
        /// </summary>
        public static bool WriteDoubles(string address, double[] value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC写Bools
        /// </summary>
        public static bool WriteBools(string address, bool[] value, out string errMsg)
        {
            OperateResult operateResult = modbusTcpNet.Write(address, value);
            errMsg = operateResult.Message;
            return operateResult.IsSuccess;
        }

        /// <summary>
        /// PLC读Bytes
        /// </summary>
        public static bool ReadBytes(string address, int lenth, out byte[] value, out string errMsg)
        {
            OperateResult<byte[]> result = modbusTcpNet.Read(address, (ushort)lenth);
            errMsg = result.Message;

            if (result.IsSuccess)
            {
                value = result.Content;   // 已经是 byte[]
                return true;
            }

            value = Array.Empty<byte>();
            errMsg = result.Message;
            return false;
        }
        /// <summary>
        /// PLC读Shorts
        /// </summary>
        public static bool ReadShorts(string address, int lenth, out short[] value, out string errMsg)
        {
            OperateResult<short[]> operateResult = modbusTcpNet.ReadInt16(address, (ushort)lenth);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = new short[0];
                return false;
            }
        }

        /// <summary>
        /// PLC读INTs
        /// </summary>
        public static bool ReadInts(string address, int lenth, out int[] value, out string errMsg)
        {
            OperateResult<int[]> operateResult = modbusTcpNet.ReadInt32(address, (ushort)lenth);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = new int[0];
                return false;
            }
        }
        /// <summary>
        /// PLC读Floats
        /// </summary>
        public static bool ReadFloats(string address, int lenth, out float[] value, out string errMsg)
        {
            OperateResult<float[]> operateResult = modbusTcpNet.ReadFloat(address, (ushort)lenth);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = new float[0];
                return false;
            }
        }

        /// <summary>
        /// PLC读Doubles
        /// </summary>
        public static bool ReadDoubles(string address, int lenth, out double[] value, out string errMsg)
        {
            OperateResult<double[]> operateResult = modbusTcpNet.ReadDouble(address, (ushort)lenth);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = new double[0];
                return false;
            }
        }

        /// <summary>
        /// PLC读Bools
        /// </summary>
        public static bool ReadBools(string address, int lenth, out bool[] value, out string errMsg)
        {
            OperateResult<bool[]> operateResult = modbusTcpNet.ReadBool(address, (ushort)lenth);
            errMsg = operateResult.Message;
            if (operateResult.IsSuccess)
            {
                value = operateResult.Content;
                return true;
            }
            else
            {
                value = new bool[0];
                return false;
            }
        }

        #endregion

    }
}
