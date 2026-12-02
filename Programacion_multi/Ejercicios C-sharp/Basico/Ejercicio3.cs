using System;
using System.Collections.Generic;

class Mochila
{
    // Clave = nombre del objeto, valor = cantidad. Siempre ordenado por nombre.
    private readonly SortedDictionary<string, int> objetos =
        new SortedDictionary<string, int>(StringComparer.Ordinal);

    private const int Capacidad = 10;

    public int Total()
    {
        int suma = 0;
        foreach (int cantidad in objetos.Values)
        {
            suma += cantidad;
        }
        return suma;
    }

    public bool Agregar(string nombre, int cantidad)
    {
        int libre = Capacidad - Total();
        if (cantidad > libre)
        {
            Console.WriteLine($"No cabe: {nombre} x{cantidad} (libre {libre})");
            return false;
        }

        // Si el objeto no existe, "actual" se queda en 0
        objetos.TryGetValue(nombre, out int actual);
        objetos[nombre] = actual + cantidad;
        Console.WriteLine($"+ {nombre} x{cantidad} (total {Total()}/{Capacidad})");
        return true;
    }

    public bool Usar(string nombre, int cantidad)
    {
        if (!objetos.TryGetValue(nombre, out int actual) || actual < cantidad)
        {
            Console.WriteLine($"No tienes: {nombre}");
            return false;
        }

        if (actual == cantidad)
        {
            objetos.Remove(nombre);
        }
        else
        {
            objetos[nombre] = actual - cantidad;
        }

        Console.WriteLine($"- {nombre} x{cantidad} (total {Total()}/{Capacidad})");
        return true;
    }

    public void Mostrar()
    {
        foreach (KeyValuePair<string, int> par in objetos)
        {
            Console.WriteLine($"{par.Key} x{par.Value}");
        }
    }
}

class Program
{
    static void Main()
    {
        Mochila mochila = new Mochila();

        mochila.Agregar("Resina", 4);
        mochila.Agregar("Mora", 3);
        mochila.Agregar("Comida", 2);
        mochila.Agregar("Resina", 2); // no cabe
        mochila.Agregar("Espada", 1);
        mochila.Usar("Mora", 3);      // se queda a 0 y se borra
        mochila.Usar("Pergamino", 1); // no existe
        mochila.Mostrar();
    }
}
