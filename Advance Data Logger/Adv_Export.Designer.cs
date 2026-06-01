namespace Advance_Data_Logger
{
    partial class Adv_Export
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adv_Export));
            Progress_bar = new ProgressBar();
            Btn_cancel = new Button();
            SuspendLayout();
            // 
            // Progress_bar
            // 
            Progress_bar.Location = new Point(12, 17);
            Progress_bar.Name = "Progress_bar";
            Progress_bar.Size = new Size(320, 23);
            Progress_bar.TabIndex = 0;
            // 
            // Btn_cancel
            // 
            Btn_cancel.Location = new Point(130, 70);
            Btn_cancel.Name = "Btn_cancel";
            Btn_cancel.Size = new Size(80, 23);
            Btn_cancel.TabIndex = 1;
            Btn_cancel.Text = "Cancel";
            Btn_cancel.UseVisualStyleBackColor = true;
            Btn_cancel.Click += Btn_cancel_Click;
            // 
            // Adv_Export
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(344, 105);
            ControlBox = false;
            Controls.Add(Btn_cancel);
            Controls.Add(Progress_bar);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Adv_Export";
            Text = "Exporting Data as";
            Load += Adv_Export_Load;
            ResumeLayout(false);
        }

        #endregion

        private ProgressBar Progress_bar;
        private Button Btn_cancel;
    }
}