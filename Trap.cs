using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class Trap : GameObject, IInteractable, IDamageable
    {
        protected int Damage = 10;
        public Trap(string id, string name, bool isactive) : base(id, name, isactive)
        {

        }
        public override void Info()
        {
            Console.WriteLine(Id + " Это ловушка.");
        }
        public void Interact(Player player)
        {
            player.ApplyDamage(Damage);
            Console.WriteLine("Вы попали в ловушку.");
        }
        public void ApplyDamage(int damage)
        {
            Disable();
        }
    }
}
