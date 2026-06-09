using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Management;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Windows.Forms;
using YiDaAutoWriteTagTool.Data;
using YiDaAutoWriteTagTool.Persenter;
using YiDaAutoWriteTagTool.Service;
using 控件缩放算法;

namespace YiDaAutoWriteTagTool
{
    public partial class Form1 : Form,IMainView
    {
        MainPersenter mainPersenter;
        TagTestPersenter tagTestPersenter;
        public Form1()
        {
            InitializeComponent();
            this.Text += "    V" + System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString();
                      
            InitSystemConfig();
        }

        public event EventHandler<LineConfig> StartProductLine;
        public event Action<string, LineConfig> OpenExcelFile;
        public event EventHandler StopProductLine;

        //显示INI配置
        public void InitSystemConfig()
        {
            int mode = Properties.Settings.Default.模式;
            int tagType = Properties.Settings.Default.标签类型;
            modeChange(mode);
            comb_mode.SelectedIndex = mode;
            comb_tagType.SelectedIndex = tagType;
            txt_productNum.Text = Properties.Settings.Default.额定数目.ToString();
            ckb_isLock.Checked = Properties.Settings.Default.锁Block;
        }
        //显示产线的IO状态
        public void ShowLineStatus(LineStatus lineStatus)
        {
            this.Invoke((MethodInvoker)delegate
            {
                if (lineStatus.LineId == LineId.LineA)
                {
                    lab_sys1_status.Text = lineStatus.SystemStatus;
                    if (lineStatus.TagInPlace) lab_sys1_check.Text = "标签到位";
                    else lab_sys1_check.Text = "标签未到位";                 
                }
                else
                {
                    lab_sys2_status.Text = lineStatus.SystemStatus;
                    if (lineStatus.TagInPlace) lab_sys2_check.Text = "标签到位";
                    else lab_sys2_check.Text = "标签未到位";                  
                }                
            });
        }

        //显示系统日志
        public void ShowSystemInfo(string info)
        {
            addLog(rtb_log, info);
        }
        //显示产线日志
        public void ShowLineWorkLog(LineId lineId, string message)
        {
            RichTextBox richTextBox = (lineId == LineId.LineA) ? rtb_sys1_log : rtb_sys2_log;
            addLog(richTextBox, message);
        }
        private void addLog(RichTextBox richTextBox, string message)
        {
            this.Invoke((MethodInvoker)delegate {
                if (richTextBox.Text.Length > 1000)
                {
                    richTextBox.Text = "";
                }
                richTextBox.AppendText(message);
                richTextBox.SelectionStart = richTextBox.Text.Length;
                richTextBox.ScrollToCaret();
            });

        }
        //显示烧录结果
        public void UpdateLineBurnInfo(BurnInfo burnInfo)
        {
            this.Invoke((MethodInvoker)delegate
            {
                if (burnInfo.LineId == LineId.LineA)
                {
                    txt_sys1_qr.Text = burnInfo.QRCode;
                    txt_sys1_uid.Text = burnInfo.Uid;
                    if (burnInfo.BurnResult)
                    {
                        btn_sys1_status.BackColor = Color.Green;
                        UpdateDataGridView(dgv_sys1_data, burnInfo);
                    }
                    else
                    {
                        btn_sys1_status.BackColor = Color.Red;                       
                    }
                    btn_sys1_status.Text = burnInfo.Message;
                }
                else
                {
                    txt_sys2_qr.Text = burnInfo.QRCode;
                    txt_sys2_uid.Text = burnInfo.Uid;
                    if (burnInfo.BurnResult)
                    {
                        btn_sys2_status.BackColor = Color.Green;
                        //更新datagridview
                        UpdateDataGridView(dgv_sys2_data, burnInfo);
                    }
                    else
                    {
                        btn_sys2_status.BackColor = Color.Red;
                    }
                    btn_sys2_status.Text = burnInfo.Message;
                }
            });
            
        }
        private void UpdateDataGridView(DataGridView dateGridview,BurnInfo burnInfo)
        {
            this.Invoke((MethodInvoker)delegate
            {
                int index=dateGridview.Rows.Count+1;
                dateGridview.Rows.Add(index,burnInfo.Uid,burnInfo.Url,burnInfo.DateTime,burnInfo.BurnResult);
            });
        }
        //显示生产数目
        public void UpdateProductNum(int sum, int sucNum, int failedNum)
        {
            this.Invoke((MethodInvoker)delegate
            {
                lab_sumNum.Text = sum.ToString();
                lab_sucNum.Text = sucNum.ToString();
                lab_failedNum.Text = failedNum.ToString();
            });
        }

