using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio02_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int nota;
            double Raíz_C, Potencia;

            Console.WriteLine("Ingresar nota: ");
            nota = int.Parse(Console.ReadLine());

            if (nota >= 0 && nota <= 20)
            {
                switch (nota)
                {
                    case int n when n >= 0 && n <= 10:
                        Console.WriteLine("DESAPROBADO");
                        break;
                    case int n when n >= 11 && n <= 13:
                        Console.WriteLine("REGULAR");
                        break;
                    case int n when n >= 14 && n <= 17:
                        Console.WriteLine("BUENO");
                        break;
                    case int n when n >= 18 && n <= 20:
                        Console.WriteLine("EXCELENTE");
                        break;
                }
                if (nota >= 14 && nota % 2 == 0)
                    Console.WriteLine("Buen desempeño con nota par.");
                else if (nota % 2 != 0 || nota < 11)
                    Console.WriteLine("Necesita reforzar.");
                else
                    Console.WriteLine("ERROR: Nota no válida. La nota debe estar entre 0 y 20.");
            }
            Raíz_C = Math.Sqrt(nota);
            Potencia = Math.Pow(nota, 3);


            Console.WriteLine("La nota es: " + nota);
            Console.WriteLine("La raíz cuadrada es: " + Raíz_C);
            Console.WriteLine("La potencia al cubo es: " + Potencia);
        }
    }
}
