namespace FlappyBird
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        public Form1()
        {
            InitializeComponent();
            SetupTimer();
        }
        private void SetupTimer()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 20; // Set the interval to 1000 milliseconds (1 second)
            timer.Tick += Timer_Tick;
            timer.Start();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            pipeDown.Left -= 5; // Move the picture box to the left by 5 pixels
            pipeUp.Left -= 5; // Move the picture box to the left by 5 pixels
        }
    }
}
