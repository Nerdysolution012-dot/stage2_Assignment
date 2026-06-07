using stage2_Assignment.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stage2_Assignment.Classess
{
    public class Player : IMoveable, ISaveable
    {

        public int Speed { get; set; } = 5;

        public void Move(int x, int y)
        {
            Console.WriteLine($"Moving to ({x}, {y}) at speed {Speed}");

        }

        public void Save()
        {
            Console.WriteLine("Player data saved.");
        }
    }
}
