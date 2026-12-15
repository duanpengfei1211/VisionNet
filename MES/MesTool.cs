using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Vision.MES;
namespace Vision.Tool
{
    /// <summary>
    /// MES工具类
    /// </summary>
    class MesTool
    {
        /// <summary>
        /// 临时存储配置文件参数
        /// </summary>
        public static Dictionary<string, recipe_itemsList> MachineDataMap = new Dictionary<string, recipe_itemsList>();
        public static List<MachineDataModel> MachineDateMap = new List<MachineDataModel>();
        /// <summary>
        /// 上传机台状态-测试
        /// </summary>
        /// <param name="MachineStatus"></param>
        public static bool AddMachineStatus(string MachineStatus, int Error_Code, string Desccription)
        {
            try
            {
                string mesUrlConfigKey = SettingConfig.MesFile.GetItemValue("baseType", "MesGoDataPath");
                //JObject jb = new JObject();
                //jb.Add("cmd", "Device_Heart_Beat");
                //jb.Add("device_id", "MYJ-2010");
                //jb.Add("status", MachineStatus);
                //jb.Add("error_code", "0");

                //JObject array = new JObject();
                //array.Add("device_id", "CNC-001");
                //array.Add("error_code", Error_Code);
                //array.Add("description", Desccription);
                //jb.Add("errors", array);

                MahchineStatusData data = new MahchineStatusData();
                data.cmd = "Device_Heart_Beat";
                data.device_id = SettingConfig.MesFile.GetItemValue("baseType", "device_id");
                data.status = MachineStatus;
                data.error_code = "0";

                StatusError error = new StatusError();
                error.device_id = "CNC-001";
                error.error_code = Error_Code;
                error.description = Desccription;
                data.errors = new List<StatusError>
                {
                    error
                };

                string jsonData = JSONTool.ConvertToJSON(data);

                LogTool.AddMahcineLog($"上传机台状态(Send):{jsonData}");
                string result = RequestTool.PostSend(mesUrlConfigKey, jsonData);
                LogTool.AddMahcineLog($"上传机台状态(Return):{result}");
                JObject res = JObject.Parse(result);
                string a = res["result"].ToString();
                if (Convert.ToBoolean(a))
                {
                    LogTool.AddMahcineLog(mesUrlConfigKey + "：MES返回上传机台数据成功");
                    return true;
                }
                LogTool.AddMahcineLog(mesUrlConfigKey + "MES返回上传机台数据失败");
                return false;

            }
            catch (Exception ex)
            {
                return false;

            }
        }
        /// <summary>
        /// 上传机台报警信息
        /// </summary>
        /// <param name="errorResult"></param>
        /// <returns></returns>
        public static bool AddMahcineErrorData(string errorResult)
        {
            try
            {
                //是否启用MES
                if (!Convert.ToBoolean(SettingConfig.MesFile.GetItemValue("baseType", "UseMes")))
                {
                    LogTool.AddMahcineLog($"MES上传已关闭,默认不上传报警数据");
                    return true;
                }
                else
                {
                    string mesUrlConfigKey = SettingConfig.MesFile.GetItemValue("baseType", "MesGoDataPath");
                    JObject jb = new JObject();
                    jb.Add("cmd", "MACHINE_ALARM_MESSAGE");
                    jb.Add("ipn", SettingConfig.MesFile.GetItemValue("baseType", "ipn"));
                    jb.Add("machine_no", SettingConfig.MesFile.GetItemValue("baseType", "machine_no"));
                    jb.Add("line", SettingConfig.MesFile.GetItemValue("baseType", "line"));
                    jb.Add("station_name", SettingConfig.MesFile.GetItemValue("baseType", "station_name"));
                    jb.Add("op", SettingConfig.MesFile.GetItemValue("baseType", "op"));
                    jb.Add("result", errorResult);

                    string jsonData = JSONTool.ConvertToJSON(jb);

                    LogTool.AddMahcineLog($"上传机台报警信息(Send):{jsonData}");
                    string result = RequestTool.PostSend(mesUrlConfigKey, jsonData);
                    LogTool.AddMahcineLog($"上传机台报警信息(Return):{result}");
                    JObject res = JObject.Parse(result);
                    string Code = Convert.ToString(res["code"]);
                    if (Code == "200")
                    {
                        LogTool.AddMahcineLog(mesUrlConfigKey + "：MES返回上传机台报警信息成功");
                        return true;
                    }
                    LogTool.AddMahcineLog(mesUrlConfigKey + "MES返回上传机台报警信息失败");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogTool.AddMahcineLog($"上传MES机台报警信息异常:{ex.Message}");
                return false;
            }
        }
        /// <summary>
        /// SN过站校验
        /// </summary>
        /// <returns></returns>

        public static bool CheckSNGo(string Sn)
        {
            try
            {
                string mesUrlConfigKey = SettingConfig.MesFile.GetItemValue("baseType", "MesGoDataPath");
                JObject data = new JObject();
                data.Add("cmd", "SN_STATION_CHECK");
                data.Add("sn", Sn);
                data.Add("station_name", SettingConfig.MesFile.GetItemValue("baseType", "station_name"));
                data.Add("machine_no", SettingConfig.MesFile.GetItemValue("baseType", "machine_no"));


                string jsonData = JSONTool.ConvertToJSON(data);

                LogTool.AddMahcineLog($"上传SN过站校验数据(Send):{jsonData}");
                string result = RequestTool.PostSend(mesUrlConfigKey, jsonData);
                LogTool.AddMahcineLog($"上传SN过站校验数据(Return):{result}");
                JObject res = JObject.Parse(result);
                string Code = Convert.ToString(res["code"]);
                if (Code == "200")
                {
                    LogTool.AddMahcineLog(mesUrlConfigKey + ": MES返回上传SN过站校验数据成功");
                    return true;
                }
                LogTool.AddMahcineLog(mesUrlConfigKey + ": MES返回上传SN过站校验数据失败");
                return false;
            }
            catch (Exception ex)
            {
                LogTool.AddMahcineLog($"上传MES过站SN校验数据异常{ex.Message}");
                return false;
            }
        }

        ///// <summary>
        ///// 获取机台设备下发参数 （上下限数据--）通过MES
        ///// </summary>
        ///// <returns></returns>
        //public static async Task<bool> GetMachineDataByMesAsync(bool isSave = false)
        //{
        //    try
        //    {
        //        MachineDataMap.Clear();
        //        string mesUrlConfigKey = SettingConfig.MesFile.GetItemValue("baseType", "MesGoDataPath");
        //        JObject data = new JObject();
        //        data.Add("cmd", "QUERY_RECORD");
        //        data.Add("p", "GetMachineRecipe");
        //        data.Add("machine_no", SettingConfig.MesFile.GetItemValue("baseType", "machine_no"));
        //        string jsonData = JSONTool.ConvertToJSON(data);

        //        LogTool.AddMahcineLog($"获取机台参数(Send):{jsonData}");
        //        string result = RequestTool.PostSend(mesUrlConfigKey, jsonData);
        //        LogTool.AddMahcineLog($"获取机台参数(Return):{result}");
        //        var doc = JsonDocument.Parse(result);
        //        if (doc.RootElement.GetProperty("code").GetInt32() == 200)
        //        {
        //            if (doc.RootElement.TryGetProperty("data", out JsonElement dataElement))
        //            {
        //                var list = JsonConvert.DeserializeObject<List<MachineDataModel>>(dataElement.GetRawText());
        //                MachineDateMap.Clear();
        //                if (list != null)
        //                {
        //                    MachineDateMap.AddRange(list);
        //                }
        //                LogTool.AddMahcineLog("解析下发参数数据成功");
        //                return true;
        //            }
        //            else
        //            {
        //                LogTool.AddMahcineLog("解析下发参数数据失败");
        //                return false;
        //            }
        //        }
        //        LogTool.AddMahcineLog(mesUrlConfigKey + ": MES返回获取机台参数数据失败");
        //        return false;
        //    }
        //    catch (Exception ex)
        //    {
        //        LogTool.AddMahcineLog($"MES返回获取机台参数数据失败:{ex.Message}");
        //        return false;
        //    }

        //}


        ///// <summary>
        ///// 参数对比
        ///// </summary>
        ///// <param name="baseData">基准数据</param>
        ///// <param name="mesData">MES服务器给的数据</param>
        //public static void CompareDataMethod(Dictionary<string, PlcParamMap> baseData, List<MachineDataModel> mesData)
        //{
        //    try
        //    {
        //        List<NeedUpdateParam> updateParamList = new List<NeedUpdateParam>();
        //        for (int i = 0; i < mesData.Count; i++)
        //        {
        //            string key = mesData[i].interval_type;
        //            if (baseData.ContainsKey(key))
        //            {
        //                if (mesData[i].recipe_items.max_value != baseData[key].max_value && (baseData[key].max_value != null && mesData[i].recipe_items.max_value != null)) //上限
        //                {
        //                    updateParamList.Add(new NeedUpdateParam(key, baseData[key].max_value, mesData[i].recipe_items.max_value, "max_value", baseData[key].Address2));
        //                }
        //                if (mesData[i].recipe_items.min_value != baseData[key].min_value && (baseData[key].min_value != null && mesData[i].recipe_items.min_value != null))//下限
        //                {
        //                    updateParamList.Add(new NeedUpdateParam(key, baseData[key].min_value, mesData[i].recipe_items.min_value, "min_value", baseData[key].Address3));
        //                }
        //                if (mesData[i].recipe_items.value != baseData[key].value && (baseData[key].value != null && mesData[i].recipe_items.value != null))//标准值
        //                {
        //                    updateParamList.Add(new NeedUpdateParam(key, baseData[key].value, mesData[i].recipe_items.value, "value", baseData[key].Address));
        //                }
        //            }
        //        }

        //        if (updateParamList.Count > 0)
        //        {
        //            PlcAddressMap.GetInstance(true);
        //            ShowDataLog(updateParamList);
        //        }


        //    }
        //    catch (Exception ex)
        //    {
        //        LogTool.AddMahcineLog($"下发参数对比失败:{ex.Message}");

        //    }
        //}

        ///// <summary>
        ///// 显示修改参数日志和同步修改配置文件XML
        ///// </summary>
        ///// <param name="updateParamList"></param>
        //public static void ShowDataLog(List<NeedUpdateParam> updateParamList)
        //{
        //    try
        //    {
        //        if (updateParamList.Count == 0)
        //        {
        //            return;
        //        }
        //        StringBuilder str = new StringBuilder();
        //        foreach (var item in updateParamList)
        //        {
        //            str.AppendLine($"[上下限类型:{item.interval_type},被修改对象:{item.name},旧值:{item.old_value},新值:{item.new_value},下发地址:{item.Address}]");
        //            FileTool.UpdateMaxValue(item.interval_type, item.name, item.new_value);
        //        }
        //        PlcAddressMap.GetInstance(true);
        //        LogTool.AddMahcineLog(str.ToString());
        //    }
        //    catch (Exception ex)
        //    {
        //        LogTool.AddMahcineLog($"保存修改配置数据异常:{ex.Message}");

        //    }
        //}
    }
    /// <summary>
    /// 机台状态结构体
    /// </summary>
    public class MahchineStatusData
    {
        public string cmd { set; get; }
        public string device_id { set; get; }
        public string status { set; get; }
        public string error_code { set; get; }
        public List<StatusError> errors { set; get; }


    }
    /// <summary>
    /// 错误信息结构体
    /// </summary>
    public class StatusError
    {
        /// <summary>
        /// 机台号
        /// </summary>
        public string device_id { set; get; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public int error_code { set; get; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string description { set; get; }
    }
}
