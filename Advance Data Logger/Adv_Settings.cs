using AdvanceCalcSBPidx;
using System.IO;
using System.IO.Compression;
using System.Runtime.Serialization.Formatters.Binary;
using Label = System.Windows.Forms.Label;

namespace Advance_Data_Logger
{
    public partial class Adv_Settings : Form
    {
        public Data_Logger_Config New_Config { get; set; } = new();
        public ConfigData API_Config_Data { get; set; } = new();
        public int Tab { get; set; } = 0;

        private readonly Class1 Data_Logger;

        public Adv_Settings(Class1 data_logger, Data_Logger_Config current_Config, int tab = 0)
        {
            InitializeComponent();
            Data_Logger = data_logger;
            New_Config = current_Config;
            API_Config_Data = current_Config.API_Config;
            Tab = tab;
            Update_Config_UI(New_Config);
        }

        private void Adv_Config_Load(object sender, EventArgs e)
        {
            CenterToParent();
            Tab_settings.SelectTab(Tab);
        }

        public static Data_Logger_Config Load_Sys_Config()
        {
            string? new_config_name = null;
            Data_Logger_Config new_config = new();

            OpenFileDialog open_file = new()
            {
                AddExtension = true,
                DefaultExt = ".bin",
                Filter = "Profile BIN (*.bin)|*.bin",
                FilterIndex = 0
            };

            var save_result = open_file.ShowDialog();

            if (save_result == DialogResult.OK)
            {
                try
                {
                    new_config_name = open_file.SafeFileName;

                    using (Stream stream = File.Open(path: open_file.FileName, FileMode.Open))
                    {
                        using GZipStream zs = new(stream, CompressionMode.Decompress, true);
                        BinaryFormatter bf = new();
                        new_config = (Data_Logger_Config)bf.Deserialize(zs);
                    };
                }
                catch (Exception e)
                {
                    Adv_Main.Write_Logs($"Failed to load {new_config_name}. File is either invalid or corrupted or tampered", Global_Variables.Log_Form);
                    Adv_Main.Write_Logs($"Exception: {e.Message}.", Global_Variables.Log_Form);
                    MessageBox.Show($"Failed to load {new_config_name} profile. File is either invalid or corrupted or tampered");
                }
            }

            return new_config;
        }

        public Data_Logger_Config? Update_Config_UI(Data_Logger_Config? new_config)
        {
            Data_Logger_Config update_config = new_config is not null ? new_config : new();

            //Stream Buffer
            Txt_rendering_rate.Value = update_config.Refresh_Rate;
            Txt_buffer_rate.Value = update_config.Buffer_Rate;
            //Data
            Txt_location.Text = update_config.Backup_Location;
            Chk_auto_backup.Checked = update_config.Auto_Backup;
            //Channel
            Cmb_default_tab.SelectedIndex = update_config.Default_Tab == "Separate" ? 0 : 1;
            Cmb_unit.SelectedIndex = update_config.Unit == "V" ? 0 : 1;
            //Txt_long_press.Value = update_config.Long_Press_Delay;
            Lbl_channel1.Text = update_config.Channel1_Name;
            Lbl_channel2.Text = update_config.Channel2_Name;
            Lbl_channel3.Text = update_config.Channel3_Name;
            Lbl_channel4.Text = update_config.Channel4_Name;
            Lbl_channel5.Text = update_config.Channel5_Name;
            Lbl_channel6.Text = update_config.Channel6_Name;
            Lbl_channel7.Text = update_config.Channel_SBP_Index_Name;
            Chk_channel1.Checked = update_config.Channel1_Visible;
            Chk_channel2.Checked = update_config.Channel2_Visible;
            Chk_channel3.Checked = update_config.Channel3_Visible;
            Chk_channel4.Checked = update_config.Channel4_Visible;
            Chk_channel5.Checked = update_config.Channel5_Visible;
            Chk_channel6.Checked = update_config.Channel6_Visible;
            Chk_channel7.Checked = update_config.Channel_SBP_Index_Visible;
            Chk_channel1.Enabled = update_config.Channel1_Enable;
            Chk_channel2.Enabled = update_config.Channel2_Enable;
            Chk_channel3.Enabled = update_config.Channel3_Enable;
            Chk_channel4.Enabled = update_config.Channel4_Enable;
            Chk_channel5.Enabled = update_config.Channel5_Enable;
            Chk_channel6.Enabled = update_config.Channel6_Enable;
            Chk_channel7.Enabled = update_config.Channel_SBP_Index_Enable;
            Lbl_color1.BackColor = update_config.Channel1_Color;
            Lbl_color2.BackColor = update_config.Channel2_Color;
            Lbl_color3.BackColor = update_config.Channel3_Color;
            Lbl_color4.BackColor = update_config.Channel4_Color;
            Lbl_color5.BackColor = update_config.Channel5_Color;
            Lbl_color6.BackColor = update_config.Channel6_Color;
            Lbl_color7.BackColor = update_config.Channel_SBP_Index_Color;

            Chk_span.Checked = update_config.Vs7_Property.IsResizable;
            Txt_max.Value = (decimal)Math.Round(update_config.Vs7_Property.Y2, 3);
            Txt_min.Value = (decimal)Math.Round(update_config.Vs7_Property.Y1, 3);
            Color_preview.BackColor = update_config.Vs7_Property.Color;
            Trackbar_alpha.Value = update_config.Vs7_Property.Color.A;

            Txt_sbp_init_count.Value = update_config.Sbp_Index_Init_Data_Count;

            return update_config;
        }

