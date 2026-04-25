using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 贪吃蛇._3
{

    abstract class Gameobject : IDraw
    {
        abstract public void Draw();
        public position pos;

    }
}
