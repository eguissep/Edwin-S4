using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicios_s4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Ej1();
            Ej2();
            Ej3();
        }
        static void Ej1()
        {
            Console.WriteLine("Ingresar monto de renta");
            int renta = int.Parse(Console.ReadLine());
            if (renta > 4000)
            {
                double impuesto = renta + (renta * 0.5);
                Console.WriteLine("El monto a pagar más impuesto es:" + impuesto);
            }
            Console.WriteLine("No paga impuesto, por lo tanto su monto a pagar es:" + renta);
        }
        static void Ej2()
        {
            Console.WriteLine("Ingrese un numero");
            int numero = int.Parse(Console.ReadLine());
            int par = numero % 2;
            if (par == 0)
            {
                Console.WriteLine("El numero es par");
            }
            else
            {
                Console.WriteLine("El numero es impar");
            }
        }
        static void Ej3()
        {
            Console.WriteLine("Ingrese un numero");
            int numero = int.Parse(Console.ReadLine());
            if (numero%2!=0 & numero%5==0)
            {
                Console.WriteLine("El numero es impar y multiplo de 5");
            }
            if (numero % 2 != 0)
            {
                Console.WriteLine("El numero solo es impar");
            }
            if (numero % 5 == 0)
            {
                Console.WriteLine("El numero solo es multiplo de 5");
            }
            else
            {
                Console.WriteLine("El numero no cumple con ninguna de las condiciones");
            }
        }
    }
}
