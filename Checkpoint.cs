using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class Checkpoint : GameObject, IInteractable
    {
        private string LastCheckpointId;
        public Checkpoint(string id, string name, bool isactive) : base(id, name, isactive)
        {
            LastCheckpointId = "Ничего";
        }
        public string lastCheckpointId { get { return LastCheckpointId;  } }
        public override  void Info()
        {
            Console.WriteLine(Id + " Это чекпоинт.");
        }
        public void Interact(Player player)
        {
            LastCheckpointId = player.LastCheckpointId;
            Console.WriteLine("Последний Id: " + lastCheckpointId);
        }
    }
}
