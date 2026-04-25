using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇._3;

namespace 贪吃蛇._4
{
    class Food : Gameobject
    { 
        public Food(Snake snake) 
        {
            random(snake);
        }  
        public override void Draw()
        {
            Console.SetCursorPosition(pos.x, pos.y);
            Console.Write("¤");
        }
        public void random(Snake snake)
        { 
            Random r = new Random();
            pos.x = r.Next(1,Game.w/2-1)*2;
            pos.y = r.Next(1, Game.h-4);
            for (int i = 0; i < snake.num; i++)
            {
                if (pos == snake.snakebodies[i].pos)
                { 
                    random(snake);
                    break;
                }
                
            }
        }
    }
}