        public Data_Logger_Config Save_Config()
        {
            string unit = Cmb_unit.SelectedItem is null ? "V" : (string)Cmb_unit.SelectedItem;
            string default_tab = Cmb_default_tab.SelectedItem is null ? "Separate" : (string)Cmb_default_tab.SelectedItem;

            Data_Logger_Config new_config = new()
            {
                //Stream Buffer
                Refresh_Rate = (int)Txt_rendering_rate.Value,
                Buffer_Rate = (int)Txt_buffer_rate.Value,
                //Data
                Backup_Location = Txt_location.Text,
                Auto_Backup = Chk_auto_backup.Checked,
                //Channel
                Default_Tab = default_tab,
                Unit = unit,
                //Long_Press_Delay = (int)Txt_long_press.Value,
                Channel1_Name = Lbl_channel1.Text,
                Channel2_Name = Lbl_channel2.Text,
                Channel3_Name = Lbl_channel3.Text,
                Channel4_Name = Lbl_channel4.Text,
                Channel5_Name = Lbl_channel5.Text,
                Channel6_Name = Lbl_channel6.Text,
                Channel_SBP_Index_Name = Lbl_channel7.Text,
                Channel1_Visible = Chk_channel1.Checked,
                Channel2_Visible = Chk_channel2.Checked,
                Channel3_Visible = Chk_channel3.Checked,
                Channel4_Visible = Chk_channel4.Checked,
                Channel5_Visible = Chk_channel5.Checked,
                Channel6_Visible = Chk_channel6.Checked,
                Channel_SBP_Index_Visible = Chk_channel7.Checked,
                Channel1_Color = Lbl_color1.BackColor,
                Channel2_Color = Lbl_color2.BackColor,
                Channel3_Color = Lbl_color3.BackColor,
                Channel4_Color = Lbl_color4.BackColor,
                Channel5_Color = Lbl_color5.BackColor,
                Channel6_Color = Lbl_color6.BackColor,
                Channel_SBP_Index_Color = Lbl_color7.BackColor,
                Vs7_Property =
                {
                    IsVisible = Chk_span.Checked,
                    Y1 = (double)Math.Round(Txt_min.Value, 3),
                    Y2 = (double)Math.Round(Txt_max.Value, 3),
                    Color = Color_preview.BackColor
                },
                Sbp_Index_Init_Data_Count = (int)Txt_sbp_init_count.Value
            };
            if (New_Config is not null)
            {
                new_config.API_Config = New_Config.API_Config;
            }

            return new_config;
        }

        private void Btn_export_profile_Click(object sender, EventArgs e)
        {
            SaveFileDialog save_file = new()
            {
                AddExtension = true,
                DefaultExt = ".bin",
                Filter = "Profile BIN (*.bin)|*.bin",
                FilterIndex = 0
            };

            var save_result = save_file.ShowDialog();

            if (save_result == DialogResult.OK)
            {
                try
                {
                    Data_Logger_Config config = Save_Config();
                    using Stream stream = File.Open(save_file.FileName, FileMode.Create, FileAccess.ReadWrite);
                    using GZipStream zs = new(stream, CompressionMode.Compress);
                    BinaryFormatter bf = new();
                    bf.Serialize(zs, config);
                    Adv_Main.Write_Logs($"{save_file.FileName} profile successfully exported", Global_Variables.Log_Form);
                }
                catch (Exception ex)
                {
                    Adv_Main.Write_Logs($"Exception: {ex.Message}", Global_Variables.Log_Form);
                }
            }
        }

        private void Btn_import_profile_Click(object sender, EventArgs e)
        {
            New_Config = Load_Sys_Config();

            if (New_Config is not null)
            {
                Update_Config_UI(New_Config);
                Adv_Main.Write_Logs($"New profile has been loaded", Global_Variables.Log_Form);
            }
        }

        private void Btn_apply_Click(object sender, EventArgs e)
        {
            New_Config = Save_Config();
            DialogResult = DialogResult.OK;
        }

        private void Adv_Config_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (New_Config is not null)
                {
                    New_Config.API_Config = API_Config_Data;
                }

