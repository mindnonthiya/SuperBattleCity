using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class GameController_Stage1
    {
        private Stage1 _form;
        Grenade_Stage1 grenade;
        HQShield_Stage1 hQShield;
        Freeze_Stage1 freeze;
        StarUpgrade_Stage1 starUpgrade;
        TankLifeUp_Stage1 lifeUp;
        TankShield_Stage1 tankShield;
        ScoreData score;
        private SoundBoard soundBoard;


        public GameController_Stage1(Stage1 form, Grenade_Stage1 _grenade, HQShield_Stage1 HqShield,
                              Freeze_Stage1 _freeze, StarUpgrade_Stage1 _starUpgrade,
                              TankLifeUp_Stage1 _lifeUp, TankShield_Stage1 _tankShield, ScoreData _score)
        {
            soundBoard = new SoundBoard();
            _form = form;
            grenade = _grenade;
            hQShield = HqShield;
            freeze = _freeze;
            starUpgrade = _starUpgrade;
            lifeUp = _lifeUp;
            tankShield = _tankShield;
            score = _score;

        }
        public void Tank_Shooted()
        {
            _form.Tank_Lives--;
            if (_form.Tank_Lives > 0)
            {
                soundBoard.Shooted();
                tankShield.PowerUp_Helmet();
                _form.Lives_label1.Text = (_form.Tank_Lives - 1).ToString();
                _form.Tank_pictureBox1.Location = new Point(200, 575);
                _form.Tank_pictureBox1.BackgroundImage = Properties.Resources.Tank_First_Tier_1;

                _form.Tank_First_Tier = true;
                _form.Tank_Second_Tier = false;
                _form.Tank_Third_Tier = false;
                _form.Tank_Fourth_Tier = false;

            }
            else
            {
                soundBoard.Lose();
                grenade.PowerUp_Grenade();
                _form.Game_Over = true;
                foreach (Control c in _form.Main_panel1.Controls)
                {
                    if (c.GetType() == typeof(PictureBox))
                    {
                        PictureBox pb = c as PictureBox;

                        if (pb.BackColor == Color.Black)
                        {
                            pb.Dispose();
                        }
                    }
                }
                Timer CheckTimer = new Timer();
                CheckTimer.Interval = 2000; // 2 seconds
                CheckTimer.Tick += LoseCheckTimer_Tick; // Assign the method as the event handler
                CheckTimer.Start();
                


            }
        }
        

        public void PowerUp_Timer_Tick(object sender, EventArgs e)
        {
            if (score == null)
            {
                score = new ScoreData();
            }
            foreach (Control c in _form.Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;
                    if (pb.BackColor == Color.Black)
                    {
                        if (pb.Visible)
                        {
                            pb.Visible = false;
                        }
                        else
                        {
                            pb.Visible = true;
                        }
                        if (pb.Bounds.IntersectsWith(_form.Tank_pictureBox1.Bounds))
                        {
                            if (pb.Name.Contains("Grenade"))
                            {
                                grenade.PowerUp_Grenade();
                            }
                            else if (pb.Name.Contains("Shovel"))
                            {
                                hQShield.PowerUp_Shovel();
                            }
                            else if (pb.Name.Contains("Timer"))
                            {
                                freeze.PowerUp_Timer();
                            }
                            else if (pb.Name.Contains("Star"))
                            {
                                starUpgrade.PowerUp_Star();
                            }
                            else if (pb.Name.Contains("Helmet"))
                            {
                                tankShield.PowerUp_Helmet();
                            }
                            else if (pb.Name.Contains("Tank"))
                            {
                                lifeUp.PowerUp_Tank();
                            }
                            soundBoard.PowerUp();
                            score.Score += 500;
                            _form.Score_label1.Text = score.Score.ToString();
                            _form.PowerUp_Enable = false;
                            _form.PowerUp_Tank_Enable = false;
                            pb.Dispose();
                            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
                            tm.Dispose();
                        }
                    }
                }
            }
        }
        public void ResetBullet(ref bool up, ref bool down, ref bool left, ref bool right, ref bool shooted, System.Windows.Forms.Timer tm, PictureBox pb)
        {
            up = down = left = right = false;
            shooted = false;
            tm.Dispose();
            pb.Dispose();
        }
        public void LoseCheckTimer_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer CheckTimer = (System.Windows.Forms.Timer)sender;
            CheckTimer.Stop();
            CheckTimer.Dispose();
            Score nxtStage = new Score(score, false);
            soundBoard.StartSound();
            nxtStage.Show();
            _form.Close();
        }
        public void WinCheckTimer_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer CheckTimer = (System.Windows.Forms.Timer)sender;
            CheckTimer.Stop();
            CheckTimer.Dispose();

            Stage2 nxtstage = new Stage2(score);
            soundBoard.StartSound();
            nxtstage.Show();
            _form.Close();
        }
    }
}
