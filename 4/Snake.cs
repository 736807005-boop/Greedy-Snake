using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇._3;

namespace 贪吃蛇._4
{
    enum E_Move
    { 
        up, down, left, right
    }
    class Snake:IDraw
    {
        public Snakebody[] snakebodies;
        public int num;
        public E_Move move = E_Move.right;
        public Snake()
        { 
            snakebodies = new Snakebody[200];
            snakebodies[0] = new Snakebody(E_type.head, new position(Game.w / 2, Game.h / 2));
            num++;
        }

        public void Draw()
        {
            for (int i = 0; i < num; i++)
            {
                snakebodies[i].Draw();
            }
        }
        public void Move()
        {
            Console.SetCursorPosition(snakebodies[num - 1].pos.x, snakebodies[num - 1].pos.y);
            Console.Write("  ");
            for (int i = num-1; i > 0; i--)
            {
                snakebodies[i].pos = snakebodies[i-1].pos;
            }
            switch (move)
                {
                    case E_Move.up:
                        move = E_Move.up;
                        snakebodies[0].pos.y--;
                        break;
                    case E_Move.down:
                        move = E_Move.down;
                        snakebodies[0].pos.y++;
                        break;
                    case E_Move.left:
                        move = E_Move.left;
                        snakebodies[0].pos.x -= 2;
                        break;
                    case E_Move.right:
                        move = E_Move.right;
                        snakebodies[0].pos.x += 2;
                        break;
                }  
            if (Console.KeyAvailable)
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.W:
                        if (num > 1 && move == E_Move.down)
                        {
                            break;
                        }
                        move= E_Move.up;
                        break;
                    case ConsoleKey.S:
                        if (num > 1 && move == E_Move.up)
                        {
                            break;
                        }
                       move = E_Move.down;
                        break;
                    case ConsoleKey.A:
                        if (num > 1 && move == E_Move.right)
                        {
                            break;
                        }
                      move= E_Move.left;
                        break;
                    case ConsoleKey.D:
                        if (num > 1 && move == E_Move.left)
                        {
                            break;
                        }
                       move = E_Move.right;
                        break;
                }
            }
        }
        public void Addbody(Food food)
        {
            if (snakebodies[0].pos == food.pos)
            {
                food.random(this);
                snakebodies[num] = new Snakebody(E_type.body,new position(3,3));
                num++;
            }
            
        }
        public void checkdie(Map map)
        { 
            bool j = false;
            for (int i = 1; i < num; i++)
            {
                if (snakebodies[0].pos == snakebodies[i].pos)
                { 
                    j= true;
                }
            }
            for (int i = 0; i < map.num; i++)
            {
                if (snakebodies[0].pos == map.walls[i].pos)
                {
                    j = true;
                }
            }
            if (j == true)
            {
                Game.ChangeScene(E_scene.End);
            }
        }

    }
}
