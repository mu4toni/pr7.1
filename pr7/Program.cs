using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr7
{
    public class Car
    {
        public string Brand;
        public string Model;
        public int Speed;

        private static int totalCars = 0;

        public Car()
        {
            Brand = "хз";
            Model = "хз";
            Speed = 130;
            totalCars++;
        }

        public Car(string brand, string model, int speed)
        {
            Brand = brand;
            Model = model;
            Speed=speed;
            totalCars++;
        }

        public static int GetTotalCars() 
        { 
            return totalCars;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Бренд машины:{Brand}. Модель прекраснейшей машины: {Model}. Максималка машиночки:{Speed}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car();
            Car car2 = new Car("Opel", "Astra", 210);
            Car car3 = new Car("Lada", "Granta", 180);
            Console.WriteLine("---------------------Ваши машины--------------------");
            Console.WriteLine("Машина номер 1");
            car1.PrintInfo();
            Console.WriteLine("Машина номер 2");
            car2.PrintInfo();
            Console.WriteLine("Машина номер 3");
            car3.PrintInfo();
            Console.WriteLine($"-----------Количество созданных машин: {Car.GetTotalCars()}-------------");
        }
    }
}
