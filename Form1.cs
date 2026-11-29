using Microsoft.VisualBasic.Devices;
using System.Diagnostics;
using System.Media;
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
        private int highScore = 0;
        private int score = 0;
        private int secondsElapsed = 0;
        private bool isPlaying = false;
        private readonly Image yellowBirdDownflap = Properties.Resources.yellowbird_downflap;
        private readonly Image yellowBirdMidflap = Properties.Resources.yellowbird_midflap;
        private readonly Image yellowBirdUpflap = Properties.Resources.yellowbird_upflap;
        SoundPlayer wingFlap = new SoundPlayer(Properties.Resources.wing);
        SoundPlayer point = new SoundPlayer(Properties.Resources.point);
        SoundPlayer hit = new SoundPlayer(Properties.Resources.hit);
        public Form1()
        {
            InitializeComponent();
            Bird.Image = yellowBirdMidflap;
            this.KeyPreview = true;
            this.KeyDown += PlayerController;
            if(File.Exists("highscore.txt"))
            {
                string highScoreText = File.ReadAllText("highscore.txt");
                if (int.TryParse(highScoreText, out int parsedHighScore))
                {
                    highScore = parsedHighScore;
                }
            }
        }
        private void SetupTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 20; // Set the interval to 20 milliseconds (50 FPS)
            timer.Tick += Timer_Tick;
            timer.Start();
        }
        private void Gravity()
        {
            velocity += (int)(gravity * (timer.Interval / 20f));
            Debug.WriteLine("Velocity: " + velocity);
            Bird.Top += (int)velocity;
        }
        private async void PlaySoundAsync(SoundPlayer soundPlayer)
        {
            await Task.Run(() => soundPlayer.Play());
        }
        private void Collision()
        {
            if (Bird.Bounds.IntersectsWith(pipeDown.Bounds) || Bird.Bounds.IntersectsWith(pipeUp.Bounds) || Bird.Top < -20 || Bird.Bottom > this.ClientSize.Height)
            {
                PlaySoundAsync(hit);
                timer.Stop();
                if (score > highScore)
                {
                    highScore = score;
                    File.WriteAllText("highscore.txt", highScore.ToString());
                }
                isPlaying = false;
                pipeUp.Left = this.Width;
                pipeDown.Left = this.Width;
                Bird.Left = 42;
                Bird.Top = 163;
                MessageBox.Show("Game Over! Your score: " + score.ToString(), "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
                score = 0;
                scoreText.Text = "Press Space to Start";
            }
        }
        private void ScoreCalculation()
        {
            if(pipeDown.Location.X + pipeDown.Width < Bird.Location.X && !pipeDown.Tag.Equals("scored"))
            {
                score++;
                pipeDown.Tag = "scored";
                PlaySoundAsync(point);
            }
            scoreText.Text = "Score: " + score.ToString();
        }
        private void PlayerController(object sender, KeyEventArgs e)
        {   
            if (e.KeyCode == Keys.Space)
            {
                if(isPlaying == false)
                {
                    SetupTimer();
                    isPlaying = true;
                    pipeDown.Tag = "not scored";
                }
                velocity = -jumpHeight;

                PlaySoundAsync(wingFlap);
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
                pipeDown.Tag = "not scored";
            }
        }
        private void UpdateBirdImage()
        {
            if (ReferenceEquals(Bird.Image, yellowBirdDownflap))
            {
                Bird.Image = yellowBirdMidflap;
            }
            else if (ReferenceEquals(Bird.Image, yellowBirdMidflap))
            {
                Bird.Image = yellowBirdUpflap;
            }
            else
            {
                Bird.Image = yellowBirdDownflap;
            }
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            secondsElapsed++;
            if(secondsElapsed == 15) // 15 ticks * 20 ms = 300 ms
            {
                UpdateBirdImage();
                secondsElapsed = 0;
            }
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
