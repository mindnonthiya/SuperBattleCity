using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class HQShield_Stage1
    {
        private Stage1 _form;

        public HQShield_Stage1(Stage1 form)
        {
            _form = form;
        }
        public void PowerUp_Shovel()
        {
            foreach (Control c in _form.Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.Name.Contains("Base"))
                    {
                        pb.BackColor = Color.Gainsboro;
                        pb.Visible = true;
                        pb.BackgroundImage = Properties.Resources.Env_Steel_Wall;
                    }
                }
            }
            System.Windows.Forms.Timer Shovel_Timer = new System.Windows.Forms.Timer();
            Shovel_Timer.Interval = 10000;
            Shovel_Timer.Tick += new EventHandler(Shovel_Timer_Tick);
            Shovel_Timer.Start();
        }
        public void Shovel_Timer_Tick(object sender, EventArgs e)
        {
            foreach (Control c in _form.Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.Name.Contains("Base"))
                    {
                        pb.Visible = true;
                        pb.BackColor = Color.OrangeRed;
                        pb.BackgroundImage = Properties.Resources.Env_Brick_Wall;
                    }
                    System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
                    tm.Dispose();
                }
            }
        }
    }
}
