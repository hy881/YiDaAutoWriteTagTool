using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool.Data
{
    public class BurnParams
    {
        public BurnParams(string key, bool bLock)
        {
            Key = key;
            this.bLock = bLock;
        }

        public string Key {  get; set; }
        public bool bLock {  get; set; }
    }
}
