namespace GameFrog
{
    public partial class MainForm : Form
    {
        private List<PictureBox> _leftFrogs;
        private List<PictureBox> _rightFrogs;

        private int _moveCount = 0;

        public MainForm()
        {
            InitializeComponent();

            _leftFrogs = new List<PictureBox>
            {
                rightFrogPictureBox1,
                rightFrogPictureBox2,
                rightFrogPictureBox3,
                rightFrogPictureBox4
            };

            _rightFrogs = new List<PictureBox>
            {
                leftFrogPictureBox1,
                leftFrogPictureBox2,
                leftFrogPictureBox3,
                leftFrogPictureBox4
            };
        }

        private void PictureBoxClick(object sender, EventArgs e)
        {
            Swap((PictureBox)sender);
        }

        private void Swap(PictureBox clickedPicture)
        {
            var distance = Math.Abs(clickedPicture.Location.X - emptyPictureBox.Location.X) / emptyPictureBox.Size.Width;

            if (distance > 2)
            {
                MessageBox.Show("Так нельзя!");
            }
            else
            {
                (clickedPicture.Location, emptyPictureBox.Location) = (emptyPictureBox.Location, clickedPicture.Location);
                _moveCount++;
                moveCountLabel.Text = _moveCount.ToString();
                EndOfGame();
            }
        }

        private void EndOfGame()
        {
            int leftCount = 0;

            foreach (var leftFrog in _leftFrogs)
            {
                if (leftFrog.Location.X == 550 || leftFrog.Location.X == 660 || leftFrog.Location.X == 770 || leftFrog.Location.X == 880)
                {
                    leftCount++;
                }
            }

            int rightCount = 0;

            foreach (var rightFrog in _rightFrogs)
            {
                if (rightFrog.Location.X == 0 || rightFrog.Location.X == 110 || rightFrog.Location.X == 220 || rightFrog.Location.X == 330)
                {
                    rightCount++;
                }
            }

            if (leftCount == 4 && rightCount == 4)
            {
                string resultText;

                if (_moveCount == 24)
                {
                    resultText = $"Поздравляю! Вы прошли игру за минимальное количество шагов (количество шагов: {_moveCount})";
                }
                else
                {
                    resultText = $"Поздравляю! Вы прошли игру (количество шагов: {_moveCount})";
                }

                EndForm endForm = new EndForm(resultText);
                endForm.Show();
                this.Hide();
            }
        }
    }
}