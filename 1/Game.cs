using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using 贪吃蛇._1;
using 贪吃蛇._2;
using 贪吃蛇._3;

namespace 贪吃蛇
{
    enum E_scene
    {
        Begin,Game,End    
    }
    class Game
    {
        public const int w=60; //设置终端宽度
        public const int h=40; //设置终端高度
        public static IUpdate Nowscene;
        public Game()
        {
            Console.CursorVisible= false;
            Console.SetWindowSize(w,h);  //画布大小
            Console.SetBufferSize(w, h); //视口大小
            ChangeScene(E_scene.Begin); 
        }
        public void Start()
        {
            if (Nowscene != null)
            {
                while (true)
                {
                    Nowscene.Update();
                }
            }
        }
        public static void ChangeScene(E_scene e_Scene)
        {
            Console.Clear();
            switch (e_Scene) 
            { 
                case E_scene.Begin:
                    Nowscene = new BeginScene();
                    break;
                case E_scene.End:
                    Nowscene = new EndScene();
                    break;
                case E_scene.Game:
                    Nowscene = new Gamescene();
                    break;
            }
        }

        
    }
}
