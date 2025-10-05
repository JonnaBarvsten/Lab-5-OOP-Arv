using System.Drawing;
using System.Reflection;
using System.Security.Cryptography;

namespace Lab_5_OOP_Arv
{
    internal class Program
    {
        static void Main(string[] args)
        {
          
        

         
            
            List<Animal> myAnimal = new List<Animal> ();
            myAnimal.Add (new Dog ("Pluto", 2, "Male", 3, "Black", "Chihuahua"));
            myAnimal.Add(new Cat("Lisa", 4, "Female", 9, "Mixed", "outdoor"));
            myAnimal.Add(new Bird("Gösta", 1, "Male", 1.5, "Brown", "Yes"));
            myAnimal.Add(new Japanese_Spitz("Belle", 5, "Female", 6.7,"White", "Japanese Spitz", "very very fluffy"));
            myAnimal.Add(new Pitbull("Simba", 3, "Male", 35.5, "Light brown", "Pitbull", "muscles"));

            foreach (var animal in myAnimal) 
            {
                animal.PrintInfo();
                Console.WriteLine();
                animal.MakeSound();
                Console.WriteLine();
                animal.Eat();
                Console.WriteLine();
                animal.Sleep();
                Console.WriteLine();
               
               
            }

            
            



            
            
        }
    }
}






