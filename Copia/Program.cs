using System;

namespace Copia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int cantidadpersonas = obtenercantidadpersonas();

            string[] nombres = new string[cantidadpersonas];
            int[] edades = new int[cantidadpersonas];

            llenardatos(nombres, edades, 0);

            //preguntar si desea agregar mas personas
            while (preguntarsiagregar())
            {
                int cantidadextra = obtenercantidadpersonas();
                int tamañoactual = nombres.Length;
                int nuevotamaño = tamañoactual + cantidadextra;

                //crear nuevos arreglos 
                string[] nuevosnombres = new string[nuevotamaño];
                int[] nuevasedades = new int[nuevotamaño];

                //copiar los datos anteriores
                for (int i = 0; i < tamañoactual; i++)
                {
                    nuevosnombres[i] = nombres[i];
                    nuevasedades[i] = edades[i];
                }

                //asignar los nuevos arreglos
                nombres = nuevosnombres;
                edades = nuevasedades;

                //llenar nuevas posiciones
                llenardatos(nombres, edades, tamañoactual);

            }

            mostraresultados(nombres, edades);
        }

        static void llenardatos(string[] nombres, int[] edades, int inicio)
        {
            for (int i = inicio; i < nombres.Length; i++)
            {
                Console.WriteLine($"\npersona #{i + 1}");
                Console.Write("Nombre: ");
                nombres[i] = Console.ReadLine();

                edades[i] = obteneredad();
            }
        }

        static bool preguntarsiagregar()
        {
            Console.Write("\n¿Desea registrar más personas? (s/n): ");
            string respuesta = Console.ReadLine().ToLower();

            return respuesta == "s";
        }

        static int obtenercantidadpersonas()
        {
            int cantidad;
            while (true)
            {
                Console.Write("Ingrese la canridad de personas (minimo 1): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out cantidad) && cantidad >= 1)
                {
                    return cantidad;
                }
                else
                {
                    Console.WriteLine("Entrada inválida. Debe ser un número entero mayor o igual a 1.\n");
                }
            }

        }

        static int obteneredad()
        {
            int edad;

            while (true)
            {
                Console.Write("Edad: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out edad) && edad >= 0)
                {
                    return edad;
                }
                else
                {
                    Console.WriteLine("Edad inválida. Ingrese un numero entero valido.\n");
                }
            }
        }

        static void mostraresultados(string[] nombres, int[] edades)
        {
            Console.WriteLine("\n=============================");
            Console.WriteLine("\nLista general:");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"{nombres[i]} - {edades[i]} años");
            }

            Console.WriteLine("\n Mayores de edad:");
            for (int i = 0; i < nombres.Length; i++)
            {
                if (edades[i] >= 18)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }

            Console.WriteLine("\n Menores de edad:");
            for (int i = 0; i < nombres.Length; i++)
            {
                if (edades[i] < 18)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }

            Console.WriteLine("\nPrograma finalizado.");
        }
    }
}