using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5_OOP_Arv
{
    internal class Bird : Animal 
    {
        public string LayingEggs { get; set; } = "Yes";
        public Bird(string name, double age, string gender, double weight, string color, string layingeggs) : base(name, age, gender, weight, color) 
        {
            LayingEggs = layingeggs;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine();
            Console.WriteLine($"Is {Name} laying egg?:  {LayingEggs}");
            Console.WriteLine();
            Fly();
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} is saying: pip pip pip!");
        }
        public override void Eat()
        {
            Console.WriteLine($"{Name} is eating worms.");
        }

        public void Fly()
        {
            Console.WriteLine($"{Name} is flying away! Stop him!");
        }
    }
}
