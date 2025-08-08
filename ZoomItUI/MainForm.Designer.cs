namespace ZoomItUI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            pbxPen = new PictureBox();
            ntfSystem = new NotifyIcon(components);
            cmsSystem = new ContextMenuStrip(components);
            exitEToolStripMenuItem = new ToolStripMenuItem();
            tmrSystem = new System.Windows.Forms.Timer(components);
            pbxClear = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbxPen).BeginInit();
            cmsSystem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbxClear).BeginInit();
            SuspendLayout();
            // 
            // pbxPen
            // 
            pbxPen.Dock = DockStyle.Left;
            pbxPen.Image = Properties.Resources.Pen;
            pbxPen.Location = new Point(5, 5);
            pbxPen.MaximumSize = new Size(26, 26);
            pbxPen.MinimumSize = new Size(26, 26);
            pbxPen.Name = "pbxPen";
            pbxPen.Size = new Size(26, 26);
            pbxPen.SizeMode = PictureBoxSizeMode.Zoom;
            pbxPen.TabIndex = 0;
            pbxPen.TabStop = false;
            pbxPen.Click += pbxPen_Click;
            // 
            // ntfSystem
            // 
            ntfSystem.ContextMenuStrip = cmsSystem;
            ntfSystem.Icon = (Icon)resources.GetObject("ntfSystem.Icon");
            ntfSystem.Text = "ZoomItUI";
            ntfSystem.Visible = true;
            // 
            // cmsSystem
            // 
            cmsSystem.Items.AddRange(new ToolStripItem[] { exitEToolStripMenuItem });
            cmsSystem.Name = "cmsSystem";
            cmsSystem.Size = new Size(112, 26);
            // 
            // exitEToolStripMenuItem
            // 
            exitEToolStripMenuItem.Name = "exitEToolStripMenuItem";
            exitEToolStripMenuItem.Size = new Size(111, 22);
            exitEToolStripMenuItem.Text = "Exit(&E)";
            exitEToolStripMenuItem.Click += exitEToolStripMenuItem_Click;
            // 
            // tmrSystem
            // 
            tmrSystem.Enabled = true;
            tmrSystem.Interval = 1000;
            tmrSystem.Tick += tmrSystem_Tick;
            // 
            // pbxClear
            // 
            pbxClear.Dock = DockStyle.Right;
            pbxClear.Image = Properties.Resources.Exit;
            pbxClear.Location = new Point(41, 5);
            pbxClear.MaximumSize = new Size(26, 26);
            pbxClear.MinimumSize = new Size(26, 26);
            pbxClear.Name = "pbxClear";
            pbxClear.Size = new Size(26, 26);
            pbxClear.SizeMode = PictureBoxSizeMode.Zoom;
            pbxClear.TabIndex = 1;
            pbxClear.TabStop = false;
            pbxClear.Click += pbxClear_Click;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(72, 36);
            Controls.Add(pbxClear);
            Controls.Add(pbxPen);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(72, 36);
            MinimizeBox = false;
            MinimumSize = new Size(72, 36);
            Name = "MainForm";
            Padding = new Padding(5);
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "ZoomItUI";
            TopMost = true;
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pbxPen).EndInit();
            cmsSystem.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbxClear).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbxPen;
        private NotifyIcon ntfSystem;
        private ContextMenuStrip cmsSystem;
        private ToolStripMenuItem exitEToolStripMenuItem;
        private System.Windows.Forms.Timer tmrSystem;
        private PictureBox pbxClear;
    }
}
