using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vision
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (Mutex.TryOpenExisting("Vision", out Mutex mutex))
            {
                MessageBox.Show("已运行程序,请不要重复运行!");
                Application.Exit();
                return;
            }
            mutex = new Mutex(true, "Vision");
            Application.Run(MainForm.GetInstance());
        }
    }
}