                DialogResult = DialogResult.Cancel;
            }
        }

        private void Lbl_color1_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Adv_Main.Show_Color_Dialog(label);
        }

        private void Lbl_color2_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Adv_Main.Show_Color_Dialog(label);
        }

        private void Lbl_color3_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Adv_Main.Show_Color_Dialog(label);
        }

        private void Lbl_color4_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Adv_Main.Show_Color_Dialog(label);
        }

        private void Lbl_color5_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Adv_Main.Show_Color_Dialog(label);
        }

        private void Lbl_color6_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Adv_Main.Show_Color_Dialog(label);
        }

        private void Lbl_color7_Click(object sender, EventArgs e)
        {
            Label label = (Label)sender;
            label.BackColor = Adv_Main.Show_Color_Dialog(label);
        }

        private void Btn_channel_config_Click(object sender, EventArgs e)
        {
            if (Data_Logger.GetDllStatus() == DllStatus.StatusNoInput)
            {
                if (New_Config is not null)
                {
                    Data_Logger.SetConfiguration(New_Config.API_Config);
                    New_Config.API_Config = Data_Logger.ShowConfigurationDialog(true);
                    New_Config = Save_Config();

                    //API
                    New_Config.Sampling_Rate = (int)(1 / (New_Config.API_Config.freq / 1000.0)); // Sampling Rate: fs = 1 / T(s)
                    New_Config.Channel1_Enable = New_Config.API_Config.settingData[0].wavForm != WaveForm.NotUse;
                    New_Config.Channel2_Enable = New_Config.API_Config.settingData[1].wavForm != WaveForm.NotUse;
                    New_Config.Channel3_Enable = New_Config.API_Config.settingData[2].wavForm != WaveForm.NotUse;
                    New_Config.Channel4_Enable = New_Config.API_Config.settingData[3].wavForm != WaveForm.NotUse;
                    New_Config.Channel5_Enable = New_Config.API_Config.settingData[4].wavForm != WaveForm.NotUse;
                    New_Config.Channel6_Enable = New_Config.API_Config.settingData[5].wavForm != WaveForm.NotUse;
                    //Enable SPB Index here:: ->

                    Update_Config_UI(New_Config);
                }
            }
        }

        private void Btn_vendor_config_Click(object sender, EventArgs e)
        {
            if (Data_Logger.GetDllStatus() == DllStatus.StatusNoInput)
            {
                if (New_Config is not null)
                {
                    New_Config.API_Vendor_Config = Data_Logger.ShowVendorsConfigurationDialog();
                }
            }
        }

        private void Btn_Default_Click(object sender, EventArgs e)
        {
            New_Config = new();
            Update_Config_UI(New_Config);
        }

        private void Trackbar_alpha_Scroll(object sender, EventArgs e)
        {
            TrackBar trackbar = (TrackBar)sender;
            Label label = Color_preview;

            int a = trackbar.Value;
            int r = label.BackColor.R;
            int g = label.BackColor.G;
            int b = label.BackColor.B;

            Color_preview.BackColor = Color.FromArgb(alpha: a, red: r, green: g, blue: b);
        }

        private void Color_preview_Click(object sender, EventArgs e)
        {
            TrackBar trackbar = Trackbar_alpha;
            Label label = (Label)sender;

            label.BackColor = Adv_Main.Show_Color_Dialog(label);

            int a = trackbar.Value;
            int r = label.BackColor.R;
            int g = label.BackColor.G;
            int b = label.BackColor.B;

            Color_preview.BackColor = Color.FromArgb(alpha: a, red: r, green: g, blue: b);
        }

        private void Txt_min_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown txt = (NumericUpDown)sender;

            if (txt.Value > Txt_max.Value)
            {
                txt.Value = (decimal)New_Config.Vs7_Property.Y1;
                MessageBox.Show("Min value cannot be greater than max value.");
                Adv_Main.Write_Logs("Min value cannot be greater than max value", Global_Variables.Log_Form);
                txt.Select();
                return;
            }
        }

        private void Txt_max_ValueChanged(object sender, EventArgs e)
        {
            NumericUpDown txt = (NumericUpDown)sender;

            if (txt.Value < Txt_min.Value)
            {
                txt.Value = (decimal)New_Config.Vs7_Property.Y2;
                MessageBox.Show("Min value cannot be greater than max value.");
                Adv_Main.Write_Logs("Min value cannot be greater than max value", Global_Variables.Log_Form);
                txt.Select();
                return;
            }
        }

        private void Btn_browse_Click(object sender, EventArgs e)
        {
            using FolderBrowserDialog browser = new();
            DialogResult result = browser.ShowDialog();
            
            if (result == DialogResult.OK)
            {
                Txt_location.Text = browser.SelectedPath;
            }
        }
    }
}
