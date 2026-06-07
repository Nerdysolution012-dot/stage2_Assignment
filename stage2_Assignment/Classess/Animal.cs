using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stage2_Assignment.Classess
{
    public class Animal
    {
        public string Name { get; set; }

        public Animal(string name)
        {

            Name = name;
        }

        public virtual void Speak()
        {
            Console.WriteLine($"{Name}: ...");
        }
    }

    public class Dog : Animal
    {
        public Dog(string name) : base(name)
        {

        }

        public override void Speak()
        {
            Console.WriteLine($"{Name}: Woof!");
        }
    }

    public class Cat : Animal
    {
        public Cat(string name) : base(name)
        {

        }

        public override void Speak()
        {
            Console.WriteLine($"{Name}: Meow!");
        }
    }

    public class Cow : Animal
    {
        public Cow(string name) : base(name)
        {

        }

        public override void Speak()
        {
            Console.WriteLine($"{Name}: Moo!");
        }
    }
}
