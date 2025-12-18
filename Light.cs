using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class Light : GameObject, ITriggerable
    {
        private bool IsOn = false;
        public Light(string id, string name, bool isactive) : base(id, name, isactive)
        {

        }
        public bool isOn { get { return IsOn; } }
        public override void Info()
        {
            Console.WriteLine(Id + " Это свет.");
        }
        public void Trigger()
        {
            if(IsOn == false)
            {
                IsOn = true;
                Console.WriteLine("Вы включили свет");
            }
            else
            {
                IsOn = false;
                Console.WriteLine("Вы выключили свет");
            }
        }
    }
}
