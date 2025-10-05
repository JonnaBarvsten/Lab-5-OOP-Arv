using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5_OOP_Arv
{
    internal abstract class Animal
    {
        public string Name { get; set; } = "No name"; 
        public double Age { get; set; } = 0;
        public string Gender { get; set; } = "Unknown";
        public double Weight { get; set; } = 0;
        public string Color { get; set; } = "Unknown";
        

        public Animal(string name, double age, string gender, double weight, string color) 
        {
            Name = name;
            Age = age;
            Gender = gender;
            Weight = weight;
            Color = color;
            
        }
        public virtual void PrintInfo() 
        {
            Console.WriteLine($"Name: {Name}\nAge: {Age} years old\nGender: {Gender}\nWeight: {Weight} kg\nColor: {Color}");
        }
        public abstract void MakeSound();
        public virtual void Sleep() 
        {
            Console.WriteLine($"zzZZZzz\t {Name} is sleeping\tzzZZZzz ");
        }
        public abstract void Eat();
       
       

    }
}

