using System;

class Program
{
    // El campo va de -2 a 2 en los dos ejes
    const int Limite = 2;

    // ref: el método modifica las variables x e y de quien lo llama
    static void Mover(char orden, ref int x, ref int y)
    {
        int nx = x, ny = y; // posición a la que se quiere ir

        switch (orden)
        {
            case 'N':
                ny++;
                break;
            case 'S':
                ny--;
                break;
            case 'E':
                nx++;
                break;
            case 'W':
                nx--;
                break;
            default:
                Console.WriteLine($"{orden} -> comando invalido");
                return;
        }

        if (Math.Abs(nx) > Limite || Math.Abs(ny) > Limite)
        {
            Console.WriteLine($"{orden} -> bloqueado en ({x},{y})");
            return;
        }

        x = nx;
        y = ny;
        Console.WriteLine($"{orden} -> ({x},{y})");
    }

    // Distancia contando casillas en horizontal más casillas en vertical
    static int Manhattan(int x1, int y1, int x2, int y2)
    {
        return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    }

    static void Main()
    {
        int x = 0, y = 0;
        string ordenes = "EEENNNWWWWWSQ";

        foreach (char o in ordenes)
        {
            Mover(o, ref x, ref y);
        }

        Console.WriteLine($"Posicion final: ({x},{y})");
        Console.WriteLine($"Distancia Manhattan a (2,-2): {Manhattan(x, y, 2, -2)}");
    }
}
