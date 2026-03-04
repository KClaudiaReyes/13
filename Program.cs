using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary < string , double> notas = new Dictionary< string , double>();

            notas.Add("Ana" ,65);
            notas.Add("Miguel",78);
            notas.Add(" Alejandra", 95);
            notas.Add("Matias", 89);
            notas.Add("Elena",98);

            
            double total = 0;

            foreach (var estudiante in notas)
            {
                total += estudiante.Value;
            }
            double Promedio = total / notas.Count;

            Console.WriteLine("el promedio es " + Promedio);
            Console.WriteLine(" suma de las notas "+ total);


        }
    }
}
