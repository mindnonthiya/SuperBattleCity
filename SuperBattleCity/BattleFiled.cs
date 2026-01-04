using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class BattleFiled
    {
        private Panel main;
        bool watermove;
        public BattleFiled(Panel panel, bool initialWaterMovement)
        {
            main = panel;
            watermove = initialWaterMovement;
        }
        public void Water_timer_Tick(object sender, EventArgs e)
        {
            foreach (Control c in main.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.BackColor == Color.MediumBlue)
                    {
                        if (watermove)
                        {
                            pb.BackgroundImage = Properties.Resources.Env_Water2;
                        }
                        else
                        {
                            pb.BackgroundImage = Properties.Resources.Env_Water1;
                        }
                    }
                }
            }

            if (watermove)
            {
                watermove = false;
            }
            else
            {
                watermove = true;
            }


        }
    }
}
