using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana3crear
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //que lea imprima los nombres, edad y estatura
            //de un alumno y determine su año de nacimiento

            //ENTRADA(declarar variables)
            string nombres; //a-z 1-9 s"|s#|
            int edad;       //17
            float estatura; // 1.89
            int anio;
            //float: 12341.123456789
            //double: 123.123456789121314
            //decimal: 123.1234567892345689123

            //PROCESO(logica)
            Console.WriteLine("Ingrese sus nombres:");
            nombres = Console.ReadLine();//leer lineas en la consola

            Console.WriteLine("ingrese su edad:");
            edad = int.Parse(Console.ReadLine());//leer lineas en la consola

            Console.WriteLine("ingrese su estatura:");
            estatura = float.Parse(Console.ReadLine());//leer lineas en la consola

            anio = 2025 - edad;
            Console.WriteLine("Bienvendido!!!");
            Console.WriteLine(nombres + " tu edad es:" + edad + "años");
            Console.WriteLine("y tu año nacimiento es" + anio);
            anio = 2025 - edad;
            //SALIDAD(imprimir los resultados
            Console.WriteLine("Bienvenido!!!");
            Console.WriteLine("y tu año de nacimiento");
        }
    }
}
