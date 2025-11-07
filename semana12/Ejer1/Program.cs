using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejer1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;
            Estudiante estu=new Estudiante();

            do
            {
                Console.Clear();
                Console.WriteLine("BIENVENIDOS AL SISTEMA DE REGISTRO DE EDADES\n");
                Console.WriteLine("***Menú de opciones***");
                Console.WriteLine("*  0.Salir     *");
                Console.WriteLine("*  1.Registrar *");
                Console.WriteLine("*  2.Mostrar   *");
                Console.WriteLine("*  3.Eliminar  *");
                Console.WriteLine("*  4.Ordenar   *");
                Console.WriteLine("****************\n");

                int opc;
                while (true)
                {
                    Console.WriteLine("Ingrese una opción:");
                    if 
                        (int.TryParse(Console.ReadLine(), out opc) & opc >= 0 & opc <= 4)
                        break;
                    else 
                        Console.WriteLine("Ingrese una opción valida!\n");
                }
                switch (opc)
                {
                    case 0:return;
                    case 1:estu.registrar(); 
                        break;
                    case 2: estu.mostrar();
                        break;
                    case 3:estu.eliminar();
                        break;
                    case 4:estu.ordenar();
                        break;
                       
                }
                while(true)
                {
                    Console.WriteLine("\nDeseas continuar((s/n):");
                    conti= Console.ReadLine(); 
                    if
                        (conti=="s" || conti=="n")
                        break;
                    else
                        Console.WriteLine("Ingrese solo 's' o 'n'! \n");
                }
            } while (conti=="s");
        }
    }
}
