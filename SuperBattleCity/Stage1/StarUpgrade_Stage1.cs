using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    public class StarUpgrade_Stage1
    {
        private Stage1 _form;

        public StarUpgrade_Stage1(Stage1 form)
        {
            _form = form;
        }
        public void PowerUp_Star()
        {
            if (_form.Tank_First_Tier)
            {
                _form.Tank_First_Tier = false;
                _form.Tank_Second_Tier = true;
            }
            else if (_form.Tank_Second_Tier)
            {
                _form.Tank_Second_Tier = false;
                _form.Tank_Third_Tier = true;
            }
            else if (_form.Tank_Third_Tier)
            {
                _form.Tank_Third_Tier = false;
                _form.Tank_Fourth_Tier = true;
            }
        }
    }
}
