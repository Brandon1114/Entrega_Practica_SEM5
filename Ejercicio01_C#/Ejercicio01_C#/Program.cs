using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio01_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double descuento, Precio_Producto, Precio_Final, descuento_aplicado, descuento_adicional;
            int Tipo_Usuario;

            Console.WriteLine("Ingresar precio unitario del producto: ");
            Precio_Producto = double.Parse(Console.ReadLine());

            Console.WriteLine("Ingresar su tipo de usuario: ");
            Console.WriteLine("[1] Estudiante");
            Console.WriteLine("[2] Empleado");
            Console.WriteLine("[3] Cliente frecuente");

            Tipo_Usuario = int.Parse(Console.ReadLine());

            switch (Tipo_Usuario)
            {
                case 1:
                    descuento = Precio_Producto * 0.10;
                    descuento_aplicado = Precio_Producto - descuento;
                    Precio_Final = Precio_Producto - descuento_aplicado;
                    break;
                case 2:
                    descuento = Precio_Producto * 0.15;
                    descuento_aplicado = Precio_Producto - descuento;
                    Precio_Final = Precio_Producto - descuento_aplicado;
                    break;
                case 3:
                    descuento = Precio_Producto * 0.20;
                    descuento_aplicado = Precio_Producto - descuento;
                    Precio_Final = Precio_Producto - descuento_aplicado;
                    break;
                default:
                    Console.WriteLine("Dato ingresado no valido!");
                    Precio_Final = 0;
                    break;
            }
            {
                if (Precio_Final > 500)
                Console.WriteLine("El producto vale mas de 500 asi que se aplica un descuento adicional del 5%");
                descuento_adicional = Precio_Final * 0.05;
                Precio_Final = Precio_Final - descuento_adicional;
            }
            Console.WriteLine($"El total a pagar es: {Precio_Final:F2}");
        }
    }
}
