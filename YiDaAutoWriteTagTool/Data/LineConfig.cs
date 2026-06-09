using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YiDaAutoWriteTagTool.Service;

namespace YiDaAutoWriteTagTool.Data
{
    public class LineConfig
    {
        public WorkMode ProductMode { get; set; }
        public int TagType { get; set; }
        public bool IsLock { get; set; }
        public int ProductNum { get; set; }
        public string Key { get; set; }
        public string CrcKey { get; set; }
        public string PrivateKey { get; set; }
    }
}
