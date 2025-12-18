using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _181225
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player();
            Scene scene = new Scene();
            Menu menu = new Menu(player);

            Checkpoint checkpoint = new Checkpoint("00", "Чекпоинт", true);
            Door door = new Door("01", "Дверь", true);
            Trap trap = new Trap("02", "Ловушка", true);
            Light light = new Light("03", "Свет", true);
            Button button = new Button("04", "Кнопка", true);
            TimedTrap timetrap = new TimedTrap("05", "Ловушка на время", false);

            GameObject ch = checkpoint;
            GameObject d = door;
            GameObject tr = trap;
            GameObject butt = button;

            scene.Add(ch);
            scene.Add(d);
            scene.Add(tr);
            scene.Add(light);
            scene.Add(butt);

            menu.MenuD(player, scene);

        }
    }
}
