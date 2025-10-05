using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5_OOP_Arv
{
    internal class Cat : Animal
    {
        public string InOrOut { get; set; } = "Indoor";
        public Cat(string name, double age, string gender, double weight, string color, string inorout) : base(name, age, gender, weight, color) 
        {
            InOrOut = inorout;  
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine();
            Console.WriteLine($"{Name} is an {InOrOut} cat.");
            Console.WriteLine();
            Scratch();
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} is saying: Mjao mjao!");
        }

        public override void Eat()
        {
            Console.WriteLine($"{Name} is eating fish.");
        }

        public void Scratch()
        {
            Console.WriteLine($"{Name} is scratching the furniture. Noooooo!");
        }

    }
}
