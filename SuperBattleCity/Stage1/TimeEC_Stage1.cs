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
    public class TimeEC_Stage1
    {
        private Stage1 _form;
        GameController_Stage1 _controller;
        EnemyTank_Stage1 _enemyTank;
        HeadQuarter _headQuarter;
        SoundBoard _soundBoard;


        public TimeEC_Stage1(Stage1 form, GameController_Stage1 gameController, EnemyTank_Stage1 enemyTank, HeadQuarter headQuarter)
        {
            _soundBoard = new SoundBoard();
            _form = form;
            _controller = gameController;
            _enemyTank = enemyTank;
            _headQuarter = headQuarter;
        }

        public void Tank_Bullet_x_timer1_Tick_Event(ref bool Tank_Bullet_x_Up, ref bool Tank_Bullet_x_Down,
                                                    ref bool Tank_Bullet_x_Left, ref bool Tank_Bullet_x_Right,
                                                    string Tank_Bullet_x, System.Windows.Forms.Timer tm, ref bool Tank_Bullet_x_Shooted)
        {

            foreach (Control c in _form.Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.Name.Contains(Tank_Bullet_x))
                    {
                        
                        if (Tank_Bullet_x_Up) { pb.Top -= 10; }
                        if (Tank_Bullet_x_Down) { pb.Top += 10; }
                        if (Tank_Bullet_x_Left) { pb.Left -= 10; }
                        if (Tank_Bullet_x_Right) { pb.Left += 10; }

                        if (pb.Top < 0 || pb.Top > 625 || pb.Left < 0 || pb.Left > 625)
                        {
                            _controller.ResetBullet(ref Tank_Bullet_x_Up, ref Tank_Bullet_x_Down, ref Tank_Bullet_x_Left, ref Tank_Bullet_x_Right, ref Tank_Bullet_x_Shooted, tm, pb);
                            continue;
                        }
                        foreach (Control d in _form.Main_panel1.Controls)
                        {
                            if (d.GetType() == typeof(PictureBox))
                            {
                                PictureBox pb2 = d as PictureBox;

                                if (pb2.Visible && (pb2.BackColor == Color.OrangeRed || pb2.BackColor == Color.Gainsboro
                                    || pb2.BackColor == Color.LightGray || pb2.BackColor == Color.Gray
                                    || pb2.BackColor == Color.DarkGray || pb2.BackColor == Color.DimGray
                                    || pb2.BackColor == Color.IndianRed || pb2.BackColor == Color.Red || pb2.BackColor == Color.DarkRed
                                    || pb2.BackColor == Color.LightGreen || pb2.BackColor == Color.Green || pb2.BackColor == Color.DarkGreen
                                    || pb2.BackColor == Color.LightBlue || pb2.BackColor == Color.Blue || pb2.BackColor == Color.DarkBlue
                                    || pb2.BackColor == Color.LightYellow || pb2.BackColor == Color.Yellow || pb2.BackColor == Color.DarkKhaki
                                    || pb2.BackColor == Color.White)
                                    && pb.Bounds.IntersectsWith(pb2.Bounds))
                                {
                                    _soundBoard.HitSound();                                  
                                    _controller.ResetBullet(ref Tank_Bullet_x_Up, ref Tank_Bullet_x_Down, ref Tank_Bullet_x_Left, ref Tank_Bullet_x_Right, ref Tank_Bullet_x_Shooted, tm, pb);
                                    if (pb2.BackColor == Color.White)
                                    {
                                        _form.Tank_Lives = 0;
                                        _controller.Tank_Shooted();
                                        _headQuarter.LoadBrokenPhoenixImage();
                                    }
                                    if (pb2.BackColor == Color.OrangeRed || (_form.Tank_Fourth_Tier && pb2.BackColor == Color.Gainsboro))//ทำลายกำแพง
                                    {
                                        pb2.Visible = false;
                                    }

                                    if (pb2.BackColor == Color.IndianRed || pb2.BackColor == Color.Red || pb2.BackColor == Color.DarkRed
                                    || pb2.BackColor == Color.LightGreen || pb2.BackColor == Color.Green || pb2.BackColor == Color.DarkGreen
                                    || pb2.BackColor == Color.LightBlue || pb2.BackColor == Color.Blue || pb2.BackColor == Color.DarkBlue
                                    || pb2.BackColor == Color.LightYellow || pb2.BackColor == Color.Yellow || pb2.BackColor == Color.DarkKhaki)
                                    {
                                        pb2.Dispose();

                                        if (pb2.BackColor == Color.IndianRed)
                                        {
                                            _form.Enemy_1_Bullet_1_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.Red)
                                        {
                                            _form.Enemy_1_Bullet_2_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.DarkRed)
                                        {
                                            _form.Enemy_1_Bullet_3_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.LightGreen)
                                        {
                                            _form.Enemy_2_Bullet_1_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.Green)
                                        {
                                            _form.Enemy_2_Bullet_2_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.DarkGreen)
                                        {
                                            _form.Enemy_2_Bullet_3_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.LightBlue)
                                        {
                                            _form.Enemy_3_Bullet_1_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.Blue)
                                        {
                                            _form.Enemy_3_Bullet_2_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.DarkBlue)
                                        {
                                            _form.Enemy_3_Bullet_3_Shooted = false;
                                        }

                                        if (pb2.BackColor == Color.LightYellow)
                                        {
                                            _form.Enemy_4_Bullet_1_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.Yellow)
                                        {
                                            _form.Enemy_4_Bullet_2_Shooted = false;
                                        }
                                        if (pb2.BackColor == Color.DarkKhaki)
                                        {
                                            _form.Enemy_4_Bullet_3_Shooted = false;
                                        }
                                    }
                                    if (pb2.BackColor == Color.LightGray || pb2.BackColor == Color.Gray ||
                                        pb2.BackColor == Color.DarkGray || pb2.BackColor == Color.DimGray)
                                    {
                                        if (pb2.Name.Contains("Bonus_") && _form.PowerUp_Tank_Enable)
                                        {
                                            _form.PowerUp_Tank_Enable = false;
                                            PictureBox PowerUp_pictureBox = new PictureBox();
                                            System.Windows.Forms.Timer PowerUp_Timer = new System.Windows.Forms.Timer();
                                            int PowerUp_Random = _form.rnd.Next(0, 6);
                                            PowerUp_pictureBox.BackColor = Color.Black;
                                            PowerUp_pictureBox.Location = new Point(_form.rnd.Next(0, 601), _form.rnd.Next(0, 601));
                                            PowerUp_pictureBox.BackgroundImage = _form.Bonus_BackgroundImage[PowerUp_Random];
                                            PowerUp_pictureBox.BackgroundImageLayout = ImageLayout.Stretch;
                                            PowerUp_pictureBox.Size = new Size(50, 50);
                                            if (PowerUp_Random == 0)
                                            {
                                                PowerUp_pictureBox.Name = "PowerUp_Grenade_pictuerBox";
                                            }
                                            else if (PowerUp_Random == 1)
                                            {
                                                PowerUp_pictureBox.Name = "PowerUp_Shovel_pictuerBox";
                                            }
                                            else if (PowerUp_Random == 2)
                                            {
                                                PowerUp_pictureBox.Name = "PowerUp_Timer_pictuerBox";
                                            }
                                            else if (PowerUp_Random == 3)
                                            {
                                                PowerUp_pictureBox.Name = "PowerUp_Star_pictuerBox";
                                            }
                                            else if (PowerUp_Random == 4)
                                            {
                                                PowerUp_pictureBox.Name = "PowerUp_Helmet_pictuerBox";
                                            }
                                            else if (PowerUp_Random == 5)
                                            {
                                                PowerUp_pictureBox.Name = "PowerUp_Tank_pictuerBox";
                                            }
                                            _form.Main_panel1.Controls.Add(PowerUp_pictureBox);
                                            PowerUp_pictureBox.BringToFront();
                                            PowerUp_Timer.Interval = 200;
                                            PowerUp_Timer.Tick += new EventHandler(_controller.PowerUp_Timer_Tick);
                                            PowerUp_Timer.Start();
                                        }
                                        if (pb2.BackColor == Color.Gray)
                                        {
                                            _enemyTank.Tank_Bullet_x_4_All_Enemies(_form.Enemy_1_Choosen_Tank, ref _form.Enemy_1_Armor_State, pb2,
                                            ref _form.Enemy_1_Dead, ref _form.Enemy_1_Bullet_1_Shooted,
                                                                           ref _form.Enemy_1_Bullet_2_Shooted);
                                        }
                                        if (pb2.BackColor == Color.LightGray)
                                        {
                                            _enemyTank.Tank_Bullet_x_4_All_Enemies(_form.Enemy_2_Choosen_Tank, ref _form.Enemy_2_Armor_State, pb2,
                                            ref _form.Enemy_2_Dead, ref _form.Enemy_2_Bullet_1_Shooted,
                                                                           ref _form.Enemy_2_Bullet_2_Shooted);
                                        }
                                        if (pb2.BackColor == Color.DarkGray)
                                        {
                                            _enemyTank.Tank_Bullet_x_4_All_Enemies(_form.Enemy_3_Choosen_Tank, ref _form.Enemy_3_Armor_State, pb2,
                                            ref _form.Enemy_3_Dead, ref _form.Enemy_3_Bullet_1_Shooted,
                                                                           ref _form.Enemy_3_Bullet_2_Shooted);
                                        }
                                        if (pb2.BackColor == Color.DimGray)
                                        {
                                            _enemyTank.Tank_Bullet_x_4_All_Enemies(_form.Enemy_4_Choosen_Tank, ref _form.Enemy_4_Armor_State, pb2,
                                            ref _form.Enemy_4_Dead, ref _form.Enemy_4_Bullet_1_Shooted,
                                                                           ref _form.Enemy_4_Bullet_2_Shooted);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

        }
    }
}
