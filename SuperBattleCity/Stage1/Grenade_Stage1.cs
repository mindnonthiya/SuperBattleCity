using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class Grenade_Stage1
    {
        private Stage1 _form;
        private ScoreData _score;

        public Grenade_Stage1(Stage1 form , ScoreData score)
        {
            _form = form;
            _score = score;
        }
        public void PowerUp_Grenade()
        {
            foreach (Control c in _form.Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.Name.Contains("Gray"))
                    {
                        pb.Dispose();
                    }
                }
            }
            foreach (Control c in _form.Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.Name.Contains("Gray"))
                    {
                        pb.Dispose();
                    }
                }
            }
            foreach (Control c in _form.Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.Name.Contains("Gray"))
                    {
                        pb.Dispose();
                    }
                }
            }
            foreach (Control c in _form.Main_panel1.Controls)
            {
                if (c.GetType() == typeof(PictureBox))
                {
                    PictureBox pb = c as PictureBox;

                    if (pb.Name.Contains("Gray"))
                    {
                        pb.Dispose();
                    }
                }
            }
            _form.Enemy_1_Armor_State = 0;
            _form.Enemy_2_Armor_State = 0;
            _form.Enemy_3_Armor_State = 0;
            _form.Enemy_4_Armor_State = 0;
            _score.Score += (_form.Enemy_Count * 200);
            _form.Enemy_1_Dead = true;
            _form.Enemy_2_Dead = true;
            _form.Enemy_3_Dead = true;
            _form.Enemy_4_Dead = true;
            _form.Enemy_1_Bullet_1_Shooted = false;
            _form.Enemy_2_Bullet_1_Shooted = false;
            _form.Enemy_3_Bullet_1_Shooted = false;
            _form.Enemy_4_Bullet_1_Shooted = false;
            _form.Enemy_1_Bullet_2_Shooted = false;
            _form.Enemy_2_Bullet_2_Shooted = false;
            _form.Enemy_3_Bullet_2_Shooted = false;
            _form.Enemy_4_Bullet_2_Shooted = false;
            _form.Enemy_Count = 0;
            _form.Enemy_Timer_Counter = 0;
        }
    }
}
