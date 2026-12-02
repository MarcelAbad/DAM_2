using System;

class Program
{
    // Daño que queda después de que la armadura absorba su porcentaje.
    static int Mitigar(int dano, int armaduraPct)
    {
        return dano - dano * armaduraPct / 100;
    }

    // Resta daño a la vida sin dejar que baje de 0.
    static int Restar(int vida, int dano)
    {
        return Math.Max(0, vida - dano);
    }

    static void Main()
    {
        string heroe = "Reinhardt", enemigo = "Reaper";
        int vidaHeroe = 110, vidaEnemigo = 80;
        int armadura = 30; // solo protege a Reinhardt

        int[] golpesHeroe = { 20, 0, 30, 25, 40 };   // 0 = falla
        int[] golpesEnemigo = { 20, 50, 33, 45, 60 }; // antes de la armadura

        for (int i = 0; i < golpesHeroe.Length; i++)
        {
            int turno = i + 1;

            // 1. Reinhardt golpea primero
            vidaEnemigo = Restar(vidaEnemigo, golpesHeroe[i]);

            // 2. Texto de la acción y primera parte de la línea
            string accion = golpesHeroe[i] == 0 ? "falla" : $"golpea {golpesHeroe[i]}";
            string linea = $"Turno {turno}: {heroe} {accion} -> {enemigo} {vidaEnemigo} PV";

            // 3. Si el enemigo cae, ya no contraataca
            if (vidaEnemigo == 0)
            {
                Console.WriteLine(linea);
                Console.WriteLine($"{enemigo} ha caido en el turno {turno}");
                break;
            }

            // 4. Contraataque, reducido por la armadura
            int dano = Mitigar(golpesEnemigo[i], armadura);
            vidaHeroe = Restar(vidaHeroe, dano);
            Console.WriteLine($"{linea} | {enemigo} golpea {dano} -> {heroe} {vidaHeroe} PV");

            // 5. Si el héroe cae, se acaba el combate
            if (vidaHeroe == 0)
            {
                Console.WriteLine($"{heroe} ha caido en el turno {turno}");
                break;
            }
        }
    }
}
