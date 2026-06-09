using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiDaAutoWriteTagTool.Data
{
    public class BurnInfo
    {
        public BurnInfo()
        {
        }

        public BurnInfo(LineId lineId)
        {
            LineId = lineId;
        }

        public BurnInfo(string uid, string url, string dateTime, bool burnResult)
        {
            Uid = uid;
            Url = url;
            DateTime = dateTime;
            BurnResult = burnResult;
        }
        public LineId LineId { get; set; }
        public string QRCode {  get; set; }
        public string Uid {  get; set; }
        public string Url {  get; set; }
        public string DateTime {  get; set; }
        public bool BurnResult {  get; set; }
        public string Message {  get; set; }

    }
}
