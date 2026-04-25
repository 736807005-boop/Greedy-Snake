using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 贪吃蛇._2
{
    class EndScene:BeginOREndbase
    {
        public EndScene() {
            strone = "继续游戏";
            strtitle = "结束游戏界面";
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
