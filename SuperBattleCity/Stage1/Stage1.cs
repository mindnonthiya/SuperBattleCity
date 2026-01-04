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
    public partial class Stage1 : Form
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
        public int Number_of_Enemy = 10;
        public PictureBox[] Number_of_Enemy_pictureBox = new PictureBox[20];
        public bool Game_Over = false;
        ScoreData Score;
        BattleFiled battleFiled;
        TankShield_Stage1 tankShield;
        StarUpgrade_Stage1 starUpgrade;
        HQShield_Stage1 hQShield;
        TankLifeUp_Stage1 lifeUp;
        Freeze_Stage1 freeze;
        Grenade_Stage1 grenade;
        PlayerTank_Stage1 playerTank;
        EnemyTank_Stage1 enemyTank;
        HeadQuarter headQuarter;
        GameController_Stage1 controller;
        TimeEC_Stage1 timeEC;
        public Stage1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            Score = new ScoreData();
            battleFiled = new BattleFiled(Main_panel1, Water_Movement_Boolean);
            tankShield = new TankShield_Stage1(this);
            starUpgrade = new StarUpgrade_Stage1(this);
            hQShield = new HQShield_Stage1(this);
            lifeUp = new TankLifeUp_Stage1(this);
            freeze = new Freeze_Stage1(this);
            grenade = new Grenade_Stage1(this, Score);
            headQuarter = new HeadQuarter(Phoenix_pictureBox1);
            controller = new GameController_Stage1(this, grenade, hQShield, freeze, starUpgrade, lifeUp, tankShield, Score);
            enemyTank = new EnemyTank_Stage1(this, controller, Score);
            timeEC = new TimeEC_Stage1(this, controller, enemyTank, headQuarter);
            playerTank = new PlayerTank_Stage1(this, grenade, timeEC);
            this.KeyPreview = true; // ตั้งค่า KeyPreview ให้เป็น true
            this.KeyDown += new KeyEventHandler(Stage1_KeyDown);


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

        private void Stage1_KeyDown(object sender, KeyEventArgs e)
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


        private void Stage1_KeyUp(object sender, KeyEventArgs e)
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
                if (e.KeyCode == Keys.W && !Up_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Top -= 5;
                }
                if (e.KeyCode == Keys.S && !Down_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Top += 5;
                }
                if (e.KeyCode == Keys.A && !Left_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Left -= 5;
                }
                if (e.KeyCode == Keys.D && !Right_Limits(Tank_pictureBox1))
                {
                    Tank_pictureBox1.Left += 5;
                }
            }
        }
        public bool Up_Limits(PictureBox tank)
        {
            // ป้องกันไม่ให้ถังเคลื่อนที่ขึ้นนอกขอบแผนที่ (กริดขนาด 25 พิกเซล)
            if (tank.Top <= 0) return true;

            foreach (Control c in Main_panel1.Controls)
            {
                if (c is PictureBox wall && wall.Visible && wall.BackColor == Color.OrangeRed)
                {
                    if (tank.Bounds.IntersectsWith(new Rectangle(wall.Left, wall.Top + 5, wall.Width, wall.Height)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool Down_Limits(PictureBox tank)
        {
            // ป้องกันไม่ให้ถังเคลื่อนที่ลงนอกขอบแผนที่ (625 พิกเซล)
            if (tank.Bottom >= 625) return true;

            foreach (Control c in Main_panel1.Controls)
            {
                if (c is PictureBox wall && wall.Visible && wall.BackColor == Color.OrangeRed)
                {
                    if (tank.Bounds.IntersectsWith(new Rectangle(wall.Left, wall.Top - 5, wall.Width, wall.Height)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool Left_Limits(PictureBox tank)
        {
            // ป้องกันไม่ให้ถังเคลื่อนที่ไปด้านซ้ายนอกขอบแผนที่ (กริดขนาด 25 พิกเซล)
            if (tank.Left <= 0) return true;

            foreach (Control c in Main_panel1.Controls)
            {
                if (c is PictureBox wall && wall.Visible && wall.BackColor == Color.OrangeRed)
                {
                    if (tank.Bounds.IntersectsWith(new Rectangle(wall.Left + 5, wall.Top, wall.Width, wall.Height)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public bool Right_Limits(PictureBox tank)
        {
            // ป้องกันไม่ให้ถังเคลื่อนที่ไปด้านขวานอกขอบแผนที่ (625 พิกเซล)
            if (tank.Right >= 625) return true;

            foreach (Control c in Main_panel1.Controls)
            {
                if (c is PictureBox wall && wall.Visible && wall.BackColor == Color.OrangeRed)
                {
                    if (tank.Bounds.IntersectsWith(new Rectangle(wall.Left - 5, wall.Top, wall.Width, wall.Height)))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private void Stage1_Load(object sender, EventArgs e)
        {

        }

        private void Tank_pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Main_panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Lives_label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox221_Click(object sender, EventArgs e)
        {

        }
        public void DestroyWall(PictureBox wall)
        {
            wall.Visible = false; // ซ่อนกำแพง
            wall.BackColor = Color.Gray; // เปลี่ยนสีเพื่อบอกว่าเป็นกำแพงที่ถูกทำลายแล้ว
        }
    }
}
