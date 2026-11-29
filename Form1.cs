using System.Diagnostics;
using System.Windows.Forms.VisualStyles;

namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        private const int margin = 100;
        private const float gravity = 1f;
        private const int jumpHeight = 10;
        private int velocity = 0;
        private int score = 0;
        public Form1()
        {
            InitializeComponent();
            SetupTimer();
            this.KeyPreview = true;
            this.KeyDown += PlayerController;
        }
        private void SetupTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 20; // Set the interval to 1000 milliseconds (1 second)
            timer.Tick += Timer_Tick;
            timer.Start();
        }
        private void Gravity()
        {
            velocity += (int)(gravity * (timer.Interval / 20f));
            Debug.WriteLine("Velocity: " + velocity);
            Bird.Top += (int)velocity;
        }
        private void Collision()
        {
            if (Bird.Bounds.IntersectsWith(pipeDown.Bounds) || Bird.Bounds.IntersectsWith(pipeUp.Bounds) || Bird.Top < 0 || Bird.Bottom > this.ClientSize.Height)
            {
                Debug.WriteLine("Collision detected!");
            }
        }
        private void ScoreCalculation()
        {
            score += (int)((timer.Interval / 20f));
            scoreText.Text = "Score: " + score.ToString();
        }
        private void PlayerController(object sender, KeyEventArgs e)
        {   
            if (e.KeyCode == Keys.Space)
            {
                velocity = -jumpHeight;
            }
        }
        private void ResetPipes()
        {
            if (pipeDown.Location.X <= pipeDown.Width - 150)
            {
                pipeDown.Left = this.Width;
                pipeUp.Left = this.Width;

                int minGapTop = Math.Max(0, this.ClientSize.Height - pipeDown.Height - margin);
                int maxGapTop = Math.Min(pipeUp.Height, this.ClientSize.Height - margin);
                if (minGapTop > maxGapTop)
                {
                    minGapTop = 0;
                    maxGapTop = Math.Max(0, this.ClientSize.Height - margin);
                }

                int gapTop = Random.Shared.Next(minGapTop, maxGapTop + 1);
                pipeUp.Top = gapTop - pipeUp.Height;
                pipeDown.Top = gapTop + margin;
            }
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            pipeDown.Left -= 5; // Move the picture box to the left by 5 pixels
            pipeUp.Left -= 5; // Move the picture box to the left by 5 pixels
            ResetPipes();
            Gravity();
            Collision();
            ScoreCalculation();
            Debug.WriteLine("Velocity: " + velocity);
        }
    }
}
