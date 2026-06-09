using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool.Data
{
    public class LineStatus
    {
        public LineStatus(LineId line)
        {
            LineId = line;
        }

        public LineId LineId {  get; set; }
        public string SystemStatus {  get; set; }
        public bool SystemError {  get; set; }
        public string ErrorMessage {  get; set; }
        public bool TagInPlace {  get; set; }
        public bool QRInPlace {  get; set; }
        public int BurnResult {  get; set; }
       
    }
}
