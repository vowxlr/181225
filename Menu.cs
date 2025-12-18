using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class Menu
    {
        protected bool close = false;
        public Menu(Player user)
        {

        }
        public bool Close { get { return close; } }
        public void MenuD(Player user, Scene scene)
        {
            while (close == false)
            {
                Console.WriteLine(" ");
                Console.WriteLine("-------------------");
                Console.WriteLine("#Выберите действие: ");
                Console.WriteLine("1 — Показать все объекты");
                Console.WriteLine("2 — Показать только интерактивные объекты");
                Console.WriteLine("3 — Взаимодействовать с объектом по Id");
                Console.WriteLine("4 — Отключить объект по Id");
                Console.WriteLine("5 — Включить объект по Id");
                Console.WriteLine("0 — Выход");
                Console.WriteLine("-------------------");
                string n = Console.ReadLine().Trim();
                if (int.TryParse(n, out int numb) && (int.Parse(n) >= 0) && (int.Parse(n) <= 5))
                {
                    switch (numb)
                    {
                        case 0:
                            close = true;
                            break;

                        case 1:
                            scene.PrintAll();
                            break;

                        case 2:
                            List<GameObject> obj = scene.objects;
                            foreach(GameObject ob in obj)
                            {
                                if (ob is IInteractable)
                                {
                                    ob.Info();
                                }
                            }
                            break;

                        case 3:
                            string n3 = IsInt(scene);
                            if (scene.IdSearch(n3) is IInteractable interactable)
                            {
                                interactable.Interact(user);
                                user.IdLast(n3);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Object is not interactable");
                            }
                            break;

                        case 4:
                            string n4 = IsInt(scene);
                            scene.IdSearch(n4).Disable();
                            user.IdLast(n4);
                            break;
                        case 5:
                            string n5 = IsInt(scene);
                            scene.IdSearch(n5).Enable();
                            user.IdLast(n5);
                            break;
                    }
                }
            }
        }
        static string IsInt(Scene scene)
        {
            while(true)
            {
                Console.WriteLine("Введите Id объекта");
                string n = Console.ReadLine().Trim();
                if(int.TryParse(n, out int numb))
                {
                    foreach (GameObject ob in scene.objects)
                    {
                        if(n == ob.id)
                        {
                            return n;
                        }
                    }
                }
            }    
        }
    }
}
