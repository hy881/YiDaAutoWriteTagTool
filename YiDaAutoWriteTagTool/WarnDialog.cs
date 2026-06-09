using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YiDaAutoWriteTagTool
{
    public partial class WarnDialog : Form
    {
        public WarnDialog(string info)
        {
            InitializeComponent();
            labWarnInfo.Text = info;
            AdjustLayout();
        }
        private const int MaxTextWidth = 400;
        private const int PaddingSize = 20;
        private void AdjustLayout()
        {
            // 测量文字实际大小
            Size textSize = TextRenderer.MeasureText(
                labWarnInfo.Text,
                labWarnInfo.Font,
                new Size(MaxTextWidth, int.MaxValue),
                TextFormatFlags.WordBreak);

            // 设置 Label 尺寸
            labWarnInfo.Size = textSize;
            labWarnInfo.Left = (MaxTextWidth + PaddingSize * 2 - labWarnInfo.Width) / 2;
            labWarnInfo.Top = PaddingSize;

            // 按钮位置（底部居中）
            btnCancel.Top = labWarnInfo.Bottom + PaddingSize;
            btnCancel.Left = (MaxTextWidth + PaddingSize * 2 - btnCancel.Width) / 2;

            // 窗体大小
            this.ClientSize = new Size(MaxTextWidth + PaddingSize * 2, btnCancel.Bottom + PaddingSize);
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
