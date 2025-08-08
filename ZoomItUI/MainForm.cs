namespace ZoomItUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Screen screen = Screen.FromControl(this);
            Rectangle workingArea = screen.WorkingArea;
            int newX = workingArea.Left + (workingArea.Width - this.Width) / 2;
            int newY = workingArea.Bottom - this.Height;
            this.Location = new Point(newX, newY);
        }

        private void exitEToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pbxPen_Click(object sender, EventArgs e)
        {
            SendKeys.Send("^d");
        }

        private void pbxClear_Click(object sender, EventArgs e)
        {
            SendKeys.Send("{ESC}");
        }

        private void tmrSystem_Tick(object sender, EventArgs e)
        {
            this.TopMost = true;
        }

    }
}
