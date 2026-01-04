using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    public class TankLifeUp_Stage3
    {
        private Stage3 _form;

        public TankLifeUp_Stage3(Stage3 form)
        {
            _form = form;
        }
        public void PowerUp_Tank()
        {
            _form.Tank_Lives++;
            _form.Lives_label1.Text = (_form.Tank_Lives - 1).ToString();
        }
    }
}
