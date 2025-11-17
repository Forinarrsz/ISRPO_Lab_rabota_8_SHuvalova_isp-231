global using Base;
using System;
namespace ISRPO_Lab_rabota_8_SHuvalova_isp_231
{
    internal class Program
    {
        static void Main(string[] args)
        {/*
           Person person = new Person();
           person.Name = "Vasya";
           string PersonName = person.Name;
            Console.WriteLine(PersonName);
            */
            var apple = new Product { Name = "Apple", Price = 10.5m, Quantity = 5 };
            var banana = new Product { Name = "Banana", Price = 7.2m, Quantity = -2 };

            Console.WriteLine($"{apple.Name} x {apple.Quantity} = {apple.TotalPrice} rub");
            Console.WriteLine($"{banana.Name} x {banana.Quantity} = {banana.TotalPrice} rub");

            Hero hero = new Hero("Геральт", 120);
            Console.WriteLine($"Имя персонажа: {hero.Name} Уровень персонажа: {hero.lvl} Мана: {hero.Mana} Статус: {hero.Status}");
            hero.TakeDamage(50);
            hero.Heal(30);
            hero.TakeDamage(200);
            hero.Heal(50);
            /*
            Person2 garen;
            garen.age = 25;
            garen.name = "Гарен";
            garen.Print();
            Person2 ahri = new();
            Person2 brand = new("Brand");
            Person2 darius = new("Darius",25);
            ahri.Print();
            brand.Print();
            darius.Print();
            Base.Person3 tom = new("Tom");*/
            Calculate(5);

            Company microsoft = new("Microsoft");
            Person Mike = new("Mike", microsoft);
            Mike.Print();

            var p1 = new Point2D(10, 20);
            var p2 = new Point2D(13, 24);
            Console.WriteLine($"Расстояние: {p1.DistanceTo(p2):F2}");

            State state1 = new State();
            Country country1 = new Country();


        }
        static void Calculate(int t)
        {
            object x = 6;
            int y = 7;
            int z = t + y;

        }
    }
    namespace Base
    {
        class Person3
        {
            string name;
            public Person3(string name) => this.name = name;
            public void PrintBase() => Console.WriteLine($"Name: {name}");


        }
    }
}
