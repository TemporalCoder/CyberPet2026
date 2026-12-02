using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CyberPet2026
{
    public partial class Form1 : Form
    {
        private Image myImage;
        int numOfFishes; 
        
        List<CFish> fishList = new List<CFish>();
        public Form1()
        {
            InitializeComponent();
            myImage = Image.FromFile("RobotFish.png");
            numOfFishes = 10;
            Random rnd = new Random();
            for(int i =0;i<numOfFishes;i++)
            {

                fishList.Add(new CFish("", rnd.Next(300), rnd.Next(300)));
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < numOfFishes; i++)
            {
                fishList[i].updateFishPos(pictureBox1.Width, pictureBox1.Height);
            }
            
            Refresh();
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            for (int i = 0; i < numOfFishes; i++)
            {
                e.Graphics.DrawImage(myImage, new Rectangle(fishList[i].getX(), fishList[i].getY(), 20, 20));
            }
         }
    }
}
