using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromedioNumeros
{
    class Program
    {
        static void Main(string[] args)
        {
            float n1, n2, n3, r;
            Console.WriteLine("Ingrese los 3 numeos a promediar");

            n1 = float.Parse(Console.ReadLine());
            n2 = float.Parse(Console.ReadLine());
            n3 = float.Parse(Console.ReadLine());

            r = (n1 + n2 + n3) / 3;

            Console.WriteLine("El promedio es: " + r);
        }
    }
}
