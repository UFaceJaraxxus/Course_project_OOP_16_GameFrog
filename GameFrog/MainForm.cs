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
            int maxDistance = 2;
            var distance = Math.Abs(clickedPicture.Location.X - emptyPictureBox.Location.X) / emptyPictureBox.Size.Width;

            if (distance > maxDistance)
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
            if (GameWin())
            {
                string resultText;
                int minRequiredMoves = 24;

                if (_moveCount == minRequiredMoves)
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

        private bool GameWin()
        {
            int[] leftTargets = { 550, 660, 770, 880 };
            int[] rightTargets = { 0, 110, 220, 330 };

            return CheckFrogs(_leftFrogs, leftTargets) && CheckFrogs(_rightFrogs, rightTargets);
        }

        private bool CheckFrogs(List<PictureBox> frogs, int[] targetPositions)
        {
            int check = 0;

            foreach (var frog in frogs)
            {
                for (int i = 0; i < targetPositions.Length; i++)
                {
                    if (frog.Location.X == targetPositions[i])
                    {
                        check++;
                        break;
                    }
                }
            }

            return check == targetPositions.Length;
        }
    }
}