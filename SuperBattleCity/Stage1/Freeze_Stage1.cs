using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    public class Freeze_Stage1
    {
        private Stage1 _form;

        public Freeze_Stage1(Stage1 form)
        {
            _form = form;
        }
        public void PowerUp_Timer()
        {
            _form.PowerUp_Timer_Enable = true;
            System.Windows.Forms.Timer Timer_Timer = new System.Windows.Forms.Timer();
            Timer_Timer.Interval = 10000;
            Timer_Timer.Tick += new EventHandler(Timer_timer_Tick);
            Timer_Timer.Start();
        }
        public void Timer_timer_Tick(object sender, EventArgs e)
        {
            _form.PowerUp_Timer_Enable = false;

            System.Windows.Forms.Timer tm = (System.Windows.Forms.Timer)sender;
            tm.Dispose();
        }
    }
}
