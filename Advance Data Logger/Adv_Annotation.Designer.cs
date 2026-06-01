namespace Advance_Data_Logger
{
    partial class Adv_Annotation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adv_Annotation));
            textBox1 = new TextBox();
            Chk_get_latest = new CheckBox();
            Chk_show_no_remarks = new CheckBox();
            checkBox1 = new CheckBox();
            Dgv_annotation = new DataGridView();
            richTextBox1 = new RichTextBox();
            Btn_save = new Button();
            Btn_delete = new Button();
            Btn_refresh = new Button();
            Chrt_annotation = new ScottPlot.WinForms.FormsPlot();
            ((System.ComponentModel.ISupportInitialize)Dgv_annotation).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.Location = new Point(12, 37);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(1240, 29);
            textBox1.TabIndex = 5;
            // 
            // Chk_get_latest
            // 
            Chk_get_latest.AutoSize = true;
            Chk_get_latest.Location = new Point(12, 12);
            Chk_get_latest.Name = "Chk_get_latest";
            Chk_get_latest.Size = new Size(119, 19);
            Chk_get_latest.TabIndex = 1;
            Chk_get_latest.Text = "Get Latest Update";
            Chk_get_latest.UseVisualStyleBackColor = true;
            Chk_get_latest.CheckedChanged += Chk_get_latest_CheckedChanged;
            // 
            // Chk_show_no_remarks
            // 
            Chk_show_no_remarks.AutoSize = true;
            Chk_show_no_remarks.Location = new Point(137, 12);
            Chk_show_no_remarks.Name = "Chk_show_no_remarks";
            Chk_show_no_remarks.Size = new Size(131, 19);
            Chk_show_no_remarks.TabIndex = 2;
            Chk_show_no_remarks.Text = "Show Remarks Only";
            Chk_show_no_remarks.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(274, 12);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(131, 19);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "Show Remarks Only";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // Dgv_annotation
            // 
            Dgv_annotation.AllowUserToAddRows = false;
            Dgv_annotation.AllowUserToDeleteRows = false;
            Dgv_annotation.AllowUserToOrderColumns = true;
            Dgv_annotation.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Dgv_annotation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv_annotation.Location = new Point(12, 72);
            Dgv_annotation.Name = "Dgv_annotation";
            Dgv_annotation.ReadOnly = true;
            Dgv_annotation.RowTemplate.Height = 25;
            Dgv_annotation.Size = new Size(1240, 113);
            Dgv_annotation.TabIndex = 6;
            // 
            // richTextBox1
            // 
            richTextBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox1.Location = new Point(12, 520);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(1240, 29);
            richTextBox1.TabIndex = 7;
            richTextBox1.Text = "";
            // 
            // Btn_save
            // 
            Btn_save.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Btn_save.Location = new Point(1617, 497);
            Btn_save.Name = "Btn_save";
            Btn_save.Size = new Size(75, 23);
            Btn_save.TabIndex = 8;
            Btn_save.Text = "Save";
            Btn_save.UseVisualStyleBackColor = true;
            Btn_save.Click += Btn_save_Click;
            // 
            // Btn_delete
            // 
            Btn_delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Btn_delete.Location = new Point(1617, 526);
            Btn_delete.Name = "Btn_delete";
            Btn_delete.Size = new Size(75, 23);
            Btn_delete.TabIndex = 9;
            Btn_delete.Text = "Delete";
            Btn_delete.UseVisualStyleBackColor = true;
            // 
            // Btn_refresh
            // 
            Btn_refresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Btn_refresh.Location = new Point(1617, 9);
            Btn_refresh.Name = "Btn_refresh";
            Btn_refresh.Size = new Size(75, 23);
            Btn_refresh.TabIndex = 4;
            Btn_refresh.Text = "Refresh";
            Btn_refresh.UseVisualStyleBackColor = true;
            // 
            // Chrt_annotation
            // 
            Chrt_annotation.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Chrt_annotation.BackColor = Color.White;
            Chrt_annotation.DisplayScale = 1F;
            Chrt_annotation.Location = new Point(12, 191);
            Chrt_annotation.Name = "Chrt_annotation";
            Chrt_annotation.Size = new Size(1240, 323);
            Chrt_annotation.TabIndex = 10;
            // 
            // Adv_Annotation
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1264, 561);
            Controls.Add(Chrt_annotation);
            Controls.Add(Btn_refresh);
            Controls.Add(Btn_delete);
            Controls.Add(Btn_save);
            Controls.Add(richTextBox1);
            Controls.Add(Dgv_annotation);
            Controls.Add(checkBox1);
            Controls.Add(Chk_show_no_remarks);
            Controls.Add(Chk_get_latest);
            Controls.Add(textBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Adv_Annotation";
            Text = "Add Notes : SBP Index";
            FormClosing += Adv_Annotation_FormClosing;
            Load += Adv_Annotation_Load;
            ((System.ComponentModel.ISupportInitialize)Dgv_annotation).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private CheckBox Chk_get_latest;
        private CheckBox Chk_show_no_remarks;
        private CheckBox checkBox1;
        private DataGridView Dgv_annotation;
        private RichTextBox richTextBox1;
        private Button Btn_save;
        private Button Btn_delete;
        private Button Btn_refresh;
        private ScottPlot.WinForms.FormsPlot Chrt_annotation;
    }
}