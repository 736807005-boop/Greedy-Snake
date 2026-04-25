using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇._1;
using 贪吃蛇._4;

namespace 贪吃蛇._3
{
    class Gamescene : IUpdate
    {
        Map Map;
        Snake Snake;
        Food Food;
        int index = 0;
        public Gamescene()
        {
            Snake= new Snake();
            Map = new Map();
            Food= new Food(Snake);
            Map.Draw();
        }
        public void Update()
        {
            if (index % 30000000 == 0)
            {
                Snake.Addbody(Food);
                Snake.Move();
                Snake.Draw();
                Food.Draw();
                Snake.checkdie(Map);
                index = 0;
            }
            index++;
        }

    }
}
