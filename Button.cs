using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class Button : GameObject, IInteractable
    {
        public Button(string id, string name, bool isactive) : base(id, name, isactive)
        {

        }
        public override void Info()
        {
            Console.WriteLine(Id + " Это кнопка.");
        }
        public void Interact(Player player)
        {
            Console.WriteLine("Вы нажали на кнопку");
        }
    }
}
