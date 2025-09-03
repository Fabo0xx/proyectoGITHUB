using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fabian_Bringas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string codigo;
            string nombres;
            int edad;
            float estatura;
            int anionacimiento;
            Console.WriteLine("Ingrese su codigo");
            codigo = Console.ReadLine();
            Console.WriteLine("Ingrese sus nombres");
            nombres = Console.ReadLine();
            Console.WriteLine("Ingrese su edad");
            edad =int.Parse (Console.ReadLine());
            Console.WriteLine("Ingrese su estatura");
            estatura = float.Parse(Console.ReadLine());
            anionacimiento = 2025 - edad;

            //SALIDA
            Console.WriteLine("Bienvenido!" +nombres);
            Console.Beep(1000, 1500);
            Console.WriteLine("Tu edad es: " + edad, "años");
            Console.WriteLine(("Naciste en el año: " + anionacimiento));


        }
    }
}
    
