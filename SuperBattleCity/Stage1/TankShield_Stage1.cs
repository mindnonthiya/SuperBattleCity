using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class TankShield_Stage1
    {
        private Stage1 _form;

        public TankShield_Stage1(Stage1 form)
        {
            _form = form;
        }

        public void PowerUp_Helmet()
        {
            _form.PowerUp_Helmet_Enable = true; // Access property of Form1
            System.Windows.Forms.Timer Helmet_Timer = new System.Windows.Forms.Timer();
            Helmet_Timer.Interval = 50;
            Helmet_Timer.Tick += new EventHandler(Helmet_Timer_Tick);
            Helmet_Timer.Start();
        }
        public void Helmet_Timer_Tick(Object sender, EventArgs e)
        {
            _form.PowerUp_Helmet_Timer_Count++;
            if (_form.PowerUp_Helmet_Timer_Count >= 200)
            {
                _form.PowerUp_Helmet_Enable = false;
                _form.PowerUp_Helmet_Timer_Count = 0;
                System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
                tm.Dispose();
            }
            else
            {
                _form.PowerUp_Helmet_Enable = true;
                Image img = null;

                if (_form.Tank_Movement_Boolean)
                {
                    if (_form.Tank_First_Tier)
                    {
                        if (_form.PowerUp_Helmet_Tank_Movement_Boolean)
                        {
                            img = Properties.Resources.Tank_First_Tier_Shield1;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = false;
                        }
                        else
                        {
                            img = Properties.Resources.Tank_First_Tier_Shield2;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = true;
                        }
                    }
                    else if (_form.Tank_Second_Tier)
                    {
                        if (_form.PowerUp_Helmet_Tank_Movement_Boolean)
                        {
                            img = Properties.Resources.Tank_Second_Tier_Shield1;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = false;
                        }
                        else
                        {
                            img = Properties.Resources.Tank_Second_Tier_Shield2;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = true;
                        }
                    }
                    else if (_form.Tank_Third_Tier)
                    {
                        if (_form.PowerUp_Helmet_Tank_Movement_Boolean)
                        {
                            img = Properties.Resources.Tank_Third_Tier_Shield1;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = false;
                        }
                        else
                        {
                            img = Properties.Resources.Tank_Third_Tier_Shield2;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = true;
                        }
                    }
                    else if (_form.Tank_Fourth_Tier)
                    {
                        if (_form.PowerUp_Helmet_Tank_Movement_Boolean)
                        {
                            img = Properties.Resources.Tank_Fourth_Tier_Shield1;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = false;
                        }
                        else
                        {
                            img = Properties.Resources.Tank_Fourth_Tier_Shield2;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = true;
                        }
                    }
                    _form.Tank_Movement_Boolean = false;
                }
                else
                {
                    if (_form.Tank_First_Tier)
                    {
                        if (_form.PowerUp_Helmet_Tank_Movement_Boolean)
                        {
                            img = Properties.Resources.Tank_First_Tier_Shield1;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = false;
                        }
                        else
                        {
                            img = Properties.Resources.Tank_First_Tier_Shield2;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = true;
                        }
                    }
                    else if (_form.Tank_Second_Tier)
                    {
                        if (_form.PowerUp_Helmet_Tank_Movement_Boolean)
                        {
                            img = Properties.Resources.Tank_Second_Tier_Shield1;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = false;
                        }
                        else
                        {
                            img = Properties.Resources.Tank_Second_Tier_Shield2;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = true;
                        }
                    }
                    else if (_form.Tank_Third_Tier)
                    {
                        if (_form.PowerUp_Helmet_Tank_Movement_Boolean)
                        {
                            img = Properties.Resources.Tank_Third_Tier_Shield1;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = false;
                        }
                        else
                        {
                            img = Properties.Resources.Tank_Third_Tier_Shield2;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = true;
                        }
                    }
                    else if (_form.Tank_Fourth_Tier)
                    {
                        if (_form.PowerUp_Helmet_Tank_Movement_Boolean)
                        {
                            img = Properties.Resources.Tank_Fourth_Tier_Shield1;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = false;
                        }
                        else
                        {
                            img = Properties.Resources.Tank_Fourth_Tier_Shield2;
                            _form.PowerUp_Helmet_Tank_Movement_Boolean = true;
                        }
                    }
                    _form.Tank_Movement_Boolean = true;
                }
                if (_form.Tank_Down)
                {
                    img.RotateFlip(RotateFlipType.Rotate180FlipNone);
                }
                if (_form.Tank_Left)
                {
                    img.RotateFlip(RotateFlipType.Rotate270FlipNone);
                }
                if (_form.Tank_Right)
                {
                    img.RotateFlip(RotateFlipType.Rotate90FlipNone);
                }
                _form.Tank_pictureBox1.BackgroundImage = img;
            }
        }
    }
}
