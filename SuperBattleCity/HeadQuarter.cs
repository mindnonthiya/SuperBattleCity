using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperBattleCity
{
    public class HeadQuarter
    {
        private PictureBox _pictureBox;

        public HeadQuarter(PictureBox pictureBox)
        {
            _pictureBox = pictureBox;
            LoadPhoenixImage();
        }

        public void LoadPhoenixImage()
        {
            _pictureBox.BackgroundImage = Properties.Resources.Phoenix; 
            _pictureBox.BackgroundImageLayout = ImageLayout.Stretch; 
        }
        public void LoadBrokenPhoenixImage()
        {
            _pictureBox.BackgroundImage = Properties.Resources.Phoenix_Destroyed;
            _pictureBox.BackgroundImageLayout = ImageLayout.Stretch;
        }

    }
}
