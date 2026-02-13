using System;

class Program
{
    static void Main()
    {
        int cantidadPersonas = 0;
        const int capacidad = 10;
        int opcion;

        do
        {
            Console.WriteLine("1. Entra persona");
            Console.WriteLine("2. Sale persona");
            Console.WriteLine("3. Salir");
            Console.Write("Opcion: ");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
            {
                if (cantidadPersonas < capacidad)
                {
                    cantidadPersonas++;
                }
                else
                {
                    Console.WriteLine("Elevador ocupado");
                }
            }
            else if (opcion == 2)
            {
                if (cantidadPersonas > 0)
                {
                    cantidadPersonas--;
                }
                else
                {
                    Console.WriteLine("Elevador vacio");
                }
            }

            // Mostrar estado
            if (cantidadPersonas < capacidad)
            {
                Console.WriteLine("Estado: LIBRE");
            }
            else
            {
                Console.WriteLine("Estado: OCUPADO");
            }

            Console.WriteLine("Personas: " + cantidadPersonas);

        } while (opcion != 3);
    }
}
