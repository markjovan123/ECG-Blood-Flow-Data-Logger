namespace Advance_Data_Logger
{
    partial class Adv_Log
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Adv_Log));
            Txt_log = new RichTextBox();
            MenuStrip1 = new MenuStrip();
            FileToolStripMenuItem = new ToolStripMenuItem();
            SaveLogToolStripMenuItem = new ToolStripMenuItem();
            CloseToolStripMenuItem = new ToolStripMenuItem();
            EditToolStripMenuItem = new ToolStripMenuItem();
            CopyAllToolStripMenuItem = new ToolStripMenuItem();
            ClearToolStripMenuItem = new ToolStripMenuItem();
            dumpToolStripMenuItem = new ToolStripMenuItem();
            Channel1ToolStripMenuItem = new ToolStripMenuItem();
            Channel2ToolStripMenuItem = new ToolStripMenuItem();
            Channel3ToolStripMenuItem = new ToolStripMenuItem();
            Channel4ToolStripMenuItem = new ToolStripMenuItem();
            Channel5ToolStripMenuItem = new ToolStripMenuItem();
            Channel6ToolStripMenuItem = new ToolStripMenuItem();
            SBPIndexToolStripMenuItem = new ToolStripMenuItem();
            PreviousRTimeToolStripMenuItem = new ToolStripMenuItem();
            FlowLowTimeToolStripMenuItem = new ToolStripMenuItem();
            FlowHighTimeToolStripMenuItem = new ToolStripMenuItem();
            RRTimeToolStripMenuItem = new ToolStripMenuItem();
            CTimeToolStripMenuItem = new ToolStripMenuItem();
            TuTimeToolStripMenuItem = new ToolStripMenuItem();
            StreamBufferToolStripMenuItem = new ToolStripMenuItem();
            ContextMenuStrip1 = new ContextMenuStrip(components);
            CopyToolStripMenuItem = new ToolStripMenuItem();
            ClearAllToolStripMenuItem = new ToolStripMenuItem();
            OpenFileLocationToolStripMenuItem = new ToolStripMenuItem();
            RightClickCloseToolStripMenuItem = new ToolStripMenuItem();
            aPIDebugToolStripMenuItem = new ToolStripMenuItem();
            MenuStrip1.SuspendLayout();
            ContextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Txt_log
            // 
            Txt_log.Dock = DockStyle.Fill;
            Txt_log.Location = new Point(0, 24);
            Txt_log.Name = "Txt_log";
            Txt_log.ReadOnly = true;
            Txt_log.Size = new Size(624, 297);
            Txt_log.TabIndex = 0;
            Txt_log.Text = "";
            Txt_log.MouseDown += Txt_log_MouseDown;
            // 
            // MenuStrip1
            // 
            MenuStrip1.Items.AddRange(new ToolStripItem[] { FileToolStripMenuItem, EditToolStripMenuItem, dumpToolStripMenuItem });
            MenuStrip1.Location = new Point(0, 0);
            MenuStrip1.Name = "MenuStrip1";
            MenuStrip1.Size = new Size(624, 24);
            MenuStrip1.TabIndex = 1;
            MenuStrip1.Text = "MenuStrip1";
            // 
            // FileToolStripMenuItem
            // 
            FileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { SaveLogToolStripMenuItem, CloseToolStripMenuItem });
            FileToolStripMenuItem.Name = "FileToolStripMenuItem";
            FileToolStripMenuItem.Size = new Size(37, 20);
            FileToolStripMenuItem.Text = "File";
            // 
            // SaveLogToolStripMenuItem
            // 
            SaveLogToolStripMenuItem.Name = "SaveLogToolStripMenuItem";
            SaveLogToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            SaveLogToolStripMenuItem.Size = new Size(180, 22);
            SaveLogToolStripMenuItem.Text = "Save";
            SaveLogToolStripMenuItem.Click += SaveLogToolStripMenuItem_Click;
            // 
            // CloseToolStripMenuItem
            // 
            CloseToolStripMenuItem.Name = "CloseToolStripMenuItem";
            CloseToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.L;
            CloseToolStripMenuItem.Size = new Size(180, 22);
            CloseToolStripMenuItem.Text = "Close";
            CloseToolStripMenuItem.Click += CloseToolStripMenuItem_Click;
            // 
            // EditToolStripMenuItem
            // 
            EditToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { CopyAllToolStripMenuItem, ClearToolStripMenuItem });
            EditToolStripMenuItem.Name = "EditToolStripMenuItem";
            EditToolStripMenuItem.Size = new Size(39, 20);
            EditToolStripMenuItem.Text = "Edit";
            // 
            // CopyAllToolStripMenuItem
            // 
            CopyAllToolStripMenuItem.Name = "CopyAllToolStripMenuItem";
            CopyAllToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.A;
            CopyAllToolStripMenuItem.Size = new Size(161, 22);
            CopyAllToolStripMenuItem.Text = "Copy All";
            CopyAllToolStripMenuItem.Click += CopyAllToolStripMenuItem_Click;
            // 
            // ClearToolStripMenuItem
            // 
            ClearToolStripMenuItem.Name = "ClearToolStripMenuItem";
            ClearToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.L;
            ClearToolStripMenuItem.Size = new Size(161, 22);
            ClearToolStripMenuItem.Text = "Clear";
            ClearToolStripMenuItem.Click += ClearToolStripMenuItem_Click;
            // 
            // dumpToolStripMenuItem
            // 
            dumpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { Channel1ToolStripMenuItem, Channel2ToolStripMenuItem, Channel3ToolStripMenuItem, Channel4ToolStripMenuItem, Channel5ToolStripMenuItem, Channel6ToolStripMenuItem, SBPIndexToolStripMenuItem, PreviousRTimeToolStripMenuItem, FlowLowTimeToolStripMenuItem, FlowHighTimeToolStripMenuItem, RRTimeToolStripMenuItem, CTimeToolStripMenuItem, TuTimeToolStripMenuItem, StreamBufferToolStripMenuItem, aPIDebugToolStripMenuItem });
            dumpToolStripMenuItem.Name = "dumpToolStripMenuItem";
            dumpToolStripMenuItem.Size = new Size(52, 20);
            dumpToolStripMenuItem.Text = "Dump";
            // 
            // Channel1ToolStripMenuItem
            // 
            Channel1ToolStripMenuItem.Name = "Channel1ToolStripMenuItem";
            Channel1ToolStripMenuItem.Size = new Size(180, 22);
            Channel1ToolStripMenuItem.Text = "Channel 1";
            Channel1ToolStripMenuItem.Click += Channel1ToolStripMenuItem_Click;
            // 
            // Channel2ToolStripMenuItem
            // 
            Channel2ToolStripMenuItem.Name = "Channel2ToolStripMenuItem";
            Channel2ToolStripMenuItem.Size = new Size(180, 22);
            Channel2ToolStripMenuItem.Text = "Channel 2";
            // 
            // Channel3ToolStripMenuItem
            // 
            Channel3ToolStripMenuItem.Name = "Channel3ToolStripMenuItem";
            Channel3ToolStripMenuItem.Size = new Size(180, 22);
            Channel3ToolStripMenuItem.Text = "Channel 3";
            // 
            // Channel4ToolStripMenuItem
            // 
            Channel4ToolStripMenuItem.Name = "Channel4ToolStripMenuItem";
            Channel4ToolStripMenuItem.Size = new Size(180, 22);
            Channel4ToolStripMenuItem.Text = "Channel 4";
            // 
            // Channel5ToolStripMenuItem
            // 
            Channel5ToolStripMenuItem.Name = "Channel5ToolStripMenuItem";
            Channel5ToolStripMenuItem.Size = new Size(180, 22);
            Channel5ToolStripMenuItem.Text = "Channel 5";
            // 
            // Channel6ToolStripMenuItem
            // 
            Channel6ToolStripMenuItem.Name = "Channel6ToolStripMenuItem";
            Channel6ToolStripMenuItem.Size = new Size(180, 22);
            Channel6ToolStripMenuItem.Text = "Channel 6";
            // 
            // SBPIndexToolStripMenuItem
            // 
            SBPIndexToolStripMenuItem.Name = "SBPIndexToolStripMenuItem";
            SBPIndexToolStripMenuItem.Size = new Size(180, 22);
            SBPIndexToolStripMenuItem.Text = "SBP Index";
            // 
            // PreviousRTimeToolStripMenuItem
            // 
            PreviousRTimeToolStripMenuItem.Name = "PreviousRTimeToolStripMenuItem";
            PreviousRTimeToolStripMenuItem.Size = new Size(180, 22);
            PreviousRTimeToolStripMenuItem.Text = "Previous R Time";
            // 
            // FlowLowTimeToolStripMenuItem
            // 
            FlowLowTimeToolStripMenuItem.Name = "FlowLowTimeToolStripMenuItem";
            FlowLowTimeToolStripMenuItem.Size = new Size(180, 22);
            FlowLowTimeToolStripMenuItem.Text = "Flow Low Time";
            // 
            // FlowHighTimeToolStripMenuItem
            // 
            FlowHighTimeToolStripMenuItem.Name = "FlowHighTimeToolStripMenuItem";
            FlowHighTimeToolStripMenuItem.Size = new Size(180, 22);
            FlowHighTimeToolStripMenuItem.Text = "Flow High Time";
            // 
            // RRTimeToolStripMenuItem
            // 
            RRTimeToolStripMenuItem.Name = "RRTimeToolStripMenuItem";
            RRTimeToolStripMenuItem.Size = new Size(180, 22);
            RRTimeToolStripMenuItem.Text = "RR Time";
            // 
            // CTimeToolStripMenuItem
            // 
            CTimeToolStripMenuItem.Name = "CTimeToolStripMenuItem";
            CTimeToolStripMenuItem.Size = new Size(180, 22);
            CTimeToolStripMenuItem.Text = "C Time";
            // 
            // TuTimeToolStripMenuItem
            // 
            TuTimeToolStripMenuItem.Name = "TuTimeToolStripMenuItem";
            TuTimeToolStripMenuItem.Size = new Size(180, 22);
            TuTimeToolStripMenuItem.Text = "Tu Time";
            // 
            // StreamBufferToolStripMenuItem
            // 
            StreamBufferToolStripMenuItem.Name = "StreamBufferToolStripMenuItem";
            StreamBufferToolStripMenuItem.Size = new Size(180, 22);
            StreamBufferToolStripMenuItem.Text = "Stream Buffer";
            StreamBufferToolStripMenuItem.Click += StreamBufferToolStripMenuItem_Click;
            // 
            // ContextMenuStrip1
            // 
            ContextMenuStrip1.Items.AddRange(new ToolStripItem[] { CopyToolStripMenuItem, ClearAllToolStripMenuItem, OpenFileLocationToolStripMenuItem, RightClickCloseToolStripMenuItem });
            ContextMenuStrip1.Name = "contextMenuStrip1";
            ContextMenuStrip1.RenderMode = ToolStripRenderMode.Professional;
            ContextMenuStrip1.Size = new Size(174, 92);
            // 
            // CopyToolStripMenuItem
            // 
            CopyToolStripMenuItem.Name = "CopyToolStripMenuItem";
            CopyToolStripMenuItem.Size = new Size(173, 22);
            CopyToolStripMenuItem.Text = "Copy Selected Text";
            CopyToolStripMenuItem.Click += CopyToolStripMenuItem_Click;
            // 
            // ClearAllToolStripMenuItem
            // 
            ClearAllToolStripMenuItem.Name = "ClearAllToolStripMenuItem";
            ClearAllToolStripMenuItem.Size = new Size(173, 22);
            ClearAllToolStripMenuItem.Text = "Clear All";
            ClearAllToolStripMenuItem.Click += ClearAllToolStripMenuItem_Click;
            // 
            // OpenFileLocationToolStripMenuItem
            // 
            OpenFileLocationToolStripMenuItem.Name = "OpenFileLocationToolStripMenuItem";
            OpenFileLocationToolStripMenuItem.Size = new Size(173, 22);
            OpenFileLocationToolStripMenuItem.Text = "Open File Location";
            OpenFileLocationToolStripMenuItem.Click += OpenFileLocationToolStripMenuItem_Click;
            // 
            // RightClickCloseToolStripMenuItem
            // 
            RightClickCloseToolStripMenuItem.Name = "RightClickCloseToolStripMenuItem";
            RightClickCloseToolStripMenuItem.Size = new Size(173, 22);
            RightClickCloseToolStripMenuItem.Text = "Close";
            RightClickCloseToolStripMenuItem.Click += RightClickCloseToolStripMenuItem_Click;
            // 
            // aPIDebugToolStripMenuItem
            // 
            aPIDebugToolStripMenuItem.Name = "aPIDebugToolStripMenuItem";
            aPIDebugToolStripMenuItem.Size = new Size(180, 22);
            aPIDebugToolStripMenuItem.Text = "API Debug";
            aPIDebugToolStripMenuItem.Click += APIDebugToolStripMenuItem_Click;
            // 
            // Adv_Log
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(624, 321);
            ControlBox = false;
            Controls.Add(Txt_log);
            Controls.Add(MenuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MainMenuStrip = MenuStrip1;
            Name = "Adv_Log";
            Text = "Log";
            Load += Adv_Log_Load;
            KeyDown += Adv_Log_KeyDown;
            MenuStrip1.ResumeLayout(false);
            MenuStrip1.PerformLayout();
            ContextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox Txt_log;
        private MenuStrip MenuStrip1;
        private ToolStripMenuItem FileToolStripMenuItem;
        private ToolStripMenuItem SaveLogToolStripMenuItem;
        private ToolStripMenuItem CloseToolStripMenuItem;
        private ToolStripMenuItem EditToolStripMenuItem;
        private ToolStripMenuItem CopyAllToolStripMenuItem;
        private ToolStripMenuItem ClearToolStripMenuItem;
        private ToolStripMenuItem dumpToolStripMenuItem;
        private ToolStripMenuItem Channel1ToolStripMenuItem;
        private ToolStripMenuItem Channel2ToolStripMenuItem;
        private ToolStripMenuItem Channel3ToolStripMenuItem;
        private ToolStripMenuItem Channel4ToolStripMenuItem;
        private ToolStripMenuItem Channel5ToolStripMenuItem;
        private ToolStripMenuItem Channel6ToolStripMenuItem;
        private ToolStripMenuItem SBPIndexToolStripMenuItem;
        private ToolStripMenuItem PreviousRTimeToolStripMenuItem;
        private ToolStripMenuItem FlowLowTimeToolStripMenuItem;
        private ToolStripMenuItem FlowHighTimeToolStripMenuItem;
        private ToolStripMenuItem RRTimeToolStripMenuItem;
        private ToolStripMenuItem CTimeToolStripMenuItem;
        private ToolStripMenuItem TuTimeToolStripMenuItem;
        private ToolStripMenuItem StreamBufferToolStripMenuItem;
        private ContextMenuStrip ContextMenuStrip1;
        private ToolStripMenuItem OpenFileLocationToolStripMenuItem;
        private ToolStripMenuItem CopyToolStripMenuItem;
        private ToolStripMenuItem ClearAllToolStripMenuItem;
        private ToolStripMenuItem RightClickCloseToolStripMenuItem;
        private ToolStripMenuItem aPIDebugToolStripMenuItem;
    }
}