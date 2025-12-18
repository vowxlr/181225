using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class TimedTrap : Trap, IUpdatable
    {
        protected int Delay = 10;
        public TimedTrap(string id, string name, bool isactive) : base(id, name, isactive)
        {

        }
        public int delay { get { return Delay; } }
        public int Update()
        {
            Delay--;
            if (Delay <= 0)
            {
                Delay = 10;
                return -1;

            }
            else
                return 1;
        }
    }
}
