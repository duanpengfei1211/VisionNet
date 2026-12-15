using CLongConfig;
using Vision.Tool;
using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision
{
    public partial class BaseSettiingPage : UIPage
    {
        public string baseConfigKey;
        public string baseConfigTypeKey;
        public BaseSettiingPage(string baseConfigKey, string baseConfigTypeKey)
        {
            this.baseConfigKey = baseConfigKey;
            this.baseConfigTypeKey = baseConfigTypeKey;

            InitializeComponent();
            InitData(baseConfigKey, baseConfigTypeKey);

            uiDataGridView1.Enabled = true;
        }

        /// <summary>
        /// 初始化数据表格
        /// </summary>
        /// <param name="baseKey"></param>
        /// <param name="baseConfigKey"></param>
        public void InitData(string baseKey, string baseConfigKey)
        {
            try
            {
                //清空数据表内容
                uiDataGridView1.AutoGenerateColumns = false;
                uiDataGridView1.DataSource = null;
                //CLongConfigManager.GetFile(baseKey).GetSection(baseConfigKey).itemMap.Values.ToList();
                //只有第一次是从文件加载数据，后面都是从内存中加载数据，当用户在uiDataGridView1修改数据时，修改的是内存中itemMap的数据,
                //如果没有点击保存按钮,会有个bug，最终表格始终显示的是修改后的数据，但是它除了第一次后都是从内存中itemMap中拿数据
                //就算重新刷新表格，表格数据还是修改后的，除非重新打开上位机软件
                //修改方法，新建可以接收配置文件数据类，把配置文件的数据全部复制在BaseSettingParamter中，这样用户修改uiDataGridView1值时,软件
                //修改的是BaseSettingParamter中的值，而不是内存中itemMap的值
                //最后在保存数据的时候，再通过SaveConfigBtn_Click中写的代码去重新保存数据
                //
                //uiDataGridView1.DataSource = CLongConfigManager.GetFile(baseKey).GetSection(baseConfigKey).itemMap.Values.ToList();
                var dataList = CLongConfigManager.GetFile(baseKey).GetSection(baseConfigKey).itemMap.Values.Select(x => new BaseSettingParamter
                {
                    itemKey = x.itemKey,
                    itemName = x.ItemName,
                    itemValue = x.ItemValue,
                    DefaultValue = x.defaultValue,
                    ItemInfo = x.ItemInfo
                }).ToList();

                uiDataGridView1.DataSource = dataList;
            }
            catch (Exception ex)
            {
                LogTool.AddMahcineLog($"导入配置信息异常{ex.Message}");

            }

        }

        private void SaveConfigBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (baseConfigKey != null && baseConfigKey != "" && this.ShowAskDialog("是否确认更新该配置文件下的所有配置类型与配置项"))
                {

                    var section = CLongConfigManager
                        .GetFile(baseConfigKey)
                        .GetSection(baseConfigTypeKey);

                    var list = uiDataGridView1.DataSource as List<BaseSettingParamter>;
                    if (list == null) return;


                    StringBuilder logBuilder = new StringBuilder();
                    foreach (var view in list)
                    {
                        if (section.itemMap.TryGetValue(view.itemKey, out var item))
                        {
                            //修改数据,数据不一致时再去执行修改
                            if (item.itemValue != view.itemValue)
                            {
                                item.itemValue = view.itemValue; //  写回原始对象
                            }
                            //每次保存数据时都记录日志，方便追踪数据修改情况
                            logBuilder.AppendLine(
                                       $"[Key={view.itemKey}," +
                                       $"Name={view.itemName}, " +
                                       $"Value={view.itemValue}, " +
                                       $"Default={view.DefaultValue}, " +
                                       $"Info={view.ItemInfo}]");
                        }
                    }
                    logBuilder.AppendLine();
                    CLongConfigManager.UpdateConfigFile(baseConfigKey);
                    LogTool.AddMahcineLog($"保存数据:{logBuilder.ToString()}");
                    this.ShowInfoNotifier("配置更新成功!");
                    LogTool.AddMahcineLog("配置更新成功");
                }
            }
            catch (Exception ex)
            {
                LogTool.AddMahcineLog($"更新配置文件失败:{ex.Message}");
            }

        }
    }
    /// <summary>
    /// 存放从配置文件获取的数据，当作副本
    /// </summary>
    public class BaseSettingParamter
    {
        public string itemKey { set; get; }
        public string itemName { set; get; }
        public string itemValue { set; get; }
        public string DefaultValue { set; get; }
        public string ItemInfo { set; get; }
    }
}
