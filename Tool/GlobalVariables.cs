using Cognex.VisionPro;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vision.Tool
{
    public class GlobalVariables
    {
        public static int balidIndex = 0;
        public static ICogImage BalidImge = null;

        public static ConcurrentDictionary<int, bool> AxisIdleStatus = new ConcurrentDictionary<int, bool>();
    }
}
