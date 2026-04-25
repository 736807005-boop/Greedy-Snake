using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 贪吃蛇._3
{
    struct position
    {
        public int x; public int y;
        public static bool operator ==(position p1, position p2)
        {
            if (p1.x == p2.x && p1.y == p2.y) return true;
            return false;
        }
        public static bool operator !=(position p1, position p2)
        {
            if (p1.x == p2.x && p1.y == p2.y) return false;
            return true;
        }
        public position(int x ,int y)
        {
            this.x = x;
            this.y = y;
        }
    }
}
