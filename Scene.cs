using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class Scene
    {
        protected List<GameObject> Objects;
        public Scene()
        {
            Objects = new List<GameObject>();
        }
        public List<GameObject> objects { get { return Objects; } }
        public void Add(GameObject obj)
        {
            Objects.Add(obj);
        }
        public void PrintAll()
        {
            foreach(GameObject obj in Objects)
            {
                if(obj != null)
                {
                    obj.Info();
                }
            }
        }
        public GameObject IdSearch(string id)
        {
            while(true)
            {
                foreach (var obj in Objects)
                {
                    if (id == obj.id)
                    {
                        return obj;
                    }
                }
            }
        }
        public void Tick(Player user)
        {
            foreach (var obj in Objects)
            {
                if(obj is IUpdatable iupdatable)
                {
                    if (iupdatable.Update() == -1)
                    {
                        foreach(var obj2 in Objects)
                        {
                            if(obj2 is Trap trapp)
                            {
                                trapp.Interact(user);
                            }
                        }
                    }
                    break;
                }
            }
        }
    }
}
