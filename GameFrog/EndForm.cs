namespace GameFrog
{
    public partial class EndForm : Form
    {
        public EndForm(string message)
        {
            InitializeComponent();
            endTextLabel.Text = message;
        }

        private void restartButton_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}