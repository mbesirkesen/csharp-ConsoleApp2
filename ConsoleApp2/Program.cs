using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{   
    class insan    {
        public string isim;
        public int kilo;
        public int boy;
    }
    class Program
    {
        static void Main(string[] args)
        {
            insan ahmet = new insan();
            ahmet.isim = "ahmet kesen";
            ahmet.kilo = 45;
            ahmet.boy = 145;
            insan besir = new insan();
            besir.isim = "besir kesen";
            besir.kilo = 85;
            besir.boy = 182;
            Console.WriteLine($"ahmetin kilosu : {ahmet.kilo}");
            Console.ReadKey();
        }
    }
}
 