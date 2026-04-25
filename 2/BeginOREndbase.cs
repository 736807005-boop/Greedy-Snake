using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇._1;

namespace 贪吃蛇._2
{
   abstract class BeginOREndbase : IUpdate
    {
        public int Nowindex;
        public string strone;
        public string strtitle;
        public string str = "结束游戏";

        public void Update()
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(Game.w / 2 - strtitle.Length, Game.h / 2 - 4);
            Console.Write(strtitle);
            Console.SetCursorPosition(Game.w / 2 - strone.Length, Game.h / 2 + 2);
            Console.ForegroundColor = Nowindex == 0 ? ConsoleColor.Red : ConsoleColor.White;
            Console.Write(strone);
            Console.SetCursorPosition(Game.w / 2 - strone.Length, Game.h / 2 + 4);
            Console.ForegroundColor = Nowindex == 1 ? ConsoleColor.Red : ConsoleColor.White;
            Console.Write(str);
            switch (Console.ReadKey(true).Key)
            {
                case ConsoleKey.W:
                    Nowindex--;
                    break;
                case ConsoleKey.S:
                    Nowindex++;
                    break;
                case ConsoleKey.J:
                    enterJ();
                    break;
            }
            if (Nowindex > 1)
            {
                Nowindex = 1;
            }
            if (Nowindex < 0)
            {
                Nowindex = 0;
            }
        }
        abstract public void enterJ();
    
    }
}
