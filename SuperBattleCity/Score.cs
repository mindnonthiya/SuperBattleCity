using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace SuperBattleCity
{
    public partial class Score : Form
    {
        ScoreData _score;
        bool _win_lose;
        string[][] Highscores = new string[][] { };
        public Score()
        {
            InitializeComponent();
            labelscore.Text = "";
            this.StartPosition = FormStartPosition.CenterScreen;
            Timer timer = new Timer();
            timer.Interval = 500;
            timer.Tick += Timer_Tick;
            timer.Start();
        }
        public Score(ScoreData score, bool win_lose)
        {
            InitializeComponent();
            labelscore.Text = "";
            this.StartPosition = FormStartPosition.CenterScreen;
            _win_lose = win_lose;
            _score = score;
            Win_Lose();
            SaveHighScores();
            Timer timer = new Timer();
            timer.Interval = 250;
            timer.Tick += Timer_Tick;
            timer.Start();

        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            pictureBox1.Visible = !pictureBox1.Visible; // Toggle the visibility
        }
        public void Win_Lose()
        {
            if (_win_lose)
            {
                WinLoselabel.Text = "Congratulations!";
            }
            else
            {
                WinLoselabel.Text = "Try Again!";

            }
        }
        private void SaveHighScores()
        {
            string filePath = "Highscores.txt";
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
                Highscores = new string[0][];
            }
            else
            {
                string[] lines = File.ReadAllLines(filePath);
                Highscores = new string[lines.Length][];
                for (int i = 0; i < lines.Length; i++)
                {
                    Highscores[i] = new string[] { lines[i].Trim() };
                }
            }

            // Add the new score entry
            var newScoreEntry = new string[] { _score.Score.ToString() };
            var newHighscoresList = new List<string[]>(Highscores);
            newHighscoresList.Add(newScoreEntry);

            // Sort the scores in descending order without LINQ
            for (int i = 0; i < newHighscoresList.Count; i++)
            {
                for (int j = i + 1; j < newHighscoresList.Count; j++)
                {
                    if (int.Parse(newHighscoresList[j][0]) > int.Parse(newHighscoresList[i][0]))
                    {
                        var temp = newHighscoresList[i];
                        newHighscoresList[i] = newHighscoresList[j];
                        newHighscoresList[j] = temp;
                    }
                }
            }

            // Keep only the top 5 scores
            Highscores = newHighscoresList.Take(5).ToArray();

            // Write the top 5 scores to the file
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var score in Highscores)
                {
                    writer.WriteLine(score[0]);
                }
            }
        }

        private void Score_Load(object sender, EventArgs e)
        {
            string filePath = "Highscores.txt";
            string[] lines = File.ReadAllLines(filePath);
            string[][] players = new string[lines.Length][];

            for (int i = 0; i < lines.Length; i++)
            {
                players[i] = new string[] { lines[i].Trim() };
            }
            foreach (string[] text in players)
            {
                if (text.Length == 1)  // Ensure valid score entry
                {
                    string playerScore = text[0];
                    int index = Array.IndexOf(players, text) + 1;
                    labelscore.Text += index + " : " + playerScore + Environment.NewLine;
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Close();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            // สร้าง instance ของฟอร์ม Menu
            Menu menuForm = new Menu();

            // แสดงฟอร์ม Menu
            menuForm.Show();

            // ปิดฟอร์มเกมปัจจุบันเพื่อกลับไปที่เมนู
            this.Close();
        }
    }
}
