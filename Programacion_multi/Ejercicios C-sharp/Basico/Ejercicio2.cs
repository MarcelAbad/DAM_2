using System;
using System.Collections.Generic;

class Entrenador
{
    public string Nombre { get; }
    public int Victorias { get; }
    public int Empates { get; }
    public int Puntos { get { return Victorias * 3 + Empates; } }

public Entrenador(string nombre, int victorias, int empates)
    {
        Nombre = nombre;
        Victorias = victorias;
        Empates = empates;
    }
}

class Program
{
    static void Mostrar (List <Entrenador> entrenadores)
    {
        if (entrenadores.Count==0)
        {
            Console.WriteLine("Sin entrenadores");
            return;
        }

        entrenadores.Sort((a,b) =>
        {
            int resultado = b.Puntos.CompareTo(a.Puntos);
            if (resultado != 0)
            {
                return resultado;
            }
            return string.CompareOrdinal(a.Nombre, b.Nombre);
        });

        int posicion = 1;
        int totalVictorias = 0;

        foreach (Entrenador entrenador in entrenadores)
        {
            Console.WriteLine($"{posicion}. {entrenador.Nombre} - {entrenador.Puntos} pts ({entrenador.Victorias} V, {entrenador.Empates} E)");
            totalVictorias += entrenador.Victorias;
            posicion++;
        }

        Console.WriteLine($"Victorias totales: {totalVictorias}");
    }

    static void Main()
    {
        List<Entrenador> entrenadores = new List<Entrenador>
        {
            new Entrenador("Ash", 4, 1),
            new Entrenador("Misty", 3, 4),
            new Entrenador("Brock", 2, 2),
            new Entrenador("Gary", 5, 0),
            new Entrenador("Serena", 0, 3)
        };

        Mostrar(entrenadores);
        Mostrar(new List<Entrenador>()); 
    }
}
