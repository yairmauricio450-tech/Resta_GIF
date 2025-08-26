using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resta_GIF
{
    class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, total ;
            Console.Write("Ingrese el primero numero: ") ;
            n1 = int.Parse(Console.ReadLine()) ;
            Console.Write("Ingrese el segundo numero: ");
            n2 = int.Parse(Console.ReadLine()) ;
            total = n1 - n2 ;
            Console.WriteLine($"El resultado de la resta seria: {total}") ;
        }
    }
}
