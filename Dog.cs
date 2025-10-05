using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5_OOP_Arv
{
    internal class Dog : Animal
    {
        public string Breed { get; set; }
        public Dog(string name, double age, string gender, double weight, string color, string breed) : base(name, age, gender, weight, color) 
        {
            Breed = breed;
        }
    

        public override void PrintInfo()
        {
            Console.WriteLine($"Name: {Name}\nAge: {Age} years old\nGender: {Gender}\nWeight: {Weight} kg\nColor: {Color}\nBreed: {Breed}");
            Console.WriteLine();
            Feetch();
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} is saying: Woff Woff!");
        }
        public override void Eat()
        {
            Console.WriteLine($"{Name} is eating meat.");
        }
        public void Feetch()
        {
            Console.WriteLine($"{Name} is playing feetch!");
        }
    }
}

