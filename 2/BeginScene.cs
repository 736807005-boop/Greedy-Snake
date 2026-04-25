using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 贪吃蛇._2
{
    class BeginScene : BeginOREndbase
    {
        public BeginScene()
        {
            strone = "开始游戏";
            strtitle = "开始游戏界面";
        }

        public override void enterJ()
        {
            if (Nowindex == 0)
            {
                Game.ChangeScene(E_scene.Game);
            }
            else 
            { 
                Environment.Exit(0);
            }
        }
    }
}
