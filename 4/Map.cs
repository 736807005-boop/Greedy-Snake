using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇._3;

namespace 贪吃蛇._4
{
    class Map : IDraw
    {
        public Wall[] walls = new Wall[200];
        public int num;
        public Map()
        {
            num = 0;
            for (int i = 0; i < Game.w ; i += 2)
            {
                walls[num] = new Wall(new position(i, 0));
                num++;
                walls[num] = new Wall(new position(i, Game.h - 4));
                num++;
            }

            for (int i = 1; i < Game.h - 4; i += 1)
            {
                walls[num] = new Wall(new position(0, i));
                num++;
                walls[num] = new Wall(new position(Game.w - 2, i));
                num++;
            }
        }
            public void Draw()
            {
                for (int i = 0; i < num; i++)
                {
                    walls[i].Draw();
                }
            }
        }
    }
