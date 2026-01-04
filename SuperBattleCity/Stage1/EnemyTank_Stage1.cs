using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
namespace SuperBattleCity
{
    public class EnemyTank_Stage1
    {
        private Stage1 _form;
        GameController_Stage1 controller;
        ScoreData score;
        private SoundBoard soundBoard;

        public EnemyTank_Stage1(Stage1 form, GameController_Stage1 gameController, ScoreData _score)
        {
            soundBoard = new SoundBoard();
            _form = form;
            controller = gameController;
            score = _score;
        }
        public void Enemy_timer_Tick(object sender, EventArgs e)
        {
            if (!_form.PowerUp_Timer_Enable && !_form.Game_Over)
            {
                _form.Enemy_Timer_Counter++;

                if (_form.Enemy_Timer_Counter == 4 && _form.Enemy_Count < 4 && _form.Number_of_Enemy != 0)
                {
                    _form.Number_of_Enemy--;
                    _form.Number_of_Enemy_pictureBox[_form.Number_of_Enemy].Visible = false;
                    _form.Enemy_Timer_Counter = 0;
                    _form.Enemy_Count++;
                    _form.Enemy_Counter++;
                    int Bonus_Posibility = _form.rnd.Next(0, 100);

                    PictureBox Enemy_pictureBox = new PictureBox();

                    System.Windows.Forms.Timer Enemy_Movement_Timer = new System.Windows.Forms.Timer();

                    Enemy_pictureBox.Name = "";

                    if (Bonus_Posibility < 75 && !_form.PowerUp_Enable && !_form.PowerUp_Tank_Enable)
                    {
                        Enemy_pictureBox.Name = "Bonus_";
                        _form.PowerUp_Enable = true;
                        _form.PowerUp_Tank_Enable = true;
                    }
                    if (_form.Enemy_1_Dead)
                    {
                        _form.Enemy_1_Dead = false;
                        _form.Enemy_1_Choosen_Tank = _form.rnd.Next(0, 1);

                        Enemy_pictureBox.BackColor = Color.Gray;
                        Enemy_pictureBox.Name += "Gray_Enemy_pictureBox" + _form.Enemy_Counter;

                        Enemy_Movement_Timer.Tick += new EventHandler(Gray_Enemy_Movement_Timer_Tick);
                    }

                    else
                    {
                        if (_form.Enemy_2_Dead)
                        {
                            _form.Enemy_2_Dead = false;
                            _form.Enemy_2_Choosen_Tank = _form.rnd.Next(0, 1);

                            Enemy_pictureBox.BackColor = Color.LightGray;
                            Enemy_pictureBox.Name += "LightGray_Enemy_pictureBox" + _form.Enemy_Counter;
                            Enemy_Movement_Timer.Tick += new EventHandler(LightGray_Enemy_Movement_Timer_Tick);
                        }
                        else
                        {
                            if (_form.Enemy_3_Dead)
                            {
                                _form.Enemy_3_Dead = false;
                                _form.Enemy_3_Choosen_Tank = _form.rnd.Next(0, 1);

                                Enemy_pictureBox.BackColor = Color.DarkGray;
                                Enemy_pictureBox.Name += "DarkGray_Enemy_pictureBox" + _form.Enemy_Counter;

                                Enemy_Movement_Timer.Tick += new EventHandler(DarkGray_Enemy_Movement_Timer_Tick);
                            }
                            else
                            {

                                _form.Enemy_4_Dead = false;
                                _form.Enemy_4_Choosen_Tank = _form.rnd.Next(0, 1);

                                Enemy_pictureBox.BackColor = Color.DimGray;
                                Enemy_pictureBox.Name += "DimGray_Enemy_pictureBox" + _form.Enemy_Counter;
                                Enemy_Movement_Timer.Tick += new EventHandler(DimGray_Enemy_Movement_Timer_Tick);


                            }

                        }
                    }
                    Enemy_pictureBox.BackgroundImageLayout = ImageLayout.Stretch;

                    if (_form.Enemy_Location_Counter == 0)
                    {
                        Enemy_pictureBox.Location = new Point(0, 0);
                        _form.Enemy_Location_Counter++;
                    }
                    else if (_form.Enemy_Location_Counter == 1)
                    {
                        Enemy_pictureBox.Location = new Point(300, 0);
                        _form.Enemy_Location_Counter++;
                    }
                    else if (_form.Enemy_Location_Counter == 2)
                    {
                        Enemy_pictureBox.Location = new Point(500, 0);
                        _form.Enemy_Location_Counter = 0;
                    }

                    Enemy_pictureBox.Size = new Size(50, 50);
                    Enemy_pictureBox.BackgroundImageLayout = ImageLayout.Stretch;
                    Enemy_Movement_Timer.Interval = 100;
                    Enemy_Movement_Timer.Start();
                    _form.Main_panel1.Controls.Add(Enemy_pictureBox);
                }
                else
                {
                    if (_form.Enemy_Timer_Counter == 4 && _form.Enemy_Count == 0 && _form.Number_of_Enemy == 0)
                    {
                        //win
                        soundBoard.Win();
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

                        System.Windows.Forms.Timer CheckTimer = new System.Windows.Forms.Timer();
                        CheckTimer.Interval = 2000; // 2 seconds
                        CheckTimer.Tick += controller.WinCheckTimer_Tick; // Assign the method as the event handler
                        CheckTimer.Start();

                    }
                }

            }

        }
 
