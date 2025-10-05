using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5_OOP_Arv
{
    internal class Japanese_Spitz : Dog
    {
        public string Fluffy { get; set; } = "fluffy";
        public Japanese_Spitz(string name, double age, string gender, double weight, string color, string breed, string fluffy) : base(name, age, gender, weight, color, breed)
        {
            Fluffy = fluffy;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine();
            Console.WriteLine($"{Name} is {Fluffy}!");
            Console.WriteLine();
            Guard(); 
        }
        public override void MakeSound()
        {
            base.MakeSound();
        }
        public override void Eat()
        {
            base.Eat();
        }
        public void Guard()
        {
            Console.WriteLine($"{Name} is guarding the house!");
        }

    }
}

