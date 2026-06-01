namespace Advance_Data_Logger
{
    partial class Adv_View_Masking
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adv_View_Masking));
            Tab_settings = new TabControl();
            Tab_settings_masking = new TabPage();
            Lbl_max = new Label();
            Txt_max = new NumericUpDown();
            Lbl_min = new Label();
            Txt_min = new NumericUpDown();
            Trackbar_alpha = new TrackBar();
            Color_preview = new Label();
            Chk_span = new CheckBox();
            Lbl_show_span = new Label();
            Btn_apply = new Button();
            Btn_default = new Button();
            Tab_settings.SuspendLayout();
            Tab_settings_masking.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Txt_max).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Txt_min).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Trackbar_alpha).BeginInit();
            SuspendLayout();
            // 
            // Tab_settings
            // 
            Tab_settings.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Tab_settings.Controls.Add(Tab_settings_masking);
            Tab_settings.ItemSize = new Size(120, 25);
            Tab_settings.Location = new Point(0, 0);
            Tab_settings.Multiline = true;
            Tab_settings.Name = "Tab_settings";
            Tab_settings.RightToLeft = RightToLeft.No;
            Tab_settings.SelectedIndex = 0;
            Tab_settings.Size = new Size(464, 520);
            Tab_settings.SizeMode = TabSizeMode.FillToRight;
            Tab_settings.TabIndex = 1;
            // 
            // Tab_settings_masking
            // 
            Tab_settings_masking.Controls.Add(Lbl_max);
            Tab_settings_masking.Controls.Add(Txt_max);
            Tab_settings_masking.Controls.Add(Lbl_min);
            Tab_settings_masking.Controls.Add(Txt_min);
            Tab_settings_masking.Controls.Add(Trackbar_alpha);
            Tab_settings_masking.Controls.Add(Color_preview);
            Tab_settings_masking.Controls.Add(Chk_span);
            Tab_settings_masking.Controls.Add(Lbl_show_span);
            Tab_settings_masking.Location = new Point(4, 29);
            Tab_settings_masking.Name = "Tab_settings_masking";
            Tab_settings_masking.Padding = new Padding(3);
            Tab_settings_masking.Size = new Size(456, 487);
            Tab_settings_masking.TabIndex = 3;
            Tab_settings_masking.Text = "Masking";
            Tab_settings_masking.UseVisualStyleBackColor = true;
            // 
            // Lbl_max
            // 
            Lbl_max.AutoSize = true;
            Lbl_max.Location = new Point(342, 5);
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
            Txt_max.Location = new Point(385, 1);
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
            Lbl_min.Location = new Point(227, 5);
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
            Txt_min.Location = new Point(270, 1);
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
            Trackbar_alpha.Location = new Point(3, 62);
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
            Color_preview.Location = new Point(3, 27);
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
            Chk_span.Location = new Point(151, 4);
            Chk_span.Name = "Chk_span";
            Chk_span.Size = new Size(15, 14);
            Chk_span.TabIndex = 0;
            Chk_span.UseVisualStyleBackColor = true;
            // 
            // Lbl_show_span
            // 
            Lbl_show_span.AutoSize = true;
            Lbl_show_span.Location = new Point(6, 3);
            Lbl_show_span.Name = "Lbl_show_span";
            Lbl_show_span.Size = new Size(125, 15);
            Lbl_show_span.TabIndex = 0;
            Lbl_show_span.Text = "SBP Index Y-Axis Span";
            // 
            // Btn_apply
            // 
            Btn_apply.DialogResult = DialogResult.OK;
            Btn_apply.Location = new Point(377, 532);
            Btn_apply.Name = "Btn_apply";
            Btn_apply.Size = new Size(75, 23);
            Btn_apply.TabIndex = 3;
            Btn_apply.Text = "Apply";
            Btn_apply.UseVisualStyleBackColor = true;
            Btn_apply.Click += Btn_apply_Click;
            // 
            // Btn_default
            // 
            Btn_default.Location = new Point(12, 532);
            Btn_default.Name = "Btn_default";
            Btn_default.Size = new Size(123, 23);
            Btn_default.TabIndex = 4;
            Btn_default.Text = "Load Default";
            Btn_default.UseVisualStyleBackColor = true;
            Btn_default.Click += Btn_default_Click;
            // 
            // Adv_View_Masking
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(464, 561);
            Controls.Add(Btn_default);
            Controls.Add(Btn_apply);
            Controls.Add(Tab_settings);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Name = "Adv_View_Masking";
            StartPosition = FormStartPosition.CenterParent;
            Text = "SBP Index";
            Load += Adv_View_Masking_Load;
            Tab_settings.ResumeLayout(false);
            Tab_settings_masking.ResumeLayout(false);
            Tab_settings_masking.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Txt_max).EndInit();
            ((System.ComponentModel.ISupportInitialize)Txt_min).EndInit();
            ((System.ComponentModel.ISupportInitialize)Trackbar_alpha).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl Tab_settings;
        private TabPage Tab_settings_masking;
        private Label Lbl_max;
        private NumericUpDown Txt_max;
        private Label Lbl_min;
        private NumericUpDown Txt_min;
        private TrackBar Trackbar_alpha;
        private Label Color_preview;
        private CheckBox Chk_span;
        private Label Lbl_show_span;
        private Button Btn_apply;
        private Button Btn_default;
    }
}