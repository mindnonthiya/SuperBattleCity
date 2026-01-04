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
    public class PlayerTank_Stage1
    {
        private Stage1 _form;
        private Grenade_Stage1 _grenade;
        TimeEC_Stage1 _timeEC;
        public PlayerTank_Stage1(Stage1 form, Grenade_Stage1 grenade,  TimeEC_Stage1 time)
        {
            _form = form;
            _grenade = grenade;
            _timeEC = time;
        }

        public void Tank_All_Shoots(ref bool Tank_Bullet_x_Up, ref bool Tank_Bullet_x_Down, ref bool Tank_Bullet_x_Left,
                                   ref bool Tank_Bullet_x_Right, string Tank_Bullet_x)
        {
            PictureBox Bullet_PictureBox = new PictureBox();

            Image img = Properties.Resources.Bullet;
            Tank_Bullet_x_Up = false;
            Tank_Bullet_x_Down = false;
            Tank_Bullet_x_Left = false;
            Tank_Bullet_x_Right = false;
            if (_form.Tank_Up)
            {
                Bullet_PictureBox.Size = new Size(6, 10);
                Bullet_PictureBox.Location = new Point(_form.Tank_pictureBox1.Left + 22, _form.Tank_pictureBox1.Top - 8);
                Tank_Bullet_x_Up = true;
            }
            if (_form.Tank_Down)
            {
                Bullet_PictureBox.Size = new Size(6, 10);
                Bullet_PictureBox.Location = new Point(_form.Tank_pictureBox1.Left + 22, _form.Tank_pictureBox1.Top + 50);
                img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                Tank_Bullet_x_Down = true;
            }
            if (_form.Tank_Left)
            {
                Bullet_PictureBox.Size = new Size(10, 6);
                Bullet_PictureBox.Location = new Point(_form.Tank_pictureBox1.Left - 8, _form.Tank_pictureBox1.Top + 22);
                img.RotateFlip(RotateFlipType.Rotate270FlipNone);
                Tank_Bullet_x_Left = true;
            }
            if (_form.Tank_Right)
            {
                Bullet_PictureBox.Size = new Size(10, 6);
                Bullet_PictureBox.Location = new Point(_form.Tank_pictureBox1.Left + 50, _form.Tank_pictureBox1.Top + 22);
                img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                Tank_Bullet_x_Right = true;
            }


            Bullet_PictureBox.BackgroundImage = img;

            Bullet_PictureBox.BackgroundImageLayout = ImageLayout.Stretch;

            _form.shooted_bullet_count++;

            Bullet_PictureBox.Name = Tank_Bullet_x + _form.shooted_bullet_count + "_pictureBox1";

            if (Tank_Bullet_x == "Tank_Bullet_1")
            {
                Bullet_PictureBox.BackColor = Color.Silver;
            }
            else if (Tank_Bullet_x == "Tank_Bullet_2")
            {
                Bullet_PictureBox.BackColor = Color.Brown;
            }

            _form.Main_panel1.Controls.Add(Bullet_PictureBox);

            Bullet_PictureBox.BringToFront();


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

            System.Windows.Forms.Timer Tank_Bullet_Timer = new System.Windows.Forms.Timer();

            if (_form.Tank_First_Tier)
            {
                Tank_Bullet_Timer.Interval = 40;
            }
            else
            {
                Tank_Bullet_Timer.Interval = 30;
            }
            if (Tank_Bullet_x == "Tank_Bullet_1")
            {
                Tank_Bullet_Timer.Tick += new EventHandler(Tank_Bullet_1_timer1_Tick);
            }
            else if (Tank_Bullet_x == "Tank_Bullet_2")
            {
                Tank_Bullet_Timer.Tick += new EventHandler(Tank_Bullet_2_timer1_Tick);
            }
            Tank_Bullet_Timer.Start();
        }

        public void Tank_Bullet_1_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            _timeEC.Tank_Bullet_x_timer1_Tick_Event(ref _form.Tank_Bullet_1_Up, ref _form.Tank_Bullet_1_Down,
            ref _form.Tank_Bullet_1_Left, ref _form.Tank_Bullet_1_Right,
                                            "Tank_Bullet_1", tm, ref _form.Tank_Bullet_1_Shooted);
        }
        public void Tank_Bullet_2_timer1_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            _timeEC.Tank_Bullet_x_timer1_Tick_Event(ref _form.Tank_Bullet_2_Up, ref _form.Tank_Bullet_2_Down,
            ref _form.Tank_Bullet_2_Left, ref _form.Tank_Bullet_2_Right,
                                            "Tank_Bullet_2", tm, ref _form.Tank_Bullet_2_Shooted);
        }

    }

}
