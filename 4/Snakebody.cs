using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇._3;

namespace 贪吃蛇._4
{
    enum E_type
    { 
        head,body
    }
    class Snakebody : Gameobject
    {
        E_type type;
        public Snakebody(E_type type,position position)
        {
            this.type = type;
            this.pos= position;
        }

        public override void Draw()
        {
            switch (type)
            {
                case E_type.head:
                    Console.SetCursorPosition(pos.x, pos.y);
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.Write("○");
                    break;
                case E_type.body:
                    Console.SetCursorPosition(pos.x, pos.y);
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write("■");
                    break;
            }
        }
    }
}