        public void Gray_Enemy_Movement_Timer_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Movement_Timer_Tick_Event(_form.Enemy_1_Dead, Color.Gray, ref _form.Enemy_1_Up,
                                                      ref _form.Enemy_1_Down, ref _form.Enemy_1_Left, ref _form.Enemy_1_Right,
                                                      ref _form.Enemy_1_Movement_Boolean, _form.Enemy_1_Choosen_Tank, ref _form.Enemy_1_Bonus_Movement,
                                                       _form.Enemy_1_Armor_State, ref _form.Enemy_1_Armor_Movement, ref _form.Enemy_1_Bullet_1_Shooted,
                                                      ref _form.Enemy_1_Bullet_2_Shooted, ref _form.Enemy_1_Bullet_3_Shooted, tm,
                                                      ref _form.Enemy_1_Bullet_1_Up, ref _form.Enemy_1_Bullet_1_Down, ref _form.Enemy_1_Bullet_1_Left,
                                                      ref _form.Enemy_1_Bullet_1_Right, "Enemy_1_Bullet_1",
                                                      ref _form.Enemy_1_Bullet_2_Up, ref _form.Enemy_1_Bullet_2_Down, ref _form.Enemy_1_Bullet_2_Left,
                                                      ref _form.Enemy_1_Bullet_2_Right, "Enemy_1_Bullet_2",
                                                      ref _form.Enemy_1_Bullet_3_Up, ref _form.Enemy_1_Bullet_3_Down, ref _form.Enemy_1_Bullet_3_Left,
                                                      ref _form.Enemy_1_Bullet_3_Right, "Enemy_1_Bullet_3");


        }

