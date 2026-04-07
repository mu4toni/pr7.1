using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace номер_3
{
    static class CurrencyConverter
    {
        public static double UsdtoRub;
        public static double EurotoRub;

        public static void SetRates(double usdrub, double eurorub)
        {
            UsdtoRub = usdrub;
            EurotoRub = eurorub;
        }
        public static double ConvertUsdtoRub(double usd)
        {
            return usd * UsdtoRub;
        }
        public static double ConvertEurotoRub(double euro)
        {
            return euro * EurotoRub;
        }
    }
    internal class Program
    {

        static void Main(string[] args)
        {
            CurrencyConverter.SetRates(80.5, 88.3);
            Console.WriteLine($"курс usd:{CurrencyConverter.UsdtoRub}руб. euro:{CurrencyConverter.EurotoRub}руб.");
            Console.WriteLine("Введите количество usd для обмена");
            double usdfull = double.Parse( Console.ReadLine() );
            double rubfromusd = CurrencyConverter.ConvertUsdtoRub(usdfull);
            Console.WriteLine("Введите количество euro для обмена");
            double eurofull = double.Parse(Console.ReadLine());
            double rubfromeur = CurrencyConverter.ConvertUsdtoRub(eurofull);
            Console.WriteLine($"{usdfull} USD = {rubfromusd:F2} руб.");
            Console.WriteLine($"{eurofull} USD = {rubfromeur:F2} руб.");

        }
    }
}
