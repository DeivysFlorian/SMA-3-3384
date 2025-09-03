using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMA_3_3384
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Solcitar o imprimir el nombre, edad, estatura de un alumno
            //Mostrar en que año nacio


            //ENTRADA (Declarar variables)

            string nombre;
            int edad, ano;
            float estatura;


            //PROCESO (Logica)
            Console.WriteLine("Ingrese su nombre: ");
            nombre = Console.ReadLine();
            Console.Beep(1000, 1000);
            Console.WriteLine("Ingrese su edad: ");
            edad=int.Parse(Console.ReadLine());
            Console.Beep(1000, 1000);
            Console.WriteLine("Ingrese su estatura: ");
            estatura=float.Parse(Console.ReadLine());
            Console.Beep(1000, 1000);

            ano = 2025 - edad;

            //SALIDA (Mostrar resultados)
            Console.WriteLine("Bienvenido!!!");
            Console.WriteLine(nombre + " tu edad es: " + edad);
            Console.WriteLine("Tú naciste el año: "+ano);
            



            Console.ReadKey();
        }
    }
}
