using System;
using System.Collections.Generic;

class Persona
{
    public string Nombre { get; set; }
    public int Asiento { get; set; }
}

class Atraccion
{
    private Queue<Persona> cola = new Queue<Persona>();
    private int asientoActual = 1;
    private int maxAsientos = 30;

    public void RegistrarPersona()
    {
        if (asientoActual > maxAsientos)
        {
            Console.WriteLine("❌ No hay más asientos disponibles.");
            return;
        }

        Console.Write("Ingrese nombre: ");
        string nombre = Console.ReadLine();

        Persona p = new Persona
        {
            Nombre = nombre,
            Asiento = asientoActual
        };

        cola.Enqueue(p);

        Console.WriteLine($"✔ Asiento asignado: {asientoActual}");
        asientoActual++;
    }

    public void MostrarPersonas()
    {
        Console.WriteLine("\n--- LISTA DE PERSONAS ---");
        foreach (var p in cola)
        {
            Console.WriteLine($"{p.Nombre} → Asiento {p.Asiento}");
        }
    }

    public void ConsultarPersona()
    {
        Console.Write("Ingrese nombre a buscar: ");
        string nombre = Console.ReadLine();

        foreach (var p in cola)
        {
            if (p.Nombre.ToLower() == nombre.ToLower())
            {
                Console.WriteLine($"Encontrado: {p.Nombre} → Asiento {p.Asiento}");
                return;
            }
        }

        Console.WriteLine("Persona no encontrada.");
    }
}

class Program
{
    static void Main()
    {
        Atraccion atraccion = new Atraccion();
        int opcion;

        do
        {
            Console.WriteLine("\n===== MENÚ =====");
            Console.WriteLine("1. Registrar persona");
            Console.WriteLine("2. Mostrar personas");
            Console.WriteLine("3. Consultar persona");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    atraccion.RegistrarPersona();
                    break;
                case 2:
                    atraccion.MostrarPersonas();
                    break;
                case 3:
                    atraccion.ConsultarPersona();
                    break;
            }

        } while (opcion != 4);
    }
}