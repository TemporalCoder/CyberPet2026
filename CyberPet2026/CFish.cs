using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CyberPet2026
{
    internal class CFish
    {
        private string fishName;
        private int age;
        private int health;
        private int hunger;

        private int x;
        private int y;
        private int xv; // x velocity 
        private int yv; // y velocity
        Random random;

        public CFish()
        {
            fishName = "Bob";
            age = 0;
            health = 100;
            hunger = 15;
        }
        public CFish(string fishName)
        {
            this.fishName = fishName;
            age = 0;
            health = 100;
            hunger = 15;
            random = new Random(0);

            x = random.Next(1,300);
            y = random.Next(1, 300); 
            xv = random.Next(2, 4); 
            yv = random.Next(2, 4); 
        }

        public CFish(string fishName, int rx, int ry)
        {
            this.fishName = fishName;
            age = 0;
            health = 100;
            hunger = 15;
            random = new Random(0);

            x = rx;//random.Next(1, 300);
            y = ry;//random.Next(1, 300);
            xv = random.Next(2, 4);
            yv = random.Next(2, 4);
        }
        public string getFishName() { return fishName; }
        public int getAge() { return age; }
        public int getHealth() { return health; }
        public int getHunger() { return hunger; }

        public int getX() { return x; }
        public int getY() { return y; }

        public void updateFishPos(int sw, int sh)
        {
            x+=xv;
            y+=yv;

            if (x < 0 || x > sw) { xv *= -1; }
            if (y < 0 || y> sh) { yv *= -1; }

        }

    }
}
