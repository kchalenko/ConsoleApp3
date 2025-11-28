using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Animal
    {
        public string Name { get; set; }
        public string Species { get; set; }
        public int Age { get; set; }

        public Animal(string name, string species, int age)
        {
            Name = name;
            Species = species;
            Age = age;
        }

        public void Sleep()
        {
            Console.WriteLine("Животное спит.");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Имя: " + Name + " вид: " + Species + " возраст: " + Age);
        }
    }

    class Mammal : Animal
    {
        public string FurColor { get; set; }

        public Mammal(string name, string species, int age, string furColor)
            : base(name, species, age)
        {
            FurColor = furColor;
        }

        public void FeedMilk()
        {
            Console.WriteLine("Млекопитающее кормит детенышей молоком!");
        }

        public void Sleep()
        {
            Console.WriteLine("Млекопитающее спит в укрытии.");
        }

        public new void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Цвет шерсти: " + FurColor);
        }
    }

    class Hoofed : Mammal
    {
        public int HoofCount { get; set; }

        public Hoofed(string name, string species, int age, string furColor, int hoofCount)
            : base(name, species, age, furColor)
        {
            HoofCount = hoofCount;
        }

        public void Run()
        {
            Console.WriteLine("Парнокопытное быстро бежит!");
        }

        public void Sleep()
        {
            Console.WriteLine("Парнокопытное спит стоя.");
        }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Количество копыт: " + HoofCount);
        }
    }

    class Bird : Animal
    {
        public double Wingspan { get; set; }

        public Bird(string name, string species, int age, double wingspan)
            : base(name, species, age)
        {
            Wingspan = wingspan;
        }

        public void Fly()
        {
            Console.WriteLine("Птица взлетает в небо!");
        }

        public void Sleep()
        {
            Console.WriteLine("Птица спит на ветке.");
        }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Размах крыльев: " + Wingspan + " см");
        }
    }

    class Eagle : Bird
    {
        public Eagle(string name, string species, int age, double wingspan)
            : base(name, species, age, wingspan)
        {
        }

        public void Hunt()
        {
            Console.WriteLine("Орел выслеживает добычу с высоты!");
        }

        public void Sleep()
        {
            Console.WriteLine("Орел спит в гнезде на скале.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Mammal mammal = new Mammal("Барсик", "Тигр", 5, "оранжевый с черными полосами");
            Hoofed hoofed = new Hoofed("Бемби", "Олень", 3, "коричневый", 4);
            Bird bird = new Bird("Кеша", "Попугай", 2, 25.5);
            Eagle eagle = new Eagle("Беркут", "Золотой орел", 4, 220.0);

            mammal.DisplayInfo();
            mammal.FeedMilk();
            mammal.Sleep();
            Console.WriteLine();

            hoofed.DisplayInfo();
            hoofed.FeedMilk();
            hoofed.Run();
            hoofed.Sleep();
            Console.WriteLine();

            bird.DisplayInfo();
            bird.Fly();
            bird.Sleep();
            Console.WriteLine();

            eagle.DisplayInfo();
            eagle.Fly();
            eagle.Hunt();
            eagle.Sleep();
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}