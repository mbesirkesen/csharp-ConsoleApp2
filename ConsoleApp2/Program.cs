using System;

namespace ConsoleApp2
{
    internal static class Program
    {
        private static void Main(string[] args)
        {
            var kisiler = new[]
            {
                new Insan { Isim = "Ahmet Kesen", Kilo = 45, Boy = 145 },
                new Insan { Isim = "Besir Kesen", Kilo = 85, Boy = 182 },
            };

            foreach (var kisi in kisiler)
            {
                Console.WriteLine(kisi);
            }

            if (Environment.UserInteractive && !Console.IsInputRedirected)
            {
                Console.WriteLine();
                Console.WriteLine("Çıkmak için bir tuşa basın...");
                Console.ReadKey(intercept: true);
            }
        }
    }
}
