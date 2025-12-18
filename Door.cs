using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class Door : GameObject, IInteractable
    {
        private bool status = false;
        private bool requiredAccess = true;
        public Door(string id, string name, bool isactive) : base(id, name, isactive)
        {

        }
        public override void Info()
        {
            Console.WriteLine(Id + " Это дверь.");
        }
        public void Interact(Player player)
        {
            if(requiredAccess == player.HasAccessCard)
            {
                if (status == false)
                {
                    status = true;
                    Console.WriteLine("Вы открыли дверь");
                }
                else
                {
                    status = false;
                    Console.WriteLine("Вы закрыли дверь");
                }
            }
            else
            {
                Console.WriteLine("У вас недостаточный доступ");
            }
        }
    }
}
