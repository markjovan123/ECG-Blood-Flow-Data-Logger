namespace Advance_Data_Logger
{
    partial class Adv_loading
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adv_loading));
            Pic_loading = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)Pic_loading).BeginInit();
            SuspendLayout();
            // 
            // Pic_loading
            // 
            Pic_loading.BackColor = Color.Black;
            Pic_loading.Dock = DockStyle.Fill;
            Pic_loading.Image = Properties.Resources.loading;
            Pic_loading.Location = new Point(0, 0);
            Pic_loading.Name = "Pic_loading";
            Pic_loading.Size = new Size(128, 128);
            Pic_loading.TabIndex = 0;
            Pic_loading.TabStop = false;
            // 
            // Adv_loading
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(128, 128);
            Controls.Add(Pic_loading);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Adv_loading";
            ShowInTaskbar = false;
            Text = "Loading";
            TopMost = true;
            TransparencyKey = Color.Black;
            Load += Adv_loading_Load;
            ((System.ComponentModel.ISupportInitialize)Pic_loading).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox Pic_loading;
    }
}