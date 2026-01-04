using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SuperBattleCity
{
    public partial class Menu : Form
    {
        private SoundBoard soundBoard;
        public Menu()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            soundBoard = new SoundBoard();
            soundBoard.Menu();
            Timer timer = new Timer();
            timer.Interval = 500;
            timer.Tick += Timer_Tick;
            timer.Start();
            if (File.Exists("Highscores.txt"))
            {
                timer.Tick += Timer_Tick2;
            }
            else
            {
                Scorelabel.Visible = false;
                pictureBox4.Visible = false;
            }


        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            pictureBox2.Visible = !pictureBox2.Visible; // Toggle the visibility
        }
        private void Timer_Tick2(object sender, EventArgs e)
        {
            Scorelabel.Visible = !Scorelabel.Visible; // Toggle the visibility
            pictureBox4.Visible = !pictureBox4.Visible;
        }


        private void pictureBox2_Click_1(object sender, EventArgs e)
        {
            soundBoard.StartSound();
            Stage1 stage1 = new Stage1();
            stage1.Show();
            this.Hide();
        }

        private void pictureBox3_Click_1(object sender, EventArgs e)
        {
            soundBoard.StartSound();
            Stage1 stage1 = new Stage1();
            stage1.Show();
            this.Hide();
        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            Score score = new Score();
            score.Show();
            this.Hide();
        }

        private void Scorelabel_Click_1(object sender, EventArgs e)
        {

            Score score = new Score();
            score.Show();
            this.Hide();
        }
    }
}
