using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class TankLifeUp_Stage1
    {
        private Stage1 _form;

        public TankLifeUp_Stage1(Stage1 form)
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
