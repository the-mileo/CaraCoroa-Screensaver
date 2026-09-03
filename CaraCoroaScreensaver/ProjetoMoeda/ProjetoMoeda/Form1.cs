using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoMoeda
{
    public partial class Form1 : Form
    {
        int rndtime;
        int count;
        Random rand = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            rndtime = rand.Next(10, 50);
            count = 0;
            timer1.Interval = 100;
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if(count >= rndtime)
            {
                timer1.Stop();
                if (((count % 2) == 0 && radioHead.Checked) || ((count % 2) == 1 && radioTail.Checked))
                {
                    MessageBox.Show("Você ganhou! Fuck yeah");
                }
                else
                {
                    MessageBox.Show("A sorte não esteve a seu favor...");
                }
            }
            if (count % 2 == 0)
            {
                pctbox.BackgroundImage = Image.FromFile("C:\\Users\\mileo\\OneDrive\\Imagens\\POO\\CoinTailFearHunger.png");
            } else
            {
                pctbox.BackgroundImage = Image.FromFile("C:\\Users\\mileo\\OneDrive\\Imagens\\POO\\CoinHeadFearHunger.png");
            }

            count = count + 1;
            timer1.Interval = timer1.Interval - 1;
            
        }
    }
}
