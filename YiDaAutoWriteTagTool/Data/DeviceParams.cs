using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool.Data
{
    public class DeviceParams
    {
        public string ReaderIp {  get; set; }
        public string ReaderPort { get; set; }
        public string QRDeviceIp {  get; set; }
        public string QRDevicePort { get; set; }
        public int ReaderMode {  get; set; }
    }
}
