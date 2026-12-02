using System;

class Program
{
    // Cuenta cuántas celdas del mapa valen c.
    static int Contar(char[][] m, char c)
    {
        int n = 0;
        foreach (char[] fila in m)
        {
            foreach (char celda in fila)
            {
                if (celda == c)
                {
                    n++;
                }
            }
        }
        return n;
    }

    // x = columna, y = fila. Devuelve '?' fuera del mapa.
    static char Leer(char[][] m, int x, int y)
    {
        if (y < 0 || y >= m.Length || x < 0 || x >= m[y].Length)
        {
            return '?';
        }
        return m[y][x];
    }

    static void Main()
    {
        string[] filas = { "#O...T#", "..#.O..", "T...#.O", "#.O...#", "..T.O.#" };

        // Cada texto se convierte en un array de letras que sí se puede modificar
        char[][] mapa = new char[filas.Length][];
        for (int y = 0; y < filas.Length; y++)
        {
            mapa[y] = filas[y].ToCharArray();
        }

        Console.WriteLine($"Oro: {Contar(mapa, 'O')}");
        Console.WriteLine($"Trampas: {Contar(mapa, 'T')}");

        for (int y = 0; y < mapa.Length; y++)
        {
            for (int x = 0; x < mapa[y].Length; x++)
            {
                if (mapa[y][x] == 'O')
                {
                    Console.WriteLine($"Oro en ({x},{y})");
                }
            }
        }

        Console.WriteLine($"(6,2) = {Leer(mapa, 6, 2)}");
        Console.WriteLine($"(5,0) = {Leer(mapa, 5, 0)}");
        Console.WriteLine($"(7,1) = {Leer(mapa, 7, 1)}");
        Console.WriteLine($"(3,-1) = {Leer(mapa, 3, -1)}");

        // Recoger el oro
        for (int y = 0; y < mapa.Length; y++)
        {
            for (int x = 0; x < mapa[y].Length; x++)
            {
                if (mapa[y][x] == 'O')
                {
                    mapa[y][x] = '.';
                }
            }
        }

        foreach (char[] fila in mapa)
        {
            Console.WriteLine(new string(fila));
        }
        Console.WriteLine($"Oro restante: {Contar(mapa, 'O')}");
    }
}
