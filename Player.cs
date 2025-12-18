using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class Player : IDamageable
    {
        protected int hp;
        protected bool hasAccessCard = true;
        protected string lastCheckpointId;

        public Player() { }
        public int Hp { get { return hp; } }
        public bool HasAccessCard { get { return hasAccessCard; } }
        public string LastCheckpointId { get { return lastCheckpointId; } }
        public void ApplyDamage(int damage)
        {
            hp -= damage;
            if (hp < 0)
            {
                hp = 0;
            }
        }
        public void IdLast(string n)
        {
            lastCheckpointId = n;
        }

    }
}
