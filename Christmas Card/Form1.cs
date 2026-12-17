using System.Media;

namespace Christmas_Card
{
    public partial class Form1 : Form
    {
        SoundPlayer player = new SoundPlayer("C:\\Users\\PCK202\\Desktop\\music\\JingleBellsUkulele.wav");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;
            player.Play();
        }

        private void stop_Click(object sender, EventArgs e)
        {
            player.Stop();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