        private WorkMode[] WorkModeList = new WorkMode[] {WorkMode.Test_Mode,WorkMode.ScanAndBurn_Mode,
        WorkMode.Burn_Mode,WorkMode.Check_Mode};
        private void btn_start_Click(object sender, EventArgs e)
        {
            try
            {
                LineConfig lineConfig = new LineConfig();
                int count= Convert.ToInt32(txt_productNum.Text);
                Properties.Settings.Default.标签类型 = comb_tagType.SelectedIndex;
                Properties.Settings.Default.模式 = comb_mode.SelectedIndex;
                Properties.Settings.Default.额定数目 = count;
                Properties.Settings.Default.锁Block = ckb_isLock.Checked;
                Properties.Settings.Default.Save();
                lineConfig.ProductMode = WorkModeList[comb_mode.SelectedIndex];
                lineConfig.TagType = Properties.Settings.Default.标签类型;
                lineConfig.IsLock = Properties.Settings.Default.锁Block;
                lineConfig.ProductNum = Properties.Settings.Default.额定数目;
                btn_start.Enabled = false;
                btn_stop.Enabled = true;
                configEnable(false);
                StartProductLine?.Invoke(this,lineConfig);
            }
            catch (Exception)
            {
                MessageBox.Show("产线配置错误");
            }
                   
        }
        private void btn_stop_Click(object sender, EventArgs e)
        {
            btn_start.Enabled = true;
            btn_stop.Enabled = false;
            configEnable(true);
            StopProductLine?.Invoke(this, null);
        }
        private void btn_openFile_Click(object sender, EventArgs e)
        {
            LineConfig lineConfig = new LineConfig();
            try
            {
                lineConfig.ProductNum = Convert.ToInt32(txt_productNum.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("请输入正确的额定数目");
                return;
            }
            lineConfig.ProductMode = WorkModeList[comb_mode.SelectedIndex];
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "打开";
            ofd.Filter = "CSV|*.csv";
            ofd.RestoreDirectory = true;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string fileName = Path.GetFileNameWithoutExtension(ofd.FileName);
                txt_fileName.Text = fileName;
                OpenExcelFile?.Invoke(ofd.FileName,lineConfig);
                btn_start.Enabled = true;
                dgv_sys1_data.Rows.Clear();
                dgv_sys2_data.Rows.Clear();
            }
        }
        private ProgressDialog _progressDialog;
        public void ShowProgressDialog(string msg, bool bEnable)
        {
            if (bEnable)
            {
                //弹出进度条
                _progressDialog = new ProgressDialog();
                _progressDialog.StartPosition = FormStartPosition.CenterParent;
                _progressDialog.setProgressTitle(msg);
                _progressDialog.ProgressDialogShow();
            }
            else
            {
                //关闭进度条
                if (_progressDialog != null)
                {
                    _progressDialog.Close();
                }
            }
        }      
        public void ShowWarnDialogAndStopSystem(string msg)
        {
            WarnDialog warnDialog = new WarnDialog(msg);
            warnDialog.StartPosition = FormStartPosition.CenterParent;
            if (warnDialog.ShowDialog() == DialogResult.OK)
            {
                //界面按钮状态复位
                this.Invoke((MethodInvoker)delegate
                {
                    btn_start.Enabled = true;
                    btn_stop.Enabled = false;
                    configEnable(true);
                });
               
            }
        }
        public void ShowWarnDialogAndExit(string msg)
        {
            WarnDialog warnDialog = new WarnDialog(msg);
            warnDialog.StartPosition = FormStartPosition.CenterParent;
            if (warnDialog.ShowDialog() == DialogResult.OK)
            {
                Application.Exit();
            }
        }
        public void ShowMessageBox(string msg)
        {
            MessageBox.Show(msg);
        }

        public void ShowLineWarnMsg(LineId lineId, string message)
        {
            this.Invoke((MethodInvoker)delegate
            {
                if (lineId==LineId.LineA)
                {
                    btn_sys1_status.Text=message;
                    btn_sys1_status.BackColor = Color.Red;
                }
                else
                {
                    btn_sys2_status.Text = message;
                    btn_sys2_status.BackColor = Color.Red;
                }
            });
        }

        private void comb_mode_SelectedIndexChanged(object sender, EventArgs e)
        {
            modeChange(comb_mode.SelectedIndex);
        }

        private void modeChange(int mode)
        {
            switch (mode)
            {
                case 0:
                    btn_openFile.Enabled = false;
                    btn_start.Enabled = true;
                    btn_stop.Enabled = false;
                    break;
                case 1:
                    btn_openFile.Enabled = true;
                    btn_start.Enabled = false;
                    btn_stop.Enabled = false;
                    break;
                case 2:
                    btn_openFile.Enabled = true;
                    btn_start.Enabled = false;
                    btn_stop.Enabled = false;
                    break;
                case 3:
                    btn_openFile.Enabled = false;
                    btn_start.Enabled = true;
                    btn_stop.Enabled = false;
                    break;
            }
        }

        private void configEnable(bool bEnable)
        {
            comb_mode.Enabled=bEnable;
            comb_tagType.Enabled = bEnable;
            txt_productNum.Enabled=bEnable;
            ckb_isLock.Enabled = bEnable;
        }


        WindowZoomer zoomer;
        private void Form1_Load(object sender, EventArgs e)
        {
            //控件屏幕自适应
            zoomer = new WindowZoomer(this, false);
            //速度慢的电脑会导致页面还没有生成完毕就初始化控件，导致报错，只能放在这里
            mainPersenter = new MainPersenter(this);
        }


    }
}
