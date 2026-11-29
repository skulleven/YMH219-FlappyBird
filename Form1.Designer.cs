namespace FlappyBird
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pipeDown = new PictureBox();
            pipeUp = new PictureBox();
            Bird = new PictureBox();
            scoreText = new Label();
            ((System.ComponentModel.ISupportInitialize)pipeDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pipeUp).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Bird).BeginInit();
            SuspendLayout();
            // 
            // pipeDown
            // 
            pipeDown.BackColor = Color.Transparent;
            pipeDown.Image = Properties.Resources.pipe_green;
            pipeDown.Location = new Point(747, 242);
            pipeDown.Name = "pipeDown";
            pipeDown.Size = new Size(54, 345);
            pipeDown.TabIndex = 0;
            pipeDown.TabStop = false;
            // 
            // pipeUp
            // 
            pipeUp.BackColor = Color.Transparent;
            pipeUp.Image = Properties.Resources.pipe_green_top;
            pipeUp.InitialImage = Properties.Resources.pipe_green;
            pipeUp.Location = new Point(747, -192);
            pipeUp.Name = "pipeUp";
            pipeUp.Size = new Size(53, 322);
            pipeUp.TabIndex = 1;
            pipeUp.TabStop = false;
            // 
            // Bird
            // 
            Bird.BackColor = Color.Transparent;
            Bird.Image = Properties.Resources.yellowbird_midflap;
            Bird.Location = new Point(36, 166);
            Bird.Name = "Bird";
            Bird.Size = new Size(36, 27);
            Bird.TabIndex = 2;
            Bird.TabStop = false;
            // 
            // scoreText
            // 
            scoreText.AutoSize = true;
            scoreText.Location = new Point(12, 426);
            scoreText.Name = "scoreText";
            scoreText.Size = new Size(109, 15);
            scoreText.TabIndex = 3;
            scoreText.Text = "Press Space to Start";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = Properties.Resources.background_day;
            ClientSize = new Size(800, 450);
            Controls.Add(scoreText);
            Controls.Add(Bird);
            Controls.Add(pipeUp);
            Controls.Add(pipeDown);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Flappy Bird";
            ((System.ComponentModel.ISupportInitialize)pipeDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)pipeUp).EndInit();
            ((System.ComponentModel.ISupportInitialize)Bird).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pipeDown;
        private PictureBox pipeUp;
        private PictureBox Bird;
        private Label scoreText;
    }
}
