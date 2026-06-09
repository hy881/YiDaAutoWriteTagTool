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
    public partial class ProgressDialog : Form
    {
        public ProgressDialog()
        {
            InitializeComponent();
            this.TopMost = true;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        public void setProgressTitle(string title)
        {
            if (this.InvokeRequired)
            {
                progressBar1.Invoke(new Action<string>(setProgressTitle), title);
            }
            else
            {
                lab_title.Text = title;
            }
        }

        public void ProgressDialogShow()
        {
            if (this.InvokeRequired)
            {
                progressBar1.Invoke(new Action(ProgressDialogShow));
            }
            else
            {
                this.Show();
            }
        }

        public void ProgressDialogClose()
        {
            if (this.InvokeRequired)
            {
                this.progressBar1.Invoke(new Action(ProgressDialogClose));
            }
            else
            {
                this.Close();
            }
        }
    }
}
