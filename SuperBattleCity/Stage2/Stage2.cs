using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public partial class Stage2 : Form
    {
        public bool Tank_Movement_Boolean = true;
        public bool Tank_Up = true;
        public bool Tank_Down = false;
        public bool Tank_Left = false;
        public bool Tank_Right = false;

        public bool Tank_Bullet_1_Up = false;
        public bool Tank_Bullet_1_Down = false;
        public bool Tank_Bullet_1_Left = false;
        public bool Tank_Bullet_1_Right = false;
        public bool Tank_Bullet_1_Shooted = false;

        public bool Tank_Bullet_2_Up = false;
        public bool Tank_Bullet_2_Down = false;
        public bool Tank_Bullet_2_Left = false;
        public bool Tank_Bullet_2_Right = false;
        public bool Tank_Bullet_2_Shooted = false;


        bool Water_Movement_Boolean = true;

        public int shooted_bullet_count = 0;

        public Random rnd = new Random();

        public bool Enemy_1_Movement_Boolean = true;
        public bool Enemy_1_Up = false;
        public bool Enemy_1_Down = true;
        public bool Enemy_1_Left = false;
        public bool Enemy_1_Right = false;
        public bool Enemy_1_Dead = true;

        public bool Enemy_1_Bullet_1_Up = false;
        public bool Enemy_1_Bullet_1_Down = false;
        public bool Enemy_1_Bullet_1_Left = false;
        public bool Enemy_1_Bullet_1_Right = false;
        public bool Enemy_1_Bullet_1_Shooted = false;

        public bool Enemy_1_Bullet_2_Up = false;
        public bool Enemy_1_Bullet_2_Down = false;
        public bool Enemy_1_Bullet_2_Left = false;
        public bool Enemy_1_Bullet_2_Right = false;
        public bool Enemy_1_Bullet_2_Shooted = false;

        public bool Enemy_1_Bullet_3_Up = false;
        public bool Enemy_1_Bullet_3_Down = false;
        public bool Enemy_1_Bullet_3_Left = false;
        public bool Enemy_1_Bullet_3_Right = false;
        public bool Enemy_1_Bullet_3_Shooted = false;

        public int Enemy_1_Armor_State = 0;
        public bool Enemy_1_Armor_Movement = true;

        public int Enemy_1_Choosen_Tank = 0;

        public bool Enemy_2_Movement_Boolean = true;
        public bool Enemy_2_Up = false;
        public bool Enemy_2_Down = true;
        public bool Enemy_2_Left = false;
        public bool Enemy_2_Right = false;
        public bool Enemy_2_Dead = true;

        public bool Enemy_2_Bullet_1_Up = false;
        public bool Enemy_2_Bullet_1_Down = false;
        public bool Enemy_2_Bullet_1_Left = false;
        public bool Enemy_2_Bullet_1_Right = false;
        public bool Enemy_2_Bullet_1_Shooted = false;

        public bool Enemy_2_Bullet_2_Up = false;
        public bool Enemy_2_Bullet_2_Down = false;
        public bool Enemy_2_Bullet_2_Left = false;
        public bool Enemy_2_Bullet_2_Right = false;
        public bool Enemy_2_Bullet_2_Shooted = false;

        public bool Enemy_2_Bullet_3_Up = false;
        public bool Enemy_2_Bullet_3_Down = false;
        public bool Enemy_2_Bullet_3_Left = false;
        public bool Enemy_2_Bullet_3_Right = false;
        public bool Enemy_2_Bullet_3_Shooted = false;

        public int Enemy_2_Armor_State = 0;
        public bool Enemy_2_Armor_Movement = true;

        public int Enemy_2_Choosen_Tank = 0;

        public bool Enemy_3_Movement_Boolean = true;
        public bool Enemy_3_Up = false;
        public bool Enemy_3_Down = true;
        public bool Enemy_3_Left = false;
        public bool Enemy_3_Right = false;
        public bool Enemy_3_Dead = true;

        public bool Enemy_3_Bullet_1_Up = false;
        public bool Enemy_3_Bullet_1_Down = false;
        public bool Enemy_3_Bullet_1_Left = false;
        public bool Enemy_3_Bullet_1_Right = false;
        public bool Enemy_3_Bullet_1_Shooted = false;

        public bool Enemy_3_Bullet_2_Up = false;
        public bool Enemy_3_Bullet_2_Down = false;
        public bool Enemy_3_Bullet_2_Left = false;
        public bool Enemy_3_Bullet_2_Right = false;
        public bool Enemy_3_Bullet_2_Shooted = false;

        public bool Enemy_3_Bullet_3_Up = false;
        public bool Enemy_3_Bullet_3_Down = false;
        public bool Enemy_3_Bullet_3_Left = false;
        public bool Enemy_3_Bullet_3_Right = false;
        public bool Enemy_3_Bullet_3_Shooted = false;

        public int Enemy_3_Armor_State = 0;
        public bool Enemy_3_Armor_Movement = true;

        public int Enemy_3_Choosen_Tank = 0;

        public bool Enemy_4_Movement_Boolean = true;
        public bool Enemy_4_Up = false;
        public bool Enemy_4_Down = true;
        public bool Enemy_4_Left = false;
        public bool Enemy_4_Right = false;
        public bool Enemy_4_Dead = true;

        public bool Enemy_4_Bullet_1_Up = false;
        public bool Enemy_4_Bullet_1_Down = false;
        public bool Enemy_4_Bullet_1_Left = false;
        public bool Enemy_4_Bullet_1_Right = false;
        public bool Enemy_4_Bullet_1_Shooted = false;

        public bool Enemy_4_Bullet_2_Up = false;
        public bool Enemy_4_Bullet_2_Down = false;
        public bool Enemy_4_Bullet_2_Left = false;
        public bool Enemy_4_Bullet_2_Right = false;
        public bool Enemy_4_Bullet_2_Shooted = false;

        public bool Enemy_4_Bullet_3_Up = false;
        public bool Enemy_4_Bullet_3_Down = false;
        public bool Enemy_4_Bullet_3_Left = false;
        public bool Enemy_4_Bullet_3_Right = false;
        public bool Enemy_4_Bullet_3_Shooted = false;

        public int Enemy_4_Armor_State = 0;
        public bool Enemy_4_Armor_Movement = true;

        public int Enemy_4_Choosen_Tank = 0;

        public int Enemy_Timer_Counter = 0;
        public int Enemy_Count = 0;
        public int Enemy_Location_Counter = 0;
        public int Enemy_Counter = 0;

        public Image[] Bonus_BackgroundImage = { Properties.Resources.Battle_City_Powerup_Grenade,Properties.Resources.Battle_City_Powerup_Shovel,
                                          Properties.Resources.Battle_City_Powerup_Timer,Properties.Resources.Battle_City_Powerup_Star,
                                          Properties.Resources.Battle_City_Powerup_Helmet,Properties.Resources.Battle_City_Powerup_Tank};
        public bool PowerUp_Enable = false;
        public bool PowerUp_Tank_Enable = false;
        public bool PowerUp_Timer_Enable = false;
        public bool PowerUp_Helmet_Enable = false;

        public bool Tank_First_Tier = true;
        public bool Tank_Second_Tier = false;
        public bool Tank_Third_Tier = false;
        public bool Tank_Fourth_Tier = false;

        public int PowerUp_Helmet_Timer_Count = 0;
        public bool PowerUp_Helmet_Tank_Movement_Boolean = true;

        public bool Enemy_1_Bonus_Movement = true;
        public bool Enemy_2_Bonus_Movement = true;
        public bool Enemy_3_Bonus_Movement = true;
        public bool Enemy_4_Bonus_Movement = true;

        public int Tank_Lives = 5;
        public int Number_of_Enemy = 15;
        public PictureBox[] Number_of_Enemy_pictureBox = new PictureBox[20];
        public bool Game_Over = false;
        ScoreData _score;
        BattleFiled battleFiled;
        TankShield_Stage2 tankShield;
        StarUpgrade_Stage2 starUpgrade;
        HQShield_Stage2 hQShield;
        TankLifeUp_Stage2 lifeUp;
        Freeze_Stage2 freeze;
        Grenade_Stage2 grenade;
        PlayerTank_Stage2 playerTank;
        EnemyTank_Stage2 enemyTank;
        HeadQuarter headQuarter;
        GameController_Stage2 controller;
        TimeEC_Stage2 timeEC;
        public Stage2(ScoreData score)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            _score = score;
            battleFiled = new BattleFiled(Main_panel1, Water_Movement_Boolean);
            tankShield = new TankShield_Stage2(this);
            starUpgrade = new StarUpgrade_Stage2(this);
            hQShield = new HQShield_Stage2(this);
            lifeUp = new TankLifeUp_Stage2(this);
            freeze = new Freeze_Stage2(this);
            grenade = new Grenade_Stage2(this, _score);
            headQuarter = new HeadQuarter(Phoenix_pictureBox1);
            controller = new GameController_Stage2(this, grenade, hQShield, freeze, starUpgrade, lifeUp, tankShield, _score);
            enemyTank = new EnemyTank_Stage2(this, controller, _score);
            timeEC = new TimeEC_Stage2(this, controller, enemyTank, headQuarter);
            playerTank = new PlayerTank_Stage2(this, grenade, timeEC);
            Score_label1.Text = _score.Score.ToString();
            this.KeyPreview = true; // ตั้งค่า KeyPreview ให้เป็น true
            this.KeyDown += new KeyEventHandler(Stage2_KeyDown);

            System.Windows.Forms.Timer Water_Timer = new System.Windows.Forms.Timer();

            Water_Timer.Interval = 500;

            Water_Timer.Tick += new EventHandler(battleFiled.Water_timer_Tick);

            Water_Timer.Start();

            System.Windows.Forms.Timer Enemy_Timer = new System.Windows.Forms.Timer();

            Enemy_Timer.Interval = 1000;

            Enemy_Timer.Tick += new EventHandler(enemyTank.Enemy_timer_Tick);

            Enemy_Timer.Start();

            for (int i = 0; i < Number_of_Enemy; i++)
            {
                Number_of_Enemy_pictureBox[i] = new PictureBox();
                Number_of_Enemy_pictureBox[i].Name = "Number_of_Enemy_picture" + i;
                Number_of_Enemy_pictureBox[i].BackgroundImage = Properties.Resources.Enemy_Counter_;
                Number_of_Enemy_pictureBox[i].BackgroundImageLayout = ImageLayout.Stretch;
                Number_of_Enemy_pictureBox[i].Size = new Size(25, 25);
                if (i % 2 == 0)
                {
                    Number_of_Enemy_pictureBox[i].Location = new Point(24, 25 + (i * 13));
                }
                else
                {
                    Number_of_Enemy_pictureBox[i].Location = new Point(51, 25 + ((i - 1) * 13));
                }

                Score_panel1.Controls.Add(Number_of_Enemy_pictureBox[i]);
            }


        }

        private void Stage2_KeyDown(object sender, KeyEventArgs e)
        {
            if (!Game_Over && (e.KeyCode == Keys.W || e.KeyCode == Keys.S
               || e.KeyCode == Keys.A || e.KeyCode == Keys.D))
            {
                Image img = null;
                if (!PowerUp_Helmet_Enable)
                {
                    if (Tank_Movement_Boolean)
                    {
                        if (Tank_First_Tier)
                        {
                            img = Properties.Resources.Tank_First_Tier_1;
                        }
                        else if (Tank_Second_Tier)
                        {
                            img = Properties.Resources.Tank_Second_Tier_1;
                        }
                        else if (Tank_Third_Tier)
                        {
                            img = Properties.Resources.Tank_Third_Tier_1;
                        }
                        else if (Tank_Fourth_Tier)
                        {
                            img = Properties.Resources.Tank_Fourth_Tier_1;
                        }
                        Tank_Movement_Boolean = false;
                    }
                    else
                    {
                        if (Tank_First_Tier)
                        {
                            img = Properties.Resources.Tank_First_Tier_2;
                        }
                        else if (Tank_Second_Tier)
                        {
                            img = Properties.Resources.Tank_Second_Tier_2;
                        }
                        else if (Tank_Third_Tier)
                        {
                            img = Properties.Resources.Tank_Third_Tier_2;
                        }
                        else if (Tank_Fourth_Tier)
                        {
                            img = Properties.Resources.Tank_Fourth_Tier_2;
                        }
                        Tank_Movement_Boolean = true;
                    }
                }

                if (e.KeyCode == Keys.W)
                {
                    Debug.WriteLine("Moving Up");
                    Tank_Down = false;
                    Tank_Left = false;
                    Tank_Right = false;
                    Tank_Up = true;

                    if (!Up_Limits(Tank_pictureBox1))
                    {
                        Tank_pictureBox1.Top -= 5;
                    }
                }
                if (e.KeyCode == Keys.S)
                {
                    Debug.WriteLine("Moving Down");
                    Tank_Up = false;
                    Tank_Left = false;
                    Tank_Right = false;
                    Tank_Down = true;

                    if (!PowerUp_Helmet_Enable) { img.RotateFlip(RotateFlipType.Rotate180FlipNone); }
                    if (!Down_Limits(Tank_pictureBox1))
                    {
                        Tank_pictureBox1.Top += 5;
                    }
                }
                if (e.KeyCode == Keys.A)
                {
                    Debug.WriteLine("Moving left");
                    Tank_Up = false;
                    Tank_Down = false;
                    Tank_Right = false;
                    Tank_Left = true;
                    if (!PowerUp_Helmet_Enable) { img.RotateFlip(RotateFlipType.Rotate270FlipNone); }
                    if (!Left_Limits(Tank_pictureBox1))
                    {
                        Tank_pictureBox1.Left -= 5;
                    }
                }
                if (e.KeyCode == Keys.D)
                {
                    Debug.WriteLine("Moving right");
                    Tank_Up = false;
                    Tank_Down = false;
                    Tank_Left = false;
                    Tank_Right = true;
                    if (!PowerUp_Helmet_Enable) { img.RotateFlip(RotateFlipType.Rotate90FlipNone); }

                    if (!Right_Limits(Tank_pictureBox1))
                    {
                        Tank_pictureBox1.Left += 5;
                    }
                }
                if (!PowerUp_Helmet_Enable) { Tank_pictureBox1.BackgroundImage = img; }
            }
            if (e.KeyCode == Keys.Space && !Game_Over)
            {
                if (!Tank_Bullet_1_Shooted)
                {
                    Tank_Bullet_1_Shooted = true;
                    playerTank.Tank_All_Shoots(ref Tank_Bullet_1_Up, ref Tank_Bullet_1_Down, ref Tank_Bullet_1_Left, ref Tank_Bullet_1_Right, "Tank_Bullet_1");
                }
                else if (!Tank_Bullet_2_Shooted && !Tank_First_Tier && !Tank_Second_Tier)
                {
                    Tank_Bullet_2_Shooted = true;
                    playerTank.Tank_All_Shoots(ref Tank_Bullet_2_Up, ref Tank_Bullet_2_Down, ref Tank_Bullet_2_Left, ref Tank_Bullet_2_Right, "Tank_Bullet_2");
                }
            }
        }

        private void Stage2_KeyUp(object sender, KeyEventArgs e)
        {
            bool icy_area = false;

            foreach (Control c in Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.BackColor == Color.Snow && Tank_pictureBox1.Bounds.IntersectsWith(pb.Bounds))
                    {
                        icy_area = true;
                        break;
                    }
                }
            }

            if (icy_area)
            {
                if (Tank_Up && !Up_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Top = Tank_pictureBox1.Top - 5;
                }
                if (Tank_Down && !Down_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Top = Tank_pictureBox1.Top + 5;
                }
                if (Tank_Left && !Left_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Left = Tank_pictureBox1.Left - 5;
                }
                if (Tank_Right && !Right_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Left = Tank_pictureBox1.Left + 5;
                }
                if (Tank_Up && !Up_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Top = Tank_pictureBox1.Top - 5;
                }
                if (Tank_Down && !Down_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Top = Tank_pictureBox1.Top + 5;
                }
                if (Tank_Left && !Left_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Left = Tank_pictureBox1.Left - 5;
                }
                if (Tank_Right && !Right_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Left = Tank_pictureBox1.Left + 5;
                }
            }
        }
        public bool Up_Limits(PictureBox All_Tanks_pictureBox1) //แก้ออกแมพ
        {
            bool Limit = false;

            if (All_Tanks_pictureBox1.Top < 1)
            {
                Limit = true;
            }

            if (!Limit)
            {
                foreach (Control c in Main_panel1.Controls)
                {
                    if (c.GetType() == typeof(PictureBox))
                    {
                        PictureBox pb = c as PictureBox;

                        if (pb.Visible
                            && (pb.BackColor == Color.OrangeRed || pb.BackColor == Color.Gainsboro
                            || pb.BackColor == Color.MediumBlue)
                            && All_Tanks_pictureBox1.Location.X < pb.Location.X + 25 && All_Tanks_pictureBox1.Location.X > pb.Location.X - 50
                            && All_Tanks_pictureBox1.Location.Y == pb.Location.Y + 25)
                        {
                            Limit = true;
                        }
                    }
                }
            }
            return Limit;
        }
        public bool Down_Limits(PictureBox All_Tanks_pictureBox1) //แก้ออกแมพ
        {
            bool Limit = false;

            if (All_Tanks_pictureBox1.Bottom > 624)
            {
                Limit = true;
            }
            if (!Limit)
            {
                foreach (Control c in Main_panel1.Controls)
                {
                    if (c.GetType() == typeof(PictureBox))
                    {
                        PictureBox pb = c as PictureBox;

                        if (pb.Visible && (pb.BackColor == Color.OrangeRed || pb.BackColor == Color.Gainsboro
                            || pb.BackColor == Color.MediumBlue)
                            && All_Tanks_pictureBox1.Location.X < pb.Location.X + 25 && All_Tanks_pictureBox1.Location.X > pb.Location.X - 50
                            && All_Tanks_pictureBox1.Location.Y == pb.Location.Y - 50)
                        {
                            Limit = true;
                        }
                    }
                }
            }

            return Limit;
        }
        public bool Left_Limits(PictureBox All_Tanks_pictureBox1) //แก้ออกแมพ
        {
            bool Limit = false;

            if (All_Tanks_pictureBox1.Left < 1)
            {
                Limit = true;
            }

            if (!Limit)
            {
                foreach (Control c in Main_panel1.Controls)
                {
                    if (c.GetType() == typeof(PictureBox))
                    {
                        PictureBox pb = c as PictureBox;

                        if (pb.Visible && (pb.BackColor == Color.OrangeRed || pb.BackColor == Color.Gainsboro
                            || pb.BackColor == Color.MediumBlue)
                            && All_Tanks_pictureBox1.Location.Y < pb.Location.Y + 25 && All_Tanks_pictureBox1.Location.Y > pb.Location.Y - 50
                            && All_Tanks_pictureBox1.Location.X == pb.Location.X + 25)
                        {
                            Limit = true;
                        }
                    }
                }
            }

            return Limit;
        }
        public bool Right_Limits(PictureBox All_Tanks_pictureBox1) //แก้ออกแมพ
        {
            bool Limit = false;

            if (All_Tanks_pictureBox1.Right >= 624)
            {
                Limit = true;
            }

            if (!Limit)
            {
                foreach (Control c in Main_panel1.Controls)
                {
                    if (c is PictureBox pb && pb.Visible &&
                (pb.BackColor == Color.OrangeRed || pb.BackColor == Color.Gainsboro || pb.BackColor == Color.MediumBlue))
                    {
                        // Check for collision
                        if (All_Tanks_pictureBox1.Bottom > pb.Top &&
                            All_Tanks_pictureBox1.Top < pb.Bottom &&
                            All_Tanks_pictureBox1.Right >= pb.Left &&
                            All_Tanks_pictureBox1.Left < pb.Right)
                        {
                            Limit = true;
                        }
                    }
                }
            }

            return Limit;
        }

        private void Stage2_Load(object sender, EventArgs e)
        {

        }

        private void Main_panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
