namespace GameFrog
{
    partial class EndForm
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
            endPictureBox = new PictureBox();
            restartButton = new Button();
            exitButton = new Button();
            endTextLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)endPictureBox).BeginInit();
            SuspendLayout();
            // 
            // endPictureBox
            // 
            endPictureBox.Image = Properties.Resources.Win;
            endPictureBox.Location = new Point(0, 0);
            endPictureBox.Name = "endPictureBox";
            endPictureBox.Size = new Size(203, 169);
            endPictureBox.TabIndex = 0;
            endPictureBox.TabStop = false;
            // 
            // restartButton
            // 
            restartButton.Location = new Point(12, 234);
            restartButton.Name = "restartButton";
            restartButton.Size = new Size(75, 23);
            restartButton.TabIndex = 1;
            restartButton.Text = "Рестарт";
            restartButton.UseVisualStyleBackColor = true;
            restartButton.Click += restartButton_Click;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(116, 234);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(75, 23);
            exitButton.TabIndex = 2;
            exitButton.Text = "Выход";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // endTextLabel
            // 
            endTextLabel.Anchor = AnchorStyles.Left;
            endTextLabel.Location = new Point(0, 172);
            endTextLabel.Name = "endTextLabel";
            endTextLabel.Size = new Size(203, 59);
            endTextLabel.TabIndex = 3;
            endTextLabel.Text = "Текст";
            endTextLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // EndForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(204, 269);
            Controls.Add(endTextLabel);
            Controls.Add(exitButton);
            Controls.Add(restartButton);
            Controls.Add(endPictureBox);
            FormBorderStyle = FormBorderStyle.None;
            Name = "EndForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Попрыгушки";
            ((System.ComponentModel.ISupportInitialize)endPictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox endPictureBox;
        private Button restartButton;
        private Button exitButton;
        private Label endTextLabel;
    }
}