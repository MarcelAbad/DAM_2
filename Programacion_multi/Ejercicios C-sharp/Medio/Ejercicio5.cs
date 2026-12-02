using System; // Da acceso a Console
using System.Collections.Generic; // Da acceso a IEnumerable<T>

class Program // Clase del programa
{
    static readonly string[] cueva = // Mapa fijo: cada texto es una fila. Se lee con cueva[y][x]
    {
        "...R..", // Fila 0 (. libre, R roca, M meta)
        ".R....", // Fila 1
        "....R.", // Fila 2
        ".R....", // Fila 3
        ".....M" // Fila 4, con la meta al final
    };

    static IEnumerable<(int x, int y)> Ruta(int x, int y, string ordenes) // Iterador que entrega tuplas (x, y)
    {
        foreach (char orden in ordenes) // Recorre las letras una a una
        {
            switch (orden) // Según la letra
            {
                case 'N': y--; break; // Norte: sube una fila
                case 'S': y++; break; // Sur: baja una fila
                case 'E': x++; break; // Este: avanza una columna
                case 'O': x--; break; // Oeste: retrocede una columna
            }
            yield return (x, y); // Entrega la posición y se pausa hasta que pidan la siguiente
        }
    }

    static void Simular(string nombre, string ordenes) // Recorre una ruta comprobando colisiones
    {
        Console.WriteLine($"Ruta {nombre} ({ordenes}):"); // Cabecera de la ruta
        int pasos = 0; // Contador de pasos

        foreach ((int x, int y) in Ruta(0, 3, ordenes)) // Empieza en (0,3) y separa la tupla en x e y
        {
            pasos++; // Cuenta este paso

            if (y < 0 || y >= cueva.Length || x < 0 || x >= cueva[y].Length) // Comprueba los límites antes de leer la celda
            {
                Console.WriteLine($"  paso {pasos}: ({x},{y}) fuera del campo"); // Se ha salido
                break; // Corta la ruta
            }

            char celda = cueva[y][x]; // Lee la celda: primero fila, luego columna
            if (celda == 'R') // ¿Es una roca?
            {
                Console.WriteLine($"  paso {pasos}: ({x},{y}) choca con roca"); // Informa del choque
                break; // Corta la ruta
            }
            if (celda == 'M') // ¿Es la meta?
            {
                Console.WriteLine($"  paso {pasos}: ({x},{y}) META alcanzada"); // Ha llegado
                break; // Corta la ruta
            }
            Console.WriteLine($"  paso {pasos}: ({x},{y})"); // Celda libre: sigue
        }

        if (pasos == 0) // Si no había ninguna orden
        {
            Console.WriteLine("  sin movimiento"); // Lo indica
        }
        Console.WriteLine($"  pasos recorridos: {pasos}"); // Total de pasos
    }

    static void Main() // Aquí empieza la ejecución
    {
        Simular("A", "NEEEE"); // Acaba chocando con una roca
        Simular("B", "SEEEEE"); // Llega a la meta
        Simular("C", "NNNNN"); // Se sale del mapa; la quinta orden no llega a calcularse
        Simular("D", ""); // Ruta vacía
    }
}
