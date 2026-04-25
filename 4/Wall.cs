using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇._3;

namespace 贪吃蛇._4
{
    class Wall : Gameobject
    {
        public Wall(position pos)
        {
            this.pos = pos;

        }
        public override void Draw()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(pos.x, pos.y);
            Console.Write("■");
        }
    }
}
