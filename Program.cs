
/*
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Crear lista de productos
        List<string> productos = new List<string>() { "Leche", "Pan", "Huevos", "Arroz", "Café" };

        // Solicitar nombre del producto
        Console.Write("Ingrese el nombre del producto a buscar: ");
        string nombre = Console.ReadLine();

        // Buscar con Find
        string encontrado = productos.Find(p => p.Equals(nombre, StringComparison.OrdinalIgnoreCase));

        // Mostrar resultado
        if (encontrado != null)
        {
            Console.WriteLine($"El producto '{encontrado}' está disponible.");
        }
        else
        {
            Console.WriteLine($"El producto '{nombre}' NO está disponible.");
        }
    }
}
*/
/*

using System;
using System.Collections.Generic;

class Producto
{
    public string Nombre { get; set; }
    public double Precio { get; set; }
}

class Program
{
    static void Main()
    {
        // Crear lista de productos
        List<Producto> productos = new List<Producto>()
        {
            new Producto(){Nombre="Laptop", Precio=5500},
            new Producto(){Nombre="Mouse", Precio=80},
            new Producto(){Nombre="Teclado", Precio=150},
            new Producto(){Nombre="USB", Precio=60}
        };

        Console.WriteLine("Productos con precio mayor a Q100:");

        foreach (var p in productos)
        {
            if (p.Precio > 100)
            {
                Console.WriteLine($"{p.Nombre} - Q{p.Precio}");
            }
        }
    }
}
*/


using System;
using System.Collections.Generic;
using System.Linq;

class Estudiante
{
    public string Nombre { get; set; }
    public double Nota { get; set; }
}

class Program
{
    static void Main()
    {
        // Crear lista de estudiantes
        List<Estudiante> estudiantes = new List<Estudiante>()
        {
            new Estudiante(){Nombre="Ana", Nota=85},
            new Estudiante(){Nombre="Luis", Nota=60},
            new Estudiante(){Nombre="Pedro", Nota=72},
            new Estudiante(){Nombre="Maria", Nota=50}
        };

        Console.WriteLine("Estudiantes aprobados (nota ≥ 61):");
        foreach (var e in estudiantes)
        {
            if (e.Nota >= 61)
            {
                Console.WriteLine($"{e.Nombre} - Nota: {e.Nota}");
            }
        }

        // Calcular promedio general
        double promedio = estudiantes.Average(e => e.Nota);
        Console.WriteLine($"\nPromedio general del grupo: {promedio:F2}");
    }
}
