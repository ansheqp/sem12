using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejer1
{
    internal class Estudiante
    {
        byte[] edades = new byte[0];
        int posi = 0;

        public void registrar()
        {
            byte edad;
            while (true)
            {
                Console.WriteLine("Ingrese una edad: ");
                if
                     (byte.TryParse(Console.ReadLine(), out edad) & edad >= 14 & edad <= 120)
                    break;
                else
                    Console.WriteLine("Ingrese una edad valida!\n");
            }
            Array.Resize(ref edades,edades.Length+1);
            edades[posi]=edad;
            posi++;
            Console.WriteLine("\nEdad registrada correctamente");
        } 

        public void mostrar()
        {
            Console.WriteLine("\nPOSI\tEDAD\n");
            for(int i=0; i < edades.Length; i++)
            {
                Console.WriteLine(i + "\t" + edades);
            }
        }

        public void eliminar()
        {
            Console.WriteLine("\nIngrese la edad a eliminar: ");
            byte eli=byte.Parse(Console.ReadLine());

            int indice = -1;

            for (int i=0;i<edades.Length;i++)
            {
                if(edades[i] == eli)
                    indice=1;
            }

            if (indice != -1)
            {
                for (int j=0;j<edades.Length;j++)
                {
                    edades[j] = edades[j+1];
                }
                Array.Resize(ref edades, edades.Length -1);
                posi--;
                Console.WriteLine("\nEdad elimiada correctamente");
            }
            else
                Console.WriteLine("No existe. No se puede eliminar\n");
        }
        public void ordenar()
        {
            for (int i = 0; i < edades.Length; i++)
            {
                for (int j = 0; j < edades.Length-1-i; j++)
                {
                    if (edades[j] < edades[j + 1])
                    {
                        byte temporal = edades[j];
                        edades[j] = edades[j + 1];
                        edades[j + 1] = temporal;
                    }
                }
            }
            Console.WriteLine("\nSe ordeno correctamente");
        }
    }
}
