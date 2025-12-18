using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal abstract class GameObject
    {
        protected string Id;
        protected string Name;
        private bool IsActive;

        public GameObject(string id, string name, bool isactive)
        {
            this.Id = id;
            this.Name = name;
            this.IsActive = isactive;
        }
        public string id { get { return Id; } }
        public string name { get { return Name; } }
        public bool isActive { get { return IsActive; } }
        public abstract void Info();
        public void Enable()
        {
            IsActive = true;
            Console.WriteLine("Вы включили предмет");
        }
        public void Disable()
        {
            IsActive = false;
            Console.WriteLine("Вы выключили предмет");
        }

    }
}
