using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5_OOP_Arv
{
    internal class Pitbull : Dog 
    {
        public string Muscles { get; set; } = "big muscles";
        public Pitbull(string name, double age, string gender, double weight, string color, string breed, string muscles) : base(name, age, gender, weight, color, breed) 
        {
            Muscles = muscles;
        }
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine();
            Console.WriteLine($"{Name} has huge {Muscles}!");
            Console.WriteLine();
            Battle();
        }
        public override void MakeSound()
        {
            base.MakeSound();
        }
        public override void Eat()
        {
            base.Eat();
        }
        public void Battle()
        {
            Console.WriteLine($"{Name} is in a battle.");
        }
    }
}
