namespace Advance_Data_Logger
{
    partial class Adv_Settings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adv_Settings));
            Tab_settings = new TabControl();
            Tab_settings_streambuffer = new TabPage();
            Lbl_buffer_rate_ms = new Label();
            Txt_buffer_rate = new NumericUpDown();
            Lbl_buffer_rate = new Label();
            Lbl_refresh_rate_ms = new Label();
            Txt_rendering_rate = new NumericUpDown();
            Lbl_refresh_rate = new Label();
            Tab_settings_data = new TabPage();
            Lbl_location = new Label();
            Btn_browse = new Button();
            Txt_location = new TextBox();
            Chk_auto_backup = new CheckBox();
            Tab_settings_channel = new TabPage();
            Lbl_max = new Label();
            Txt_max = new NumericUpDown();
            Lbl_min = new Label();
            Txt_min = new NumericUpDown();
            Trackbar_alpha = new TrackBar();
            Color_preview = new Label();
            Chk_span = new CheckBox();
            Lbl_show_span = new Label();
            Lbl_long_press_ms = new Label();
            Txt_long_press = new NumericUpDown();
            Lbl_long_press = new Label();
            Cmb_default_tab = new ComboBox();
            Lbl_default_tab = new Label();
            Btn_vendor_config = new Button();
            Btn_channel_config = new Button();
            Lbl_color7 = new Label();
            Chk_channel7 = new CheckBox();
            Lbl_7 = new Label();
            Lbl_color6 = new Label();
            Chk_channel6 = new CheckBox();
            Lbl_6 = new Label();
            Lbl_color5 = new Label();
            Chk_channel5 = new CheckBox();
            Lbl_5 = new Label();
            Lbl_color4 = new Label();
            Chk_channel4 = new CheckBox();
            Lbl_4 = new Label();
            Lbl_color3 = new Label();
            Chk_channel3 = new CheckBox();
            Lbl_3 = new Label();
            Lbl_color2 = new Label();
            Chk_channel2 = new CheckBox();
            Lbl_2 = new Label();
            Lbl_color1 = new Label();
            Chk_channel1 = new CheckBox();
            Lbl_1 = new Label();
            Lbl_color = new Label();
            Lbl_show = new Label();
            Lbl_name = new Label();
            Lbl_channel = new Label();
            Cmb_unit = new ComboBox();
            Lbl_unit = new Label();
            Tab_settings_calculation = new TabPage();
            Grp_sbp_index = new GroupBox();
            Lbl_sample_count_limit = new Label();
            Txt_sbp_init_count = new NumericUpDown();
            Lbl_sample_count = new Label();
            Btn_apply = new Button();
            Btn_import_profile = new Button();
            Btn_export_profile = new Button();
            Btn_Default = new Button();
            Lbl_channel1 = new TextBox();
            Lbl_channel2 = new TextBox();
            Lbl_channel4 = new TextBox();
            Lbl_channel3 = new TextBox();
            Lbl_channel6 = new TextBox();
            Lbl_channel5 = new TextBox();
            Lbl_channel7 = new TextBox();
            Tab_settings.SuspendLayout();
            Tab_settings_streambuffer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Txt_buffer_rate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Txt_rendering_rate).BeginInit();
            Tab_settings_data.SuspendLayout();
            Tab_settings_channel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Txt_max).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Txt_min).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Trackbar_alpha).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Txt_long_press).BeginInit();
            Tab_settings_calculation.SuspendLayout();
            Grp_sbp_index.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Txt_sbp_init_count).BeginInit();
            SuspendLayout();
            // 
            // Tab_settings
            // 
            Tab_settings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Tab_settings.Controls.Add(Tab_settings_streambuffer);
            Tab_settings.Controls.Add(Tab_settings_data);
            Tab_settings.Controls.Add(Tab_settings_channel);
            Tab_settings.Controls.Add(Tab_settings_calculation);
            Tab_settings.ItemSize = new Size(120, 25);
            Tab_settings.Location = new Point(0, 0);
            Tab_settings.Multiline = true;
            Tab_settings.Name = "Tab_settings";
            Tab_settings.RightToLeft = RightToLeft.No;
            Tab_settings.SelectedIndex = 0;
            Tab_settings.Size = new Size(464, 520);
            Tab_settings.SizeMode = TabSizeMode.FillToRight;
            Tab_settings.TabIndex = 0;
            // 
            // Tab_settings_streambuffer
            // 
            Tab_settings_streambuffer.Controls.Add(Lbl_buffer_rate_ms);
            Tab_settings_streambuffer.Controls.Add(Txt_buffer_rate);
            Tab_settings_streambuffer.Controls.Add(Lbl_buffer_rate);
            Tab_settings_streambuffer.Controls.Add(Lbl_refresh_rate_ms);
            Tab_settings_streambuffer.Controls.Add(Txt_rendering_rate);
            Tab_settings_streambuffer.Controls.Add(Lbl_refresh_rate);
            Tab_settings_streambuffer.Location = new Point(4, 29);
            Tab_settings_streambuffer.Name = "Tab_settings_streambuffer";
            Tab_settings_streambuffer.Padding = new Padding(3);
            Tab_settings_streambuffer.Size = new Size(456, 487);
            Tab_settings_streambuffer.TabIndex = 0;
            Tab_settings_streambuffer.Text = "Stream Buffer";
            Tab_settings_streambuffer.UseVisualStyleBackColor = true;
            // 
            // Lbl_buffer_rate_ms
            // 
            Lbl_buffer_rate_ms.AutoSize = true;
            Lbl_buffer_rate_ms.Location = new Point(164, 15);
            Lbl_buffer_rate_ms.Name = "Lbl_buffer_rate_ms";
            Lbl_buffer_rate_ms.Size = new Size(73, 15);
            Lbl_buffer_rate_ms.TabIndex = 0;
            Lbl_buffer_rate_ms.Text = "Milliseconds";
            // 
            // Txt_buffer_rate
            // 
            Txt_buffer_rate.Location = new Point(98, 13);
            Txt_buffer_rate.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            Txt_buffer_rate.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            Txt_buffer_rate.Name = "Txt_buffer_rate";
            Txt_buffer_rate.Size = new Size(60, 23);
            Txt_buffer_rate.TabIndex = 1;
            Txt_buffer_rate.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // Lbl_buffer_rate
            // 
            Lbl_buffer_rate.AutoSize = true;
            Lbl_buffer_rate.Location = new Point(18, 15);
            Lbl_buffer_rate.Name = "Lbl_buffer_rate";
            Lbl_buffer_rate.Size = new Size(74, 15);
            Lbl_buffer_rate.TabIndex = 0;
            Lbl_buffer_rate.Text = "Buffer Rate : ";
            // 
            // Lbl_refresh_rate_ms
            // 
            Lbl_refresh_rate_ms.AutoSize = true;
            Lbl_refresh_rate_ms.Location = new Point(164, 44);
            Lbl_refresh_rate_ms.Name = "Lbl_refresh_rate_ms";
            Lbl_refresh_rate_ms.Size = new Size(73, 15);
            Lbl_refresh_rate_ms.TabIndex = 0;
            Lbl_refresh_rate_ms.Text = "Milliseconds";
            // 
            // Txt_rendering_rate
            // 
            Txt_rendering_rate.Location = new Point(98, 42);
            Txt_rendering_rate.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            Txt_rendering_rate.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            Txt_rendering_rate.Name = "Txt_rendering_rate";
            Txt_rendering_rate.Size = new Size(60, 23);
            Txt_rendering_rate.TabIndex = 2;
            Txt_rendering_rate.Value = new decimal(new int[] { 17, 0, 0, 0 });
            // 
            // Lbl_refresh_rate
            // 
            Lbl_refresh_rate.AutoSize = true;
            Lbl_refresh_rate.Location = new Point(11, 44);
            Lbl_refresh_rate.Name = "Lbl_refresh_rate";
            Lbl_refresh_rate.Size = new Size(81, 15);
            Lbl_refresh_rate.TabIndex = 0;
            Lbl_refresh_rate.Text = "Refresh Rate : ";
            // 
            // Tab_settings_data
            // 
            Tab_settings_data.Controls.Add(Lbl_location);
            Tab_settings_data.Controls.Add(Btn_browse);
            Tab_settings_data.Controls.Add(Txt_location);
            Tab_settings_data.Controls.Add(Chk_auto_backup);
            Tab_settings_data.Location = new Point(4, 29);
            Tab_settings_data.Name = "Tab_settings_data";
            Tab_settings_data.Padding = new Padding(3);
            Tab_settings_data.Size = new Size(456, 487);
            Tab_settings_data.TabIndex = 2;
            Tab_settings_data.Text = "Data";
            Tab_settings_data.UseVisualStyleBackColor = true;
            // 
            // Lbl_location
            // 
            Lbl_location.AutoSize = true;
            Lbl_location.Location = new Point(8, 19);
            Lbl_location.Name = "Lbl_location";
            Lbl_location.Size = new Size(62, 15);
            Lbl_location.TabIndex = 0;
            Lbl_location.Text = "Location : ";
            // 
            // Btn_browse
            // 
            Btn_browse.Location = new Point(373, 16);
            Btn_browse.Name = "Btn_browse";
            Btn_browse.Size = new Size(75, 23);
            Btn_browse.TabIndex = 2;
            Btn_browse.Text = "Browse";
            Btn_browse.UseVisualStyleBackColor = true;
            Btn_browse.Click += Btn_browse_Click;
            // 
            // Txt_location
            // 
            Txt_location.BackColor = Color.White;
            Txt_location.Location = new Point(76, 16);
            Txt_location.Name = "Txt_location";
            Txt_location.ReadOnly = true;
            Txt_location.Size = new Size(291, 23);
            Txt_location.TabIndex = 1;
            // 
            // Chk_auto_backup
            // 
            Chk_auto_backup.AutoSize = true;
            Chk_auto_backup.Location = new Point(76, 45);
            Chk_auto_backup.Name = "Chk_auto_backup";
            Chk_auto_backup.Size = new Size(94, 19);
            Chk_auto_backup.TabIndex = 3;
            Chk_auto_backup.Text = "Auto Backup";
            Chk_auto_backup.UseVisualStyleBackColor = true;
            // 
            // Tab_settings_channel
            // 
            Tab_settings_channel.Controls.Add(Lbl_channel7);
            Tab_settings_channel.Controls.Add(Lbl_channel6);
            Tab_settings_channel.Controls.Add(Lbl_channel5);
            Tab_settings_channel.Controls.Add(Lbl_channel4);
            Tab_settings_channel.Controls.Add(Lbl_channel3);
            Tab_settings_channel.Controls.Add(Lbl_channel2);
            Tab_settings_channel.Controls.Add(Lbl_channel1);
            Tab_settings_channel.Controls.Add(Lbl_max);
            Tab_settings_channel.Controls.Add(Txt_max);
            Tab_settings_channel.Controls.Add(Lbl_min);
            Tab_settings_channel.Controls.Add(Txt_min);
            Tab_settings_channel.Controls.Add(Trackbar_alpha);
            Tab_settings_channel.Controls.Add(Color_preview);
            Tab_settings_channel.Controls.Add(Chk_span);
            Tab_settings_channel.Controls.Add(Lbl_show_span);
            Tab_settings_channel.Controls.Add(Lbl_long_press_ms);
            Tab_settings_channel.Controls.Add(Txt_long_press);
            Tab_settings_channel.Controls.Add(Lbl_long_press);
            Tab_settings_channel.Controls.Add(Cmb_default_tab);
            Tab_settings_channel.Controls.Add(Lbl_default_tab);
            Tab_settings_channel.Controls.Add(Btn_vendor_config);
            Tab_settings_channel.Controls.Add(Btn_channel_config);
            Tab_settings_channel.Controls.Add(Lbl_color7);
            Tab_settings_channel.Controls.Add(Chk_channel7);
            Tab_settings_channel.Controls.Add(Lbl_7);
            Tab_settings_channel.Controls.Add(Lbl_color6);
            Tab_settings_channel.Controls.Add(Chk_channel6);
            Tab_settings_channel.Controls.Add(Lbl_6);
            Tab_settings_channel.Controls.Add(Lbl_color5);
            Tab_settings_channel.Controls.Add(Chk_channel5);
            Tab_settings_channel.Controls.Add(Lbl_5);
            Tab_settings_channel.Controls.Add(Lbl_color4);
            Tab_settings_channel.Controls.Add(Chk_channel4);
            Tab_settings_channel.Controls.Add(Lbl_4);
            Tab_settings_channel.Controls.Add(Lbl_color3);
            Tab_settings_channel.Controls.Add(Chk_channel3);
            Tab_settings_channel.Controls.Add(Lbl_3);
            Tab_settings_channel.Controls.Add(Lbl_color2);
            Tab_settings_channel.Controls.Add(Chk_channel2);
            Tab_settings_channel.Controls.Add(Lbl_2);
            Tab_settings_channel.Controls.Add(Lbl_color1);
            Tab_settings_channel.Controls.Add(Chk_channel1);
            Tab_settings_channel.Controls.Add(Lbl_1);
            Tab_settings_channel.Controls.Add(Lbl_color);
            Tab_settings_channel.Controls.Add(Lbl_show);
            Tab_settings_channel.Controls.Add(Lbl_name);
            Tab_settings_channel.Controls.Add(Lbl_channel);
            Tab_settings_channel.Controls.Add(Cmb_unit);
            Tab_settings_channel.Controls.Add(Lbl_unit);
            Tab_settings_channel.Location = new Point(4, 29);
            Tab_settings_channel.Name = "Tab_settings_channel";
            Tab_settings_channel.Padding = new Padding(3);
            Tab_settings_channel.Size = new Size(456, 487);
            Tab_settings_channel.TabIndex = 3;
            Tab_settings_channel.Text = "Channel";
            Tab_settings_channel.UseVisualStyleBackColor = true;
            // 
            // Lbl_max
            // 
            Lbl_max.AutoSize = true;
            Lbl_max.Location = new Point(342, 334);
            Lbl_max.Name = "Lbl_max";
            Lbl_max.Size = new Size(39, 15);
            Lbl_max.TabIndex = 0;
            Lbl_max.Text = "Max : ";
            // 
            // Txt_max
            // 
            Txt_max.AutoSize = true;
            Txt_max.DecimalPlaces = 3;
            Txt_max.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
            Txt_max.Location = new Point(385, 330);
            Txt_max.Minimum = new decimal(new int[] { 99, 0, 0, int.MinValue });
            Txt_max.Name = "Txt_max";
            Txt_max.Size = new Size(66, 23);
            Txt_max.TabIndex = 0;
            Txt_max.TextAlign = HorizontalAlignment.Right;
            Txt_max.ValueChanged += Txt_max_ValueChanged;
            // 
            // Lbl_min
            // 
            Lbl_min.AutoSize = true;
            Lbl_min.Location = new Point(227, 334);
            Lbl_min.Name = "Lbl_min";
            Lbl_min.Size = new Size(37, 15);
            Lbl_min.TabIndex = 0;
            Lbl_min.Text = "Min : ";
            // 
            // Txt_min
            // 
            Txt_min.AutoSize = true;
            Txt_min.DecimalPlaces = 3;
            Txt_min.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
            Txt_min.Location = new Point(270, 330);
            Txt_min.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            Txt_min.Minimum = new decimal(new int[] { 100, 0, 0, int.MinValue });
            Txt_min.Name = "Txt_min";
            Txt_min.Size = new Size(66, 23);
            Txt_min.TabIndex = 0;
            Txt_min.TextAlign = HorizontalAlignment.Right;
            Txt_min.ValueChanged += Txt_min_ValueChanged;
            // 
            // Trackbar_alpha
            // 
            Trackbar_alpha.AutoSize = false;
            Trackbar_alpha.Location = new Point(3, 396);
            Trackbar_alpha.Maximum = 255;
            Trackbar_alpha.Name = "Trackbar_alpha";
            Trackbar_alpha.Size = new Size(450, 20);
            Trackbar_alpha.TabIndex = 0;
            Trackbar_alpha.TickStyle = TickStyle.None;
            Trackbar_alpha.Value = 255;
            Trackbar_alpha.Scroll += Trackbar_alpha_Scroll;
            // 
            // Color_preview
            // 
            Color_preview.BackColor = Color.PaleGoldenrod;
            Color_preview.BorderStyle = BorderStyle.FixedSingle;
            Color_preview.Location = new Point(3, 361);
            Color_preview.Name = "Color_preview";
            Color_preview.Size = new Size(450, 32);
            Color_preview.TabIndex = 0;
            Color_preview.Text = "   ";
            Color_preview.Click += Color_preview_Click;
            // 
            // Chk_span
            // 
            Chk_span.AutoSize = true;
            Chk_span.Checked = true;
            Chk_span.CheckState = CheckState.Checked;
            Chk_span.Location = new Point(202, 333);
            Chk_span.Name = "Chk_span";
            Chk_span.Size = new Size(15, 14);
            Chk_span.TabIndex = 0;
            Chk_span.UseVisualStyleBackColor = true;
            // 
            // Lbl_show_span
            // 
            Lbl_show_span.AutoSize = true;
            Lbl_show_span.Location = new Point(6, 332);
            Lbl_show_span.Name = "Lbl_show_span";
            Lbl_show_span.Size = new Size(125, 15);
            Lbl_show_span.TabIndex = 0;
            Lbl_show_span.Text = "SBP Index Y-Axis Span";
            // 
            // Lbl_long_press_ms
            // 
            Lbl_long_press_ms.AutoSize = true;
            Lbl_long_press_ms.Location = new Point(179, 462);
            Lbl_long_press_ms.Name = "Lbl_long_press_ms";
            Lbl_long_press_ms.Size = new Size(73, 15);
            Lbl_long_press_ms.TabIndex = 0;
            Lbl_long_press_ms.Text = "Milliseconds";
            Lbl_long_press_ms.Visible = false;
            // 
            // Txt_long_press
            // 
            Txt_long_press.Location = new Point(113, 458);
            Txt_long_press.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            Txt_long_press.Minimum = new decimal(new int[] { 300, 0, 0, 0 });
            Txt_long_press.Name = "Txt_long_press";
            Txt_long_press.Size = new Size(60, 23);
            Txt_long_press.TabIndex = 3;
            Txt_long_press.Value = new decimal(new int[] { 300, 0, 0, 0 });
            Txt_long_press.Visible = false;
            // 
            // Lbl_long_press
            // 
            Lbl_long_press.AutoSize = true;
            Lbl_long_press.Location = new Point(6, 462);
            Lbl_long_press.Name = "Lbl_long_press";
            Lbl_long_press.Size = new Size(105, 15);
            Lbl_long_press.TabIndex = 0;
            Lbl_long_press.Text = "Long Press Delay : ";
            Lbl_long_press.Visible = false;
            // 
            // Cmb_default_tab
            // 
            Cmb_default_tab.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_default_tab.FormattingEnabled = true;
            Cmb_default_tab.Items.AddRange(new object[] { "Separate", "Combine" });
            Cmb_default_tab.Location = new Point(87, 6);
            Cmb_default_tab.Name = "Cmb_default_tab";
            Cmb_default_tab.Size = new Size(121, 23);
            Cmb_default_tab.TabIndex = 1;
            // 
            // Lbl_default_tab
            // 
            Lbl_default_tab.AutoSize = true;
            Lbl_default_tab.Location = new Point(6, 9);
            Lbl_default_tab.Name = "Lbl_default_tab";
            Lbl_default_tab.Size = new Size(75, 15);
            Lbl_default_tab.TabIndex = 0;
            Lbl_default_tab.Text = "Default Tab : ";
            // 
            // Btn_vendor_config
            // 
            Btn_vendor_config.Location = new Point(358, 38);
            Btn_vendor_config.Name = "Btn_vendor_config";
            Btn_vendor_config.Size = new Size(90, 23);
            Btn_vendor_config.TabIndex = 12;
            Btn_vendor_config.Text = "Vendor";
            Btn_vendor_config.UseVisualStyleBackColor = true;
            Btn_vendor_config.Click += Btn_vendor_config_Click;
            // 
            // Btn_channel_config
            // 
            Btn_channel_config.Location = new Point(358, 9);
            Btn_channel_config.Name = "Btn_channel_config";
            Btn_channel_config.Size = new Size(90, 23);
            Btn_channel_config.TabIndex = 11;
            Btn_channel_config.Text = "Configuration";
            Btn_channel_config.UseVisualStyleBackColor = true;
            Btn_channel_config.Click += Btn_channel_config_Click;
            // 
            // Lbl_color7
            // 
            Lbl_color7.AutoSize = true;
            Lbl_color7.BackColor = Color.Green;
            Lbl_color7.BorderStyle = BorderStyle.FixedSingle;
            Lbl_color7.Location = new Point(339, 277);
            Lbl_color7.Name = "Lbl_color7";
            Lbl_color7.Size = new Size(18, 17);
            Lbl_color7.TabIndex = 0;
            Lbl_color7.Text = "   ";
            Lbl_color7.Click += Lbl_color7_Click;
            // 
            // Chk_channel7
            // 
            Chk_channel7.AutoSize = true;
            Chk_channel7.Checked = true;
            Chk_channel7.CheckState = CheckState.Checked;
            Chk_channel7.Location = new Point(280, 280);
            Chk_channel7.Name = "Chk_channel7";
            Chk_channel7.Size = new Size(15, 14);
            Chk_channel7.TabIndex = 10;
            Chk_channel7.UseVisualStyleBackColor = true;
            // 
            // Lbl_7
            // 
            Lbl_7.AutoSize = true;
            Lbl_7.Location = new Point(27, 279);
            Lbl_7.Name = "Lbl_7";
            Lbl_7.Size = new Size(13, 15);
            Lbl_7.TabIndex = 0;
            Lbl_7.Text = "7";
            // 
            // Lbl_color6
            // 
            Lbl_color6.AutoSize = true;
            Lbl_color6.BackColor = Color.Green;
            Lbl_color6.BorderStyle = BorderStyle.FixedSingle;
            Lbl_color6.Location = new Point(339, 250);
            Lbl_color6.Name = "Lbl_color6";
            Lbl_color6.Size = new Size(18, 17);
            Lbl_color6.TabIndex = 0;
            Lbl_color6.Text = "   ";
            Lbl_color6.Click += Lbl_color6_Click;
            // 
            // Chk_channel6
            // 
            Chk_channel6.AutoSize = true;
            Chk_channel6.Checked = true;
            Chk_channel6.CheckState = CheckState.Checked;
            Chk_channel6.Location = new Point(280, 251);
            Chk_channel6.Name = "Chk_channel6";
            Chk_channel6.Size = new Size(15, 14);
            Chk_channel6.TabIndex = 9;
            Chk_channel6.UseVisualStyleBackColor = true;
            // 
            // Lbl_6
            // 
            Lbl_6.AutoSize = true;
            Lbl_6.Location = new Point(27, 250);
            Lbl_6.Name = "Lbl_6";
            Lbl_6.Size = new Size(13, 15);
            Lbl_6.TabIndex = 0;
            Lbl_6.Text = "6";
            // 
            // Lbl_color5
            // 
            Lbl_color5.AutoSize = true;
            Lbl_color5.BackColor = Color.Green;
            Lbl_color5.BorderStyle = BorderStyle.FixedSingle;
            Lbl_color5.Location = new Point(339, 221);
            Lbl_color5.Name = "Lbl_color5";
            Lbl_color5.Size = new Size(18, 17);
            Lbl_color5.TabIndex = 0;
            Lbl_color5.Text = "   ";
            Lbl_color5.Click += Lbl_color5_Click;
            // 
            // Chk_channel5
            // 
            Chk_channel5.AutoSize = true;
            Chk_channel5.Checked = true;
            Chk_channel5.CheckState = CheckState.Checked;
            Chk_channel5.Location = new Point(280, 222);
            Chk_channel5.Name = "Chk_channel5";
            Chk_channel5.Size = new Size(15, 14);
            Chk_channel5.TabIndex = 8;
            Chk_channel5.UseVisualStyleBackColor = true;
            // 
            // Lbl_5
            // 
            Lbl_5.AutoSize = true;
            Lbl_5.Location = new Point(27, 221);
            Lbl_5.Name = "Lbl_5";
            Lbl_5.Size = new Size(13, 15);
            Lbl_5.TabIndex = 0;
            Lbl_5.Text = "5";
            // 
            // Lbl_color4
            // 
            Lbl_color4.AutoSize = true;
            Lbl_color4.BackColor = Color.Green;
            Lbl_color4.BorderStyle = BorderStyle.FixedSingle;
            Lbl_color4.Location = new Point(339, 192);
            Lbl_color4.Name = "Lbl_color4";
            Lbl_color4.Size = new Size(18, 17);
            Lbl_color4.TabIndex = 0;
            Lbl_color4.Text = "   ";
            Lbl_color4.Click += Lbl_color4_Click;
            // 
            // Chk_channel4
            // 
            Chk_channel4.AutoSize = true;
            Chk_channel4.Checked = true;
            Chk_channel4.CheckState = CheckState.Checked;
            Chk_channel4.Location = new Point(280, 193);
            Chk_channel4.Name = "Chk_channel4";
            Chk_channel4.Size = new Size(15, 14);
            Chk_channel4.TabIndex = 7;
            Chk_channel4.UseVisualStyleBackColor = true;
            // 
            // Lbl_4
            // 
            Lbl_4.AutoSize = true;
            Lbl_4.Location = new Point(27, 192);
            Lbl_4.Name = "Lbl_4";
            Lbl_4.Size = new Size(13, 15);
            Lbl_4.TabIndex = 0;
            Lbl_4.Text = "4";
            // 
            // Lbl_color3
            // 
            Lbl_color3.AutoSize = true;
            Lbl_color3.BackColor = Color.Green;
            Lbl_color3.BorderStyle = BorderStyle.FixedSingle;
            Lbl_color3.Location = new Point(339, 163);
            Lbl_color3.Name = "Lbl_color3";
            Lbl_color3.Size = new Size(18, 17);
            Lbl_color3.TabIndex = 0;
            Lbl_color3.Text = "   ";
            Lbl_color3.Click += Lbl_color3_Click;
            // 
            // Chk_channel3
            // 
            Chk_channel3.AutoSize = true;
            Chk_channel3.Checked = true;
            Chk_channel3.CheckState = CheckState.Checked;
            Chk_channel3.Location = new Point(280, 164);
            Chk_channel3.Name = "Chk_channel3";
            Chk_channel3.Size = new Size(15, 14);
            Chk_channel3.TabIndex = 6;
            Chk_channel3.UseVisualStyleBackColor = true;
            // 
            // Lbl_3
            // 
            Lbl_3.AutoSize = true;
            Lbl_3.Location = new Point(27, 163);
            Lbl_3.Name = "Lbl_3";
            Lbl_3.Size = new Size(13, 15);
            Lbl_3.TabIndex = 0;
            Lbl_3.Text = "3";
            // 
            // Lbl_color2
            // 
            Lbl_color2.AutoSize = true;
            Lbl_color2.BackColor = Color.Green;
            Lbl_color2.BorderStyle = BorderStyle.FixedSingle;
            Lbl_color2.Location = new Point(339, 132);
            Lbl_color2.Name = "Lbl_color2";
            Lbl_color2.Size = new Size(18, 17);
            Lbl_color2.TabIndex = 0;
            Lbl_color2.Text = "   ";
            Lbl_color2.Click += Lbl_color2_Click;
            // 
            // Chk_channel2
            // 
            Chk_channel2.AutoSize = true;
            Chk_channel2.Checked = true;
            Chk_channel2.CheckState = CheckState.Checked;
            Chk_channel2.Location = new Point(280, 135);
            Chk_channel2.Name = "Chk_channel2";
            Chk_channel2.Size = new Size(15, 14);
            Chk_channel2.TabIndex = 5;
            Chk_channel2.UseVisualStyleBackColor = true;
            // 
            // Lbl_2
            // 
            Lbl_2.AutoSize = true;
            Lbl_2.Location = new Point(27, 134);
            Lbl_2.Name = "Lbl_2";
            Lbl_2.Size = new Size(13, 15);
            Lbl_2.TabIndex = 0;
            Lbl_2.Text = "2";
            // 
            // Lbl_color1
            // 
            Lbl_color1.AutoSize = true;
            Lbl_color1.BackColor = Color.Green;
            Lbl_color1.BorderStyle = BorderStyle.FixedSingle;
            Lbl_color1.Location = new Point(339, 107);
            Lbl_color1.Name = "Lbl_color1";
            Lbl_color1.Size = new Size(18, 17);
            Lbl_color1.TabIndex = 0;
            Lbl_color1.Text = "   ";
            Lbl_color1.Click += Lbl_color1_Click;
            // 
            // Chk_channel1
            // 
            Chk_channel1.AutoSize = true;
            Chk_channel1.Checked = true;
            Chk_channel1.CheckState = CheckState.Checked;
            Chk_channel1.Location = new Point(280, 108);
            Chk_channel1.Name = "Chk_channel1";
            Chk_channel1.Size = new Size(15, 14);
            Chk_channel1.TabIndex = 4;
            Chk_channel1.UseVisualStyleBackColor = true;
            // 
            // Lbl_1
            // 
            Lbl_1.AutoSize = true;
            Lbl_1.Location = new Point(27, 107);
            Lbl_1.Name = "Lbl_1";
            Lbl_1.Size = new Size(13, 15);
            Lbl_1.TabIndex = 0;
            Lbl_1.Text = "1";
            // 
            // Lbl_color
            // 
            Lbl_color.AutoSize = true;
            Lbl_color.Location = new Point(330, 80);
            Lbl_color.Name = "Lbl_color";
            Lbl_color.Size = new Size(36, 15);
            Lbl_color.TabIndex = 0;
            Lbl_color.Text = "Color";
            // 
            // Lbl_show
            // 
            Lbl_show.AutoSize = true;
            Lbl_show.Location = new Point(270, 80);
            Lbl_show.Name = "Lbl_show";
            Lbl_show.Size = new Size(36, 15);
            Lbl_show.TabIndex = 0;
            Lbl_show.Text = "Show";
            // 
            // Lbl_name
            // 
            Lbl_name.AutoSize = true;
            Lbl_name.Location = new Point(152, 80);
            Lbl_name.Name = "Lbl_name";
            Lbl_name.Size = new Size(39, 15);
            Lbl_name.TabIndex = 0;
            Lbl_name.Text = "Name";
            // 
            // Lbl_channel
            // 
            Lbl_channel.AutoSize = true;
            Lbl_channel.Location = new Point(8, 80);
            Lbl_channel.Name = "Lbl_channel";
            Lbl_channel.Size = new Size(51, 15);
            Lbl_channel.TabIndex = 0;
            Lbl_channel.Text = "Channel";
            // 
            // Cmb_unit
            // 
            Cmb_unit.DropDownStyle = ComboBoxStyle.DropDownList;
            Cmb_unit.FormattingEnabled = true;
            Cmb_unit.Items.AddRange(new object[] { "V", "mV" });
            Cmb_unit.Location = new Point(87, 35);
            Cmb_unit.Name = "Cmb_unit";
            Cmb_unit.Size = new Size(121, 23);
            Cmb_unit.TabIndex = 2;
            // 
            // Lbl_unit
            // 
            Lbl_unit.AutoSize = true;
            Lbl_unit.Location = new Point(43, 38);
            Lbl_unit.Name = "Lbl_unit";
            Lbl_unit.Size = new Size(38, 15);
            Lbl_unit.TabIndex = 0;
            Lbl_unit.Text = "Unit : ";
            // 
            // Tab_settings_calculation
            // 
            Tab_settings_calculation.Controls.Add(Grp_sbp_index);
            Tab_settings_calculation.Location = new Point(4, 29);
            Tab_settings_calculation.Name = "Tab_settings_calculation";
            Tab_settings_calculation.Padding = new Padding(3);
            Tab_settings_calculation.Size = new Size(456, 487);
            Tab_settings_calculation.TabIndex = 4;
            Tab_settings_calculation.Text = "Calculation";
            Tab_settings_calculation.UseVisualStyleBackColor = true;
            // 
            // Grp_sbp_index
            // 
            Grp_sbp_index.Controls.Add(Lbl_sample_count_limit);
            Grp_sbp_index.Controls.Add(Txt_sbp_init_count);
            Grp_sbp_index.Controls.Add(Lbl_sample_count);
            Grp_sbp_index.Location = new Point(8, 6);
            Grp_sbp_index.Name = "Grp_sbp_index";
            Grp_sbp_index.Size = new Size(440, 60);
            Grp_sbp_index.TabIndex = 0;
            Grp_sbp_index.TabStop = false;
            Grp_sbp_index.Text = "SBP Index Average";
            // 
            // Lbl_sample_count_limit
            // 
            Lbl_sample_count_limit.AutoSize = true;
            Lbl_sample_count_limit.Location = new Point(200, 26);
            Lbl_sample_count_limit.Name = "Lbl_sample_count_limit";
            Lbl_sample_count_limit.Size = new Size(68, 15);
            Lbl_sample_count_limit.TabIndex = 0;
            Lbl_sample_count_limit.Text = "(2 ~ 18,000)";
            // 
            // Txt_sbp_init_count
            // 
            Txt_sbp_init_count.AutoSize = true;
            Txt_sbp_init_count.Location = new Point(135, 22);
            Txt_sbp_init_count.Maximum = new decimal(new int[] { 18000, 0, 0, 0 });
            Txt_sbp_init_count.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            Txt_sbp_init_count.Name = "Txt_sbp_init_count";
            Txt_sbp_init_count.Size = new Size(59, 23);
            Txt_sbp_init_count.TabIndex = 1;
            Txt_sbp_init_count.TextAlign = HorizontalAlignment.Right;
            Txt_sbp_init_count.ThousandsSeparator = true;
            Txt_sbp_init_count.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // Lbl_sample_count
            // 
            Lbl_sample_count.AutoSize = true;
            Lbl_sample_count.Location = new Point(6, 26);
            Lbl_sample_count.Name = "Lbl_sample_count";
            Lbl_sample_count.Size = new Size(123, 15);
            Lbl_sample_count.TabIndex = 0;
            Lbl_sample_count.Text = "Initial Sample Count : ";
            // 
            // Btn_apply
            // 
            Btn_apply.Location = new Point(377, 526);
            Btn_apply.Name = "Btn_apply";
            Btn_apply.Size = new Size(75, 23);
            Btn_apply.TabIndex = 1;
            Btn_apply.Text = "Apply";
            Btn_apply.UseVisualStyleBackColor = true;
            Btn_apply.Click += Btn_apply_Click;
            // 
            // Btn_import_profile
            // 
            Btn_import_profile.Location = new Point(12, 526);
            Btn_import_profile.Name = "Btn_import_profile";
            Btn_import_profile.Size = new Size(90, 23);
            Btn_import_profile.TabIndex = 2;
            Btn_import_profile.Text = "Import Profile";
            Btn_import_profile.UseVisualStyleBackColor = true;
            Btn_import_profile.Click += Btn_import_profile_Click;
            // 
            // Btn_export_profile
            // 
            Btn_export_profile.Location = new Point(108, 526);
            Btn_export_profile.Name = "Btn_export_profile";
            Btn_export_profile.Size = new Size(90, 23);
            Btn_export_profile.TabIndex = 3;
            Btn_export_profile.Text = "Export Profile";
            Btn_export_profile.UseVisualStyleBackColor = true;
            Btn_export_profile.Click += Btn_export_profile_Click;
            // 
            // Btn_Default
            // 
            Btn_Default.Location = new Point(204, 526);
            Btn_Default.Name = "Btn_Default";
            Btn_Default.Size = new Size(90, 23);
            Btn_Default.TabIndex = 4;
            Btn_Default.Text = "Load Default";
            Btn_Default.UseVisualStyleBackColor = true;
            Btn_Default.Click += Btn_Default_Click;
            // 
            // Lbl_channel1
            // 
            Lbl_channel1.Location = new Point(73, 102);
            Lbl_channel1.Name = "Lbl_channel1";
            Lbl_channel1.Size = new Size(191, 23);
            Lbl_channel1.TabIndex = 13;
            // 
            // Lbl_channel2
            // 
            Lbl_channel2.Location = new Point(73, 131);
            Lbl_channel2.Name = "Lbl_channel2";
            Lbl_channel2.Size = new Size(191, 23);
            Lbl_channel2.TabIndex = 14;
            // 
            // Lbl_channel4
            // 
            Lbl_channel4.Location = new Point(73, 189);
            Lbl_channel4.Name = "Lbl_channel4";
            Lbl_channel4.Size = new Size(191, 23);
            Lbl_channel4.TabIndex = 16;
            // 
            // Lbl_channel3
            // 
            Lbl_channel3.Location = new Point(73, 160);
            Lbl_channel3.Name = "Lbl_channel3";
            Lbl_channel3.Size = new Size(191, 23);
            Lbl_channel3.TabIndex = 15;
            // 
            // Lbl_channel6
            // 
            Lbl_channel6.Location = new Point(73, 247);
            Lbl_channel6.Name = "Lbl_channel6";
            Lbl_channel6.Size = new Size(191, 23);
            Lbl_channel6.TabIndex = 18;
            // 
            // Lbl_channel5
            // 
            Lbl_channel5.Location = new Point(73, 218);
            Lbl_channel5.Name = "Lbl_channel5";
            Lbl_channel5.Size = new Size(191, 23);
            Lbl_channel5.TabIndex = 17;
            // 
            // Lbl_channel7
            // 
            Lbl_channel7.Location = new Point(73, 276);
            Lbl_channel7.Name = "Lbl_channel7";
            Lbl_channel7.Size = new Size(191, 23);
            Lbl_channel7.TabIndex = 19;
            // 
            // Adv_Settings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 561);
            Controls.Add(Btn_Default);
            Controls.Add(Btn_export_profile);
            Controls.Add(Btn_import_profile);
            Controls.Add(Btn_apply);
            Controls.Add(Tab_settings);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "Adv_Settings";
            Text = "Settings";
            Load += Adv_Config_Load;
            KeyDown += Adv_Config_KeyDown;
            Tab_settings.ResumeLayout(false);
            Tab_settings_streambuffer.ResumeLayout(false);
            Tab_settings_streambuffer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Txt_buffer_rate).EndInit();
            ((System.ComponentModel.ISupportInitialize)Txt_rendering_rate).EndInit();
            Tab_settings_data.ResumeLayout(false);
            Tab_settings_data.PerformLayout();
            Tab_settings_channel.ResumeLayout(false);
            Tab_settings_channel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Txt_max).EndInit();
            ((System.ComponentModel.ISupportInitialize)Txt_min).EndInit();
            ((System.ComponentModel.ISupportInitialize)Trackbar_alpha).EndInit();
            ((System.ComponentModel.ISupportInitialize)Txt_long_press).EndInit();
            Tab_settings_calculation.ResumeLayout(false);
            Grp_sbp_index.ResumeLayout(false);
            Grp_sbp_index.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Txt_sbp_init_count).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl Tab_settings;
        private TabPage Tab_settings_streambuffer;
        private Button Btn_apply;
        private Button Btn_import_profile;
        private Button Btn_export_profile;
        private TabPage Tab_settings_data;
        private CheckBox Chk_auto_backup;
        private TabPage Tab_settings_channel;
        private Label Lbl_unit;
        private ComboBox Cmb_unit;
        private Label Lbl_channel;
        private Label Lbl_show;
        private Label Lbl_name;
        private Label Lbl_color;
        private Label Lbl_1;
        private CheckBox Chk_channel1;
        private Label Lbl_color1;
        private Label Lbl_color5;
        private CheckBox Chk_channel5;
        private Label Lbl_5;
        private Label Lbl_color4;
        private CheckBox Chk_channel4;
        private Label Lbl_4;
        private Label Lbl_color3;
        private CheckBox Chk_channel3;
        private Label Lbl_3;
        private Label Lbl_color2;
        private CheckBox Chk_channel2;
        private Label Lbl_2;
        private Label Lbl_color7;
        private CheckBox Chk_channel7;
        private Label Lbl_7;
        private Label Lbl_color6;
        private CheckBox Chk_channel6;
        private Label Lbl_6;
        private Button Btn_channel_config;
        private Button Btn_vendor_config;
        private Button Btn_Default;
        private Label Lbl_refresh_rate_ms;
        private NumericUpDown Txt_rendering_rate;
        private Label Lbl_refresh_rate;
        private ComboBox Cmb_default_tab;
        private Label Lbl_default_tab;
        private Label Lbl_buffer_rate_ms;
        private NumericUpDown Txt_buffer_rate;
        private Label Lbl_buffer_rate;
        private Label Lbl_long_press_ms;
        private NumericUpDown Txt_long_press;
        private Label Lbl_long_press;
        private Label Color_preview;
        private CheckBox Chk_span;
        private Label Lbl_show_span;
        private TrackBar Trackbar_alpha;
        private NumericUpDown Txt_min;
        private Label Lbl_max;
        private NumericUpDown Txt_max;
        private Label Lbl_min;
        private TabPage Tab_settings_calculation;
        private GroupBox Grp_sbp_index;
        private Label Lbl_sample_count;
        private NumericUpDown Txt_sbp_init_count;
        private Label Lbl_sample_count_limit;
        private Label Lbl_location;
        private Button Btn_browse;
        private TextBox Txt_location;
        private TextBox Lbl_channel7;
        private TextBox Lbl_channel6;
        private TextBox Lbl_channel5;
        private TextBox Lbl_channel4;
        private TextBox Lbl_channel3;
        private TextBox Lbl_channel2;
        private TextBox Lbl_channel1;
    }
}