using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace SuperBattleCity
{
    public class SoundBoard
    {
        public SoundPlayer _HitSound;
        public SoundPlayer _StartSound;
        private SoundPlayer _Enemy_BonusSound;
        private SoundPlayer _Enemy_Sound;
        private SoundPlayer _PowerUp;
        private SoundPlayer _Win;
        private SoundPlayer _Lose;
        private SoundPlayer _Menu;
        private SoundPlayer _Shooted;
        public SoundBoard()
        {
            _HitSound = new SoundPlayer(Properties.Resources.BulletHit);
            _StartSound = new SoundPlayer(Properties.Resources.Start1);
            _Enemy_Sound = new SoundPlayer(Properties.Resources.enemyDie);
            _Enemy_BonusSound = new SoundPlayer(Properties.Resources.Bonus);
            _PowerUp = new SoundPlayer(Properties.Resources.PowerUp);
            _Win = new SoundPlayer(Properties.Resources.Win);
            _Lose = new SoundPlayer(Properties.Resources.Lose);
            _Menu = new SoundPlayer(Properties.Resources.Menu);
            _Shooted = new SoundPlayer(Properties.Resources.TankShooted);
        }
        public void HitSound()
        {
            _HitSound.Stop();
            _HitSound.Play();
        }
        public void StartSound()
        {
            _StartSound.Stop();
            _StartSound.Play();
        }
        public void EnemyDie()
        {
            _Enemy_Sound.Stop();
            _Enemy_Sound.Play();
        }
        public void EnemyDieBonus()
        {
            _Enemy_BonusSound.Stop();
            _Enemy_BonusSound.Play();
        }
        public void PowerUp()
        {
            _PowerUp.Stop();
            _PowerUp.Play();
        }
        public void Win()
        {
            _Win.Stop();
            _Win.Play();
        }
        public void Menu()
        {
            _Menu.Stop();
            _Menu.PlayLooping();
        }
        public void Lose()
        {
            _Lose.Stop();
            _Lose.Play();

        }
        public void Shooted()
        {
            _Shooted.Stop();
            _Shooted.Play();

        }
    }
}