        public void LightGray_Enemy_Movement_Timer_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Movement_Timer_Tick_Event(_form.Enemy_2_Dead, Color.LightGray, ref _form.Enemy_2_Up,
                                                      ref _form.Enemy_2_Down, ref _form.Enemy_2_Left, ref _form.Enemy_2_Right,
                                                      ref _form.Enemy_2_Movement_Boolean, _form.Enemy_2_Choosen_Tank, ref _form.Enemy_2_Bonus_Movement,
                                                       _form.Enemy_2_Armor_State, ref _form.Enemy_2_Armor_Movement, ref _form.Enemy_2_Bullet_1_Shooted,
                                                      ref _form.Enemy_2_Bullet_2_Shooted, ref _form.Enemy_2_Bullet_3_Shooted, tm,
                                                      ref _form.Enemy_2_Bullet_1_Up, ref _form.Enemy_2_Bullet_1_Down, ref _form.Enemy_2_Bullet_1_Left,
                                                      ref _form.Enemy_2_Bullet_1_Right, "Enemy_2_Bullet_1",
                                                      ref _form.Enemy_2_Bullet_2_Up, ref _form.Enemy_2_Bullet_2_Down, ref _form.Enemy_2_Bullet_2_Left,
                                                      ref _form.Enemy_2_Bullet_2_Right, "Enemy_2_Bullet_2",
                                                      ref _form.Enemy_2_Bullet_3_Up, ref _form.Enemy_2_Bullet_3_Down, ref _form.Enemy_2_Bullet_3_Left,
                                                      ref _form.Enemy_2_Bullet_3_Right, "Enemy_2_Bullet_3");

        }
        public void DarkGray_Enemy_Movement_Timer_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Movement_Timer_Tick_Event(_form.Enemy_3_Dead, Color.DarkGray, ref _form.Enemy_3_Up,
                                                      ref _form.Enemy_3_Down, ref _form.Enemy_3_Left, ref _form.Enemy_3_Right,
                                                      ref _form.Enemy_3_Movement_Boolean, _form.Enemy_3_Choosen_Tank, ref _form.Enemy_3_Bonus_Movement,
                                                       _form.Enemy_3_Armor_State, ref _form.Enemy_3_Armor_Movement, ref _form.Enemy_3_Bullet_1_Shooted,
                                                      ref _form.Enemy_3_Bullet_2_Shooted, ref _form.Enemy_3_Bullet_3_Shooted, tm,
                                                      ref _form.Enemy_3_Bullet_1_Up, ref _form.Enemy_3_Bullet_1_Down, ref _form.Enemy_3_Bullet_1_Left,
                                                      ref _form.Enemy_3_Bullet_1_Right, "Enemy_3_Bullet_1",
                                                      ref _form.Enemy_3_Bullet_2_Up, ref _form.Enemy_3_Bullet_2_Down, ref _form.Enemy_3_Bullet_2_Left,
                                                      ref _form.Enemy_3_Bullet_2_Right, "Enemy_3_Bullet_2",
                                                      ref _form.Enemy_3_Bullet_3_Up, ref _form.Enemy_3_Bullet_3_Down, ref _form.Enemy_3_Bullet_3_Left,
                                                      ref _form.Enemy_3_Bullet_3_Right, "Enemy_3_Bullet_3");
        }
        public void DimGray_Enemy_Movement_Timer_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Movement_Timer_Tick_Event(_form.Enemy_4_Dead, Color.DimGray, ref _form.Enemy_4_Up,
                                                      ref _form.Enemy_4_Down, ref _form.Enemy_4_Left, ref _form.Enemy_4_Right,
                                                      ref _form.Enemy_4_Movement_Boolean, _form.Enemy_4_Choosen_Tank, ref _form.Enemy_4_Bonus_Movement,
                                                       _form.Enemy_4_Armor_State, ref _form.Enemy_4_Armor_Movement, ref _form.Enemy_4_Bullet_1_Shooted,
                                                      ref _form.Enemy_4_Bullet_2_Shooted, ref _form.Enemy_4_Bullet_3_Shooted, tm,
                                                      ref _form.Enemy_4_Bullet_1_Up, ref _form.Enemy_4_Bullet_1_Down, ref _form.Enemy_4_Bullet_1_Left,
                                                      ref _form.Enemy_4_Bullet_1_Right, "Enemy_4_Bullet_1",
                                                      ref _form.Enemy_4_Bullet_2_Up, ref _form.Enemy_4_Bullet_2_Down, ref _form.Enemy_4_Bullet_2_Left,
                                                      ref _form.Enemy_4_Bullet_2_Right, "Enemy_4_Bullet_2",
                                                      ref _form.Enemy_4_Bullet_3_Up, ref _form.Enemy_4_Bullet_3_Down, ref _form.Enemy_4_Bullet_3_Left,
                                                      ref _form.Enemy_4_Bullet_3_Right, "Enemy_4_Bullet_3");
        }
        public void Enemy_x_Movement_Timer_Tick_Event(bool Enemy_x_Dead, Color xGray, ref bool Enemy_x_Up,
                                                      ref bool Enemy_x_Down, ref bool Enemy_x_Left, ref bool Enemy_x_Right,
                                                      ref bool Enemy_x_Movement_Boolean, int Enemy_x_Choosen_Tank, ref bool Enemy_x_Bonus_Movement,
                                                      int Enemy_x_Armor_State, ref bool Enemy_x_Armor_Movement, ref bool Enemy_x_Bullet_1_Shooted,
                                                      ref bool Enemy_x_Bullet_2_Shooted, ref bool Enemy_x_Bullet_3_Shooted, System.Windows.Forms.Timer tm,
                                                      ref bool Enemy_x_Bullet_1_Up, ref bool Enemy_x_Bullet_1_Down, ref bool Enemy_x_Bullet_1_Left,
                                                      ref bool Enemy_x_Bullet_1_Right, string Enemy_x_Bullet_1_String,
                                                      ref bool Enemy_x_Bullet_2_Up, ref bool Enemy_x_Bullet_2_Down, ref bool Enemy_x_Bullet_2_Left,
                                                      ref bool Enemy_x_Bullet_2_Right, string Enemy_x_Bullet_2_String,
                                                      ref bool Enemy_x_Bullet_3_Up, ref bool Enemy_x_Bullet_3_Down, ref bool Enemy_x_Bullet_3_Left,
                                                      ref bool Enemy_x_Bullet_3_Right, string Enemy_x_Bullet_3_String)
        {
            if (!_form.PowerUp_Timer_Enable)
            {
                if (!Enemy_x_Dead)
                {
                    foreach (Control c in _form.Main_panel1.Controls)
                    {
                        if (c.GetType() == typeof(PictureBox))
                        {
                            PictureBox pb = c as PictureBox;

                            if (pb.BackColor == xGray)
                            {
                                int Enemy_x_Timer_Movement = _form.rnd.Next(0, 4);
                                int Enemy_x_Timer_Shoot_1 = _form.rnd.Next(0, 10);


                                if (pb.Location.X % 25 == 0 && pb.Location.Y % 25 == 0)
                                {
                                    Enemy_x_Up = false;
                                    Enemy_x_Down = false;
                                    Enemy_x_Left = false;
                                    Enemy_x_Right = false;

                                    if (Enemy_x_Timer_Movement == 0)
                                    {
                                        Enemy_x_Up = true;
                                    }
                                    else if (Enemy_x_Timer_Movement == 1)
                                    {
                                        Enemy_x_Down = true;
                                    }
                                    else if (Enemy_x_Timer_Movement == 2)
                                    {
                                        Enemy_x_Left = true;
                                    }
                                    else if (Enemy_x_Timer_Movement == 3)
                                    {
                                        Enemy_x_Right = true;
                                    }
                                }

                                Image img = null;

                                if (Enemy_x_Movement_Boolean)
                                {
                                    if (Enemy_x_Choosen_Tank == 0)
                                    {
                                        img = Properties.Resources.Enemy_Basic_Tank_1;
                                        if (pb.Name.Contains("Bonus_"))
                                        {
                                            if (Enemy_x_Bonus_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Basic_Tank_Bonus_1;
                                                Enemy_x_Bonus_Movement = false;
                                            }
                                            else
                                            {
                                                Enemy_x_Bonus_Movement = true;
                                            }
                                        }
                                    }
                                    else if (Enemy_x_Choosen_Tank == 1)
                                    {
                                        img = Properties.Resources.Enemy_Fast_Tank_1;
                                        if (pb.Name.Contains("Bonus_"))
                                        {
                                            if (Enemy_x_Bonus_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Fast_Tank_Bonus_1;
                                                Enemy_x_Bonus_Movement = false;
                                            }
                                            else
                                            {
                                                Enemy_x_Bonus_Movement = true;
                                            }
                                        }
                                    }
                                    if (Enemy_x_Choosen_Tank == 2)
                                    {
                                        img = Properties.Resources.Enemy_Power_Tank_1;
                                        if (pb.Name.Contains("Bonus_"))
                                        {
                                            if (Enemy_x_Bonus_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Power_Tank_Bonus_1;
                                                Enemy_x_Bonus_Movement = false;
                                            }
                                            else
                                            {
                                                Enemy_x_Bonus_Movement = true;
                                            }
                                        }
                                    }
                                    if (Enemy_x_Choosen_Tank == 3)
                                    {
                                        if (Enemy_x_Armor_State == 0)
                                        {
                                            if (Enemy_x_Armor_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Green_1;
                                                if (pb.Name.Contains("Bonus_"))
                                                {
                                                    img = Properties.Resources.Enemy_Armor_Tank_Bonus_1;
                                                }
                                                Enemy_x_Armor_Movement = false;
                                            }
                                            else
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Gray_2;
                                                Enemy_x_Armor_Movement = true;
                                            }
                                        }
                                        else if (Enemy_x_Armor_State == 1)
                                        {
                                            if (Enemy_x_Armor_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Yellow_1;
                                                Enemy_x_Armor_Movement = false;
                                            }
                                            else
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Gray_2;
                                                Enemy_x_Armor_Movement = true;
                                            }
                                        }
                                        else if (Enemy_x_Armor_State == 2)
                                        {
                                            if (Enemy_x_Armor_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Yellow_1;
                                                Enemy_x_Armor_Movement = false;
                                            }
                                            else
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Green_2;
                                                Enemy_x_Armor_Movement = true;
                                            }
                                        }
                                        else if (Enemy_x_Armor_State == 3)
                                        {
                                            img = Properties.Resources.Enemy_Armor_Tank_Gray_1;
                                        }

                                    }
                                    Enemy_x_Movement_Boolean = false;
                                }
                                else
                                {
                                    if (Enemy_x_Choosen_Tank == 0)
                                    {
                                        img = Properties.Resources.Enemy_Basic_Tank_2;
                                        if (pb.Name.Contains("Bonus_"))
                                        {
                                            if (Enemy_x_Bonus_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Basic_Tank_Bonus_2;
                                                Enemy_x_Bonus_Movement = false;
                                            }
                                            else
                                            {
                                                Enemy_x_Bonus_Movement = true;
                                            }
                                        }
                                    }
                                    else if (Enemy_x_Choosen_Tank == 1)
                                    {
                                        img = Properties.Resources.Enemy_Fast_Tank_2;
                                        if (pb.Name.Contains("Bonus_"))
                                        {
                                            if (Enemy_x_Bonus_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Fast_Tank_Bonus_2;
                                                Enemy_x_Bonus_Movement = false;
                                            }
                                            else
                                            {
                                                Enemy_x_Bonus_Movement = true;
                                            }
                                        }
                                    }
                                    if (Enemy_x_Choosen_Tank == 2)
                                    {
                                        img = Properties.Resources.Enemy_Power_Tank_2;
                                        if (pb.Name.Contains("Bonus_"))
                                        {
                                            if (Enemy_x_Bonus_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Power_Tank_Bonus_2;
                                                Enemy_x_Bonus_Movement = false;
                                            }
                                            else
                                            {
                                                Enemy_x_Bonus_Movement = true;
                                            }
                                        }
                                    }
                                    if (Enemy_x_Choosen_Tank == 3)
                                    {
                                        if (Enemy_x_Armor_State == 0)
                                        {
                                            if (Enemy_x_Armor_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Green_2;
                                                if (pb.Name.Contains("Bonus_"))
                                                {
                                                    img = Properties.Resources.Enemy_Armor_Tank_Bonus_2;
                                                }
                                                Enemy_x_Armor_Movement = false;
                                            }
                                            else
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Gray_1;
                                                Enemy_x_Armor_Movement = true;
                                            }
                                        }
                                        else if (Enemy_x_Armor_State == 1)
                                        {
                                            if (Enemy_x_Armor_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Yellow_2;
                                                Enemy_x_Armor_Movement = false;
                                            }
                                            else
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Gray_1;
                                                Enemy_x_Armor_Movement = true;
                                            }
                                        }
                                        else if (Enemy_x_Armor_State == 2)
                                        {
                                            if (Enemy_x_Armor_Movement)
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Yellow_2;
                                                Enemy_x_Armor_Movement = false;
                                            }
                                            else
                                            {
                                                img = Properties.Resources.Enemy_Armor_Tank_Green_1;
                                                Enemy_x_Armor_Movement = true;
                                            }
                                        }
                                        else if (Enemy_x_Armor_State == 3)
                                        {
                                            img = Properties.Resources.Enemy_Armor_Tank_Gray_2;
                                        }

                                    }
                                    Enemy_x_Movement_Boolean = true;
                                }

                                if (Enemy_x_Up)
                                {
                                    if (!_form.Up_Limits(pb))
                                    {
                                        pb.Top = pb.Top - 5;
                                    }
                                    if (Enemy_x_Choosen_Tank == 1 || Enemy_x_Choosen_Tank == 2 || Enemy_x_Choosen_Tank == 3)
                                    {
                                        if (!_form.Up_Limits(pb))
                                        {
                                            pb.Top = pb.Top - 5;
                                        }
                                        if (Enemy_x_Choosen_Tank == 1)
                                        {
                                            if (!_form.Up_Limits(pb))
                                            {
                                                pb.Top = pb.Top - 5;
                                            }
                                        }
                                    }
                                }

                                if (Enemy_x_Down)
                                {
                                    img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                                    if (!_form.Down_Limits(pb))
                                    {
                                        pb.Top = pb.Top + 5;
                                    }
                                    if (Enemy_x_Choosen_Tank == 1 || Enemy_x_Choosen_Tank == 2 || Enemy_x_Choosen_Tank == 3)
                                    {
                                        if (!_form.Down_Limits(pb))
                                        {
                                            pb.Top = pb.Top + 5;
                                        }
                                        if (Enemy_x_Choosen_Tank == 1)
                                        {
                                            if (!_form.Down_Limits(pb))
                                            {
                                                pb.Top = pb.Top + 5;
                                            }
                                        }
                                    }
                                }

                                if (Enemy_x_Left)
                                {
                                    img.RotateFlip(RotateFlipType.Rotate270FlipNone);
                                    if (!_form.Left_Limits(pb))
                                    {
                                        pb.Left = pb.Left - 5;
                                    }
                                    if (Enemy_x_Choosen_Tank == 1 || Enemy_x_Choosen_Tank == 2 || Enemy_x_Choosen_Tank == 3)
                                    {
                                        if (!_form.Left_Limits(pb))
                                        {
                                            pb.Left = pb.Left - 5;
                                        }
                                        if (Enemy_x_Choosen_Tank == 1)
                                        {
                                            if (!_form.Left_Limits(pb))
                                            {
                                                pb.Left = pb.Left - 5;
                                            }
                                        }
                                    }
                                }
                                if (Enemy_x_Right)
                                {
                                    img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                                    if (!_form.Right_Limits(pb))
                                    {
                                        pb.Left = pb.Left + 5;
                                    }
                                    if (Enemy_x_Choosen_Tank == 1 || Enemy_x_Choosen_Tank == 2 || Enemy_x_Choosen_Tank == 3)
                                    {
                                        if (!_form.Right_Limits(pb))
                                        {
                                            pb.Left = pb.Left + 5;
                                        }
                                        if (Enemy_x_Choosen_Tank == 1)
                                        {
                                            if (!_form.Right_Limits(pb))
                                            {
                                                pb.Left = pb.Left + 5;
                                            }
                                        }
                                    }
                                }
                                pb.BackgroundImage = img;

                                if ((Enemy_x_Choosen_Tank == 0 || Enemy_x_Choosen_Tank == 1 ||
                                     Enemy_x_Choosen_Tank == 2 || Enemy_x_Choosen_Tank == 3) &&
                                    !Enemy_x_Bullet_1_Shooted && Enemy_x_Timer_Shoot_1 == 9)
                                {
                                    Enemy_x_Bullet_1_Shooted = true;
                                    Enemy_x_All_Shoots(ref Enemy_x_Bullet_1_Up, ref Enemy_x_Bullet_1_Down,
                                                       ref Enemy_x_Bullet_1_Left, ref Enemy_x_Bullet_1_Right,
                                                       Enemy_x_Bullet_1_String, pb, Enemy_x_Up, Enemy_x_Down, Enemy_x_Left,
                                                       Enemy_x_Right, Enemy_x_Choosen_Tank);
                                }
                                else if ((Enemy_x_Choosen_Tank == 1 ||
                                     Enemy_x_Choosen_Tank == 2 || Enemy_x_Choosen_Tank == 3) &&
                                    !Enemy_x_Bullet_2_Shooted && Enemy_x_Timer_Shoot_1 == 9)
                                {
                                    Enemy_x_Bullet_2_Shooted = true;
                                    Enemy_x_All_Shoots(ref Enemy_x_Bullet_2_Up, ref Enemy_x_Bullet_2_Down,
                                                       ref Enemy_x_Bullet_2_Left, ref Enemy_x_Bullet_2_Right,
                                                       Enemy_x_Bullet_2_String, pb, Enemy_x_Up, Enemy_x_Down, Enemy_x_Left,
                                                       Enemy_x_Right, Enemy_x_Choosen_Tank);
                                }
                                else if ((Enemy_x_Choosen_Tank == 2) &&
                                    !Enemy_x_Bullet_3_Shooted && Enemy_x_Timer_Shoot_1 == 9)
                                {
                                    Enemy_x_Bullet_3_Shooted = true;
                                    Enemy_x_All_Shoots(ref Enemy_x_Bullet_3_Up, ref Enemy_x_Bullet_3_Down,
                                                       ref Enemy_x_Bullet_3_Left, ref Enemy_x_Bullet_3_Right,
                                                       Enemy_x_Bullet_3_String, pb, Enemy_x_Up, Enemy_x_Down, Enemy_x_Left,
                                                       Enemy_x_Right, Enemy_x_Choosen_Tank);
                                }
                            }
                        }
                    }
                }
                else
                {
                    tm.Dispose();
                }

            }

        }
        public void Tank_Bullet_x_4_All_Enemies(int Enemy_x_Choosen_Tank, ref int Enemy_x_Armor_State, PictureBox pb2,
                                                  ref bool Enemy_x_Dead, ref bool Enemy_x_Bullet_1_Shooted,
                                                   ref bool Enemy_x_Bullet_2_Shooted)
        {
            if (score == null)
            {
                score = new ScoreData();
            }
            if (Enemy_x_Choosen_Tank != 3|| !_form.Tank_First_Tier  || (Enemy_x_Choosen_Tank == 3 && Enemy_x_Armor_State == 3))
            {
                    if (pb2.Name.Contains("Bonus_"))
                      {
                         soundBoard.EnemyDieBonus();
                      }
                      else
                      {
                         soundBoard.EnemyDie();
                     }
                    Enemy_x_Armor_State = 0;
                    pb2.Dispose();
                    Enemy_x_Dead = true;
                    Enemy_x_Bullet_1_Shooted = false;
                    Enemy_x_Bullet_2_Shooted = false;
                    _form.Enemy_Count--;
                    _form.Enemy_Timer_Counter = 0;
                    if (Enemy_x_Choosen_Tank == 0)
                    {
                        score.Score += 100;
                    }
                    if (Enemy_x_Choosen_Tank == 1)
                    {
                        score.Score += 200;
                    }
                    if (Enemy_x_Choosen_Tank == 2)
                    {
                        score.Score += 300;
                    }
                    if (Enemy_x_Choosen_Tank == 4)
                    {
                        score.Score += 400;
                    }
                    if (Enemy_x_Choosen_Tank == 3)
                    {
                     score.Score += 400;
                    }
                _form.Score_label1.Text = score.Score.ToString();

            }
            else
            {
                Enemy_x_Armor_State++;
            }
        }
        public void Enemy_x_All_Shoots(ref bool Enemy_x_Bullet_x_Up, ref bool Enemy_x_Bullet_x_Down,
                                       ref bool Enemy_x_Bullet_x_Left, ref bool Enemy_x_Bullet_x_Right,
                                       string Enemy_x_Bullet_X, PictureBox Enemy_x_pictureBox1, bool Enemy_x_Up,
                                       bool Enemy_x_Down, bool Enemy_x_Left, bool Enemy_x_Right, int Enemy_x_Choosen_Tank)
        {
            PictureBox Bullet_pictureBox = new PictureBox();

            Image img = Properties.Resources.Bullet;

            Enemy_x_Bullet_x_Up = false;
            Enemy_x_Bullet_x_Down = false;
            Enemy_x_Bullet_x_Left = false;
            Enemy_x_Bullet_x_Right = false;

            if (Enemy_x_Up)
            {
                Bullet_pictureBox.Size = new Size(6, 10);
                Bullet_pictureBox.Location = new Point(Enemy_x_pictureBox1.Left + 22, Enemy_x_pictureBox1.Top - 8);
                Enemy_x_Bullet_x_Up = true;
            }
            else if (Enemy_x_Down)
            {
                Bullet_pictureBox.Size = new Size(6, 10);
                Bullet_pictureBox.Location = new Point(Enemy_x_pictureBox1.Left + 22, Enemy_x_pictureBox1.Top + 50);
                img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                Enemy_x_Bullet_x_Down = true;
            }
            else if (Enemy_x_Left)
            {
                Bullet_pictureBox.Size = new Size(10, 6);
                Bullet_pictureBox.Location = new Point(Enemy_x_pictureBox1.Left - 8, Enemy_x_pictureBox1.Top + 22);
                img.RotateFlip(RotateFlipType.Rotate270FlipNone);
                Enemy_x_Bullet_x_Left = true;
            }
            else if (Enemy_x_Right)
            {
                Bullet_pictureBox.Size = new Size(10, 6);
                Bullet_pictureBox.Location = new Point(Enemy_x_pictureBox1.Left + 50, Enemy_x_pictureBox1.Top + 22);
                img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                Enemy_x_Bullet_x_Right = true;
            }

            Bullet_pictureBox.BackgroundImage = img;

            Bullet_pictureBox.BackgroundImageLayout = ImageLayout.Stretch;

            Bullet_pictureBox.Name = Enemy_x_Bullet_X + "_pictureBox1";

            if (Enemy_x_Bullet_X == "Enemy_1_Bullet_1")
            {
                Bullet_pictureBox.BackColor = Color.IndianRed;
            }
            else if (Enemy_x_Bullet_X == "Enemy_1_Bullet_2")
            {
                Bullet_pictureBox.BackColor = Color.Red;
            }
            else if (Enemy_x_Bullet_X == "Enemy_1_Bullet_3")
            {
                Bullet_pictureBox.BackColor = Color.DarkRed;
            }
            else if (Enemy_x_Bullet_X == "Enemy_2_Bullet_1")
            {
                Bullet_pictureBox.BackColor = Color.LightGreen;
            }
            else if (Enemy_x_Bullet_X == "Enemy_2_Bullet_2")
            {
                Bullet_pictureBox.BackColor = Color.Green;
            }
            else if (Enemy_x_Bullet_X == "Enemy_2_Bullet_3")
            {
                Bullet_pictureBox.BackColor = Color.DarkGreen;
            }
            else if (Enemy_x_Bullet_X == "Enemy_3_Bullet_1")
            {
                Bullet_pictureBox.BackColor = Color.LightBlue;
            }
            else if (Enemy_x_Bullet_X == "Enemy_3_Bullet_2")
            {
                Bullet_pictureBox.BackColor = Color.Blue;
            }
            else if (Enemy_x_Bullet_X == "Enemy_3_Bullet_3")
            {
                Bullet_pictureBox.BackColor = Color.DarkBlue;
            }
            else if (Enemy_x_Bullet_X == "Enemy_4_Bullet_1")
            {
                Bullet_pictureBox.BackColor = Color.LightYellow;
            }
            else if (Enemy_x_Bullet_X == "Enemy_4_Bullet_2")
            {
                Bullet_pictureBox.BackColor = Color.Yellow;
            }
            else if (Enemy_x_Bullet_X == "Enemy_4_Bullet_3")
            {
                Bullet_pictureBox.BackColor = Color.DarkKhaki;
            }
            _form.Main_panel1.Controls.Add(Bullet_pictureBox);

            Bullet_pictureBox.BringToFront();

            foreach (Control c in _form.Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.BackColor == Color.Lime)
                    {
                        pb.BringToFront();
                    }
                }
            }

            System.Windows.Forms.Timer Enemy_x_Bullet_x_Timer = new System.Windows.Forms.Timer();

            if (Enemy_x_Choosen_Tank == 0)
            {
                Enemy_x_Bullet_x_Timer.Interval = 40;
            }
            else if (Enemy_x_Choosen_Tank == 1 || Enemy_x_Choosen_Tank == 3)
            {
                Enemy_x_Bullet_x_Timer.Interval = 35;
            }
            else if (Enemy_x_Choosen_Tank == 2)
            {
                Enemy_x_Bullet_x_Timer.Interval = 30;
            }


            if (Enemy_x_Bullet_X == "Enemy_1_Bullet_1")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_1_Bullet_1_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_1_Bullet_2")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_1_Bullet_2_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_1_Bullet_3")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_1_Bullet_3_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_2_Bullet_1")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_2_Bullet_1_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_2_Bullet_2")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_2_Bullet_2_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_2_Bullet_3")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_2_Bullet_3_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_3_Bullet_1")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_3_Bullet_1_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_3_Bullet_2")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_3_Bullet_2_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_3_Bullet_3")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_3_Bullet_3_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_4_Bullet_1")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_4_Bullet_1_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_4_Bullet_2")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_4_Bullet_2_timer1_Tick);
            }
            else if (Enemy_x_Bullet_X == "Enemy_4_Bullet_3")
            {
                Enemy_x_Bullet_x_Timer.Tick += new EventHandler(Enemy_4_Bullet_3_timer1_Tick);
            }
            Enemy_x_Bullet_x_Timer.Start();
        }

        public void Enemy_x_Bullet_x_timer1_Tick_Event(ref bool Enemy_x_Bullet_x_Up, ref bool Enemy_x_Bullet_x_Down,
                                                  ref bool Enemy_x_Bullet_x_Left, ref bool Enemy_x_Bullet_x_Right,
                                                  String Enemy_x_Bullet_X, System.Windows.Forms.Timer tm, ref bool Enemy_x_Bullet_x_Shooted)
        {
            {
                foreach (Control c in _form.Main_panel1.Controls)
                {
                    if (c.GetType() == typeof(PictureBox))
                    {
                        PictureBox pb = c as PictureBox;

                        if (pb.Name.Contains(Enemy_x_Bullet_X))
                        {
                            if (Enemy_x_Bullet_x_Up)
                            {
                                pb.Top = pb.Top - 10;
                            }
                            else if (Enemy_x_Bullet_x_Down)
                            {
                                pb.Top = pb.Top + 10;
                            }
                            else if (Enemy_x_Bullet_x_Left)
                            {
                                pb.Left = pb.Left - 10;
                            }
                            else if (Enemy_x_Bullet_x_Right)
                            {
                                pb.Left = pb.Left + 10;
                            }

                            if (pb.Top < 0 || pb.Top > 625 || pb.Left < 0 || pb.Left > 625)
                            {
                                Enemy_x_Bullet_x_Shooted = false;
                                Enemy_x_Bullet_x_Up = false;
                                Enemy_x_Bullet_x_Down = false;
                                Enemy_x_Bullet_x_Left = false;
                                Enemy_x_Bullet_x_Right = false;

                                tm.Dispose();
                                pb.Dispose();
                                


                            }
                            foreach (Control d in _form.Main_panel1.Controls)
                            {
                                if (d.GetType() == typeof(PictureBox))
                                {
                                    PictureBox pb2 = d as PictureBox;

                                    if (pb2.Visible && (pb2.BackColor == Color.OrangeRed || pb2.BackColor == Color.Gainsboro ||
                                        pb2.BackColor == Color.Gold || pb2.BackColor == Color.White) &&
                                        pb.Bounds.IntersectsWith(pb2.Bounds))
                                    {
                                        Enemy_x_Bullet_x_Shooted = false;
                                        Enemy_x_Bullet_x_Up = false;
                                        Enemy_x_Bullet_x_Down = false;
                                        Enemy_x_Bullet_x_Left = false;
                                        Enemy_x_Bullet_x_Right = false;

                                        tm.Dispose();
                                        pb.Dispose();
                                        if (pb2.BackColor == Color.White)
                                        {
                                            _form.Tank_Lives = 0;
                                            controller.Tank_Shooted();
                                            _form.Phoenix_pictureBox1.BackgroundImage = Properties.Resources.Phoenix_Destroyed;
                                        }
                                        if (pb2.BackColor == Color.OrangeRed)
                                        {
                                            pb2.Visible = false;
                                        }
                                        if (pb2.BackColor == Color.Gold && !_form.PowerUp_Helmet_Enable)
                                        {
                                            controller.Tank_Shooted();
                                        }
                                        
                                    }

                                }
                            }
                        }
                    }
                }
            }
        }
        public void Enemy_1_Bullet_1_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_1_Bullet_1_Up, ref _form.Enemy_1_Bullet_1_Down,
                                                  ref _form.Enemy_1_Bullet_1_Left, ref _form.Enemy_1_Bullet_1_Right,
                                                  "Enemy_1_Bullet_1", tm, ref _form.Enemy_1_Bullet_1_Shooted);
        }

        public void Enemy_1_Bullet_2_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_1_Bullet_2_Up, ref _form.Enemy_1_Bullet_2_Down,
                                                  ref _form.Enemy_1_Bullet_2_Left, ref _form.Enemy_1_Bullet_2_Right,
                                                  "Enemy_1_Bullet_2", tm, ref _form.Enemy_1_Bullet_2_Shooted);
        }

        public void Enemy_1_Bullet_3_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_1_Bullet_3_Up, ref _form.Enemy_1_Bullet_3_Down,
                                                  ref _form.Enemy_1_Bullet_3_Left, ref _form.Enemy_1_Bullet_3_Right,
                                                  "Enemy_1_Bullet_3", tm, ref _form.Enemy_1_Bullet_3_Shooted);
        }



        public void Enemy_2_Bullet_1_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_2_Bullet_1_Up, ref _form.Enemy_2_Bullet_1_Down,
                                                  ref _form.Enemy_2_Bullet_1_Left, ref _form.Enemy_2_Bullet_1_Right,
                                                  "Enemy_2_Bullet_1", tm, ref _form.Enemy_2_Bullet_1_Shooted);
        }

        public void Enemy_2_Bullet_2_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_2_Bullet_2_Up, ref _form.Enemy_2_Bullet_2_Down,
                                                  ref _form.Enemy_2_Bullet_2_Left, ref _form.Enemy_2_Bullet_2_Right,
                                                  "Enemy_2_Bullet_2", tm, ref _form.Enemy_2_Bullet_2_Shooted);
        }

        public void Enemy_2_Bullet_3_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_2_Bullet_3_Up, ref _form.Enemy_2_Bullet_3_Down,
                                                  ref _form.Enemy_2_Bullet_3_Left, ref _form.Enemy_2_Bullet_3_Right,
                                                  "Enemy_2_Bullet_3", tm, ref _form.Enemy_2_Bullet_3_Shooted);
        }
        public void Enemy_3_Bullet_1_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_3_Bullet_1_Up, ref _form.Enemy_3_Bullet_1_Down,
                                                  ref _form.Enemy_3_Bullet_1_Left, ref _form.Enemy_3_Bullet_1_Right,
                                                  "Enemy_3_Bullet_1", tm, ref _form.Enemy_3_Bullet_1_Shooted);
        }
        public void Enemy_3_Bullet_2_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_3_Bullet_2_Up, ref _form.Enemy_3_Bullet_2_Down,
                                                  ref _form.Enemy_3_Bullet_2_Left, ref _form.Enemy_3_Bullet_2_Right,
                                                  "Enemy_3_Bullet_2", tm, ref _form.Enemy_3_Bullet_2_Shooted);
        }

        public void Enemy_3_Bullet_3_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_3_Bullet_3_Up, ref _form.Enemy_3_Bullet_3_Down,
                                                  ref _form.Enemy_3_Bullet_3_Left, ref _form.Enemy_3_Bullet_3_Right,
                                                  "Enemy_3_Bullet_3", tm, ref _form.Enemy_3_Bullet_3_Shooted);
        }
        public void Enemy_4_Bullet_1_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_4_Bullet_1_Up, ref _form.Enemy_4_Bullet_1_Down,
                                                  ref _form.Enemy_4_Bullet_1_Left, ref _form.Enemy_4_Bullet_1_Right,
                                                  "Enemy_4_Bullet_1", tm, ref _form.Enemy_4_Bullet_1_Shooted);
        }


        public void Enemy_4_Bullet_2_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_4_Bullet_2_Up, ref _form.Enemy_4_Bullet_2_Down,
                                                  ref _form.Enemy_4_Bullet_2_Left, ref _form.Enemy_4_Bullet_2_Right,
                                                  "Enemy_4_Bullet_2", tm, ref _form.Enemy_4_Bullet_2_Shooted);
        }

        public void Enemy_4_Bullet_3_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            Enemy_x_Bullet_x_timer1_Tick_Event(ref _form.Enemy_4_Bullet_3_Up, ref _form.Enemy_4_Bullet_3_Down,
                                                  ref _form.Enemy_4_Bullet_3_Left, ref _form.Enemy_4_Bullet_3_Right,
                                                  "Enemy_4_Bullet_3", tm, ref _form.Enemy_4_Bullet_3_Shooted);
        }


    }
}
