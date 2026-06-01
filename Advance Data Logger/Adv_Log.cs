using AdvanceCalcSBPidx;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace Advance_Data_Logger
{
    public partial class Adv_Log : Form
    {
        public string Log { get; set; }
        public event PropertyChangedEventHandler? PropertyChanged;
        public Class1? API { get; set; } = null;

        public Adv_Log()
        {
            InitializeComponent();

            Txt_log.Text = string.Format("****{0}****\n", DateTime.Now.ToString("MM-dd-yyyy"));
            Log = string.Format("****{0}****\n", DateTime.Now.ToString("MM-dd-yyyy"));
        }

        public async void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (IsHandleCreated)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

                await Task.Run(() =>
                {
                    Txt_log.BeginInvoke(() =>
                    {
                        Txt_log.Text = Log;
                        Txt_log.SelectionStart = Txt_log.Text.Length;
                        Txt_log.ScrollToCaret();
                    });


                });
            }
        }

        private void Adv_Log_Load(object sender, EventArgs e)
        {
            Txt_log.Text = Log;
        }

        private void CloseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();

            if (Global_Variables.LogToolStripMenuItem is not null)
                Global_Variables.LogToolStripMenuItem.Checked = false;
        }

        private void Adv_Log_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Hide();

                if (Global_Variables.LogToolStripMenuItem is not null)
                    Global_Variables.LogToolStripMenuItem.Checked = false;
            }
        }

        private void SaveLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog save_file = new()
            {
                AddExtension = true,
                DefaultExt = ".txt",
                Filter = "Text File (*.txt)|*.txt",
                FilterIndex = 0
            };

            var save_result = save_file.ShowDialog();

            if (save_result == DialogResult.OK)
            {
                using StreamWriter sw = new(path: save_file.FileName, append: false, encoding: Encoding.UTF8);
                sw.WriteLine(Log);
            }
        }

        private void CopyAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(Txt_log.Text);
        }

        private void ClearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Txt_log.Text = string.Format("****{0}****\n", DateTime.Now.ToString("MM-dd-yyyy"));
            Log = string.Format("****{0}****\n", DateTime.Now.ToString("MM-dd-yyyy"));
        }

        private static void Dump_Data(int data_count, List<double> timeline, List<double>? channel, string channel_name)
        {
            if (data_count > 0)
            {
                string time_header = "Time";

                if (channel is null)
                {
                    time_header = channel_name;
                    channel_name = string.Empty;
                }

                string dump = $"\n{time_header}: {channel_name}\n";

                Task.Run(new Action(() =>
                {
                    if (channel is not null)
                    {
                        for (int i = 0; i < data_count; i++)
                        {
                            dump += $"{timeline[i]}: {channel[i]}\n";
                        }
                    }
                    else
                    {
                        for (int i = 0; i < data_count; i++)
                        {
                            dump += $"{timeline[i]}: \n";
                        }
                    }

                    Adv_Main.Write_Logs(dump, Global_Variables.Log_Form);
                }));
            }
        }

        private void Channel1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dump_Data(Global_Variables.Logger_Output.Timeline.Count, Global_Variables.Logger_Output.Timeline, Global_Variables.Logger_Output.Channel1, "Channel 1");
        }

        private void StreamBufferToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dump_Data(Global_Variables.Stream_Buffer_Timeline.ToArray().Length, Global_Variables.Stream_Buffer_Timeline.ToList(), Global_Variables.Stream_Buffer_Channel1.ToList(), "Stream Channel 1");
        }

        private void OpenFileLocationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Adv_Main.Open_File_Location($@"{Environment.CurrentDirectory}\{Global_Variables.Log_Folder}\");
        }

        private void Txt_log_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ContextMenuStrip1.Show(Cursor.Position);
            }
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(Txt_log.SelectedText.Length > 0 ? Txt_log.SelectedText : " ");
        }

        private void ClearAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearToolStripMenuItem.PerformClick();
        }

        private void RightClickCloseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseToolStripMenuItem.PerformClick();
        }

        private void APIDebugToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (API is not null)
            {
                foreach (string messsage in API.GetDebugMessage())
                {
                    Adv_Main.Write_Logs(messsage, Global_Variables.Log_Form);
                }
            }
        }
    }
}
