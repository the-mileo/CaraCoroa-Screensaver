using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoScreensaver
{
    public partial class Form1 : Form
    {

        int velocityX = 4;
        int velocityY = 4;

        public Form1()
        {
            InitializeComponent();
            pctbox.BackgroundImage = Properties.Resources.Rher180x180;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            int screenW = this.Size.Width;
            int screenH = this.Size.Height - 25;

            int pctW = pctbox.Width;
            int pctH = pctbox.Height;

            int x = pctbox.Location.X;
            int y = pctbox.Location.Y;

            x = x + velocityX;
            y = y + velocityY;

            if ((x<0) || (x > (screenW - pctW)))
            {
                velocityX = -velocityX;
            } else
            {
                pctbox.Location = new Point(x, y);
            }

            if ((y < 0) || (y > (screenH - pctH)))
            {
                velocityY = -velocityY;
            } else
            {
                pctbox.Location = new Point(x, y);
            }
        }
    }
}
