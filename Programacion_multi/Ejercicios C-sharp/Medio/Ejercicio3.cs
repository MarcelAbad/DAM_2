using System; // Da acceso a Console

enum Estado { Dormido, Despierto, Carga, Embiste, Exhausto } // Lista cerrada de estados posibles

class Golem // El enemigo controlado por la máquina de estados
{
    public Estado Actual { get; private set; } = Estado.Dormido; // Estado actual; empieza dormido
    private int contador = 0; // Ticks que lleva cargando

    public void Actualizar(int distancia) // Se llama una vez por tick con la distancia al jugador
    {
        switch (Actual) // Elige las reglas según el estado actual
        {
            case Estado.Dormido: // Si está dormido
                if (distancia <= 10) // y el jugador se acerca a 10 o menos
                {
                    Actual = Estado.Despierto; // se despierta
                }
                break; // Sale del switch

            case Estado.Despierto: // Si está despierto
                if (distancia > 10) // y el jugador se aleja
                {
                    Actual = Estado.Dormido; // vuelve a dormirse
                }
                else if (distancia <= 4) // si el jugador está muy cerca
                {
                    Actual = Estado.Carga; // empieza a cargar
                    contador = 0; // con el contador a cero
                }
                break; // Sale del switch

            case Estado.Carga: // Si está cargando
                if (distancia > 4) // y el jugador escapa
                {
                    Actual = Estado.Despierto; // cancela la carga
                    contador = 0; // y pierde lo acumulado
                }
                else // si el jugador sigue cerca
                {
                    contador++; // suma un tick de carga
                    if (contador >= 3) // al tercer tick
                    {
                        Actual = Estado.Embiste; // embiste
                    }
                }
                break; // Sale del switch

            case Estado.Embiste: // Después de embestir
                Actual = Estado.Exhausto; // siempre queda agotado
                break; // Sale del switch

            case Estado.Exhausto: // Estado final
                break; // No hace nada: ya no cambia
        }
    }
}

class Program // Clase del programa principal
{
    static void Main() // Aquí empieza la ejecución
    {
        int[] distancias = { 15, 11, 9, 6, 4, 4, 7, 3, 3, 3, 2, 0, 0 }; // Una distancia por cada tick
        Golem golem = new Golem(); // Crea el gólem (dormido)

        for (int i = 0; i < distancias.Length; i++) // Recorre las 13 distancias
        {
            Estado antes = golem.Actual; // Guarda el estado previo para comparar
            golem.Actualizar(distancias[i]); // Aplica las reglas

            if (antes == golem.Actual) // Si no ha cambiado
            {
                Console.WriteLine($"t{i + 1} d={distancias[i]}: {antes}"); // imprime solo el estado (i + 1 porque i empieza en 0)
            }
            else // Si ha cambiado
            {
                Console.WriteLine($"t{i + 1} d={distancias[i]}: {antes} -> {golem.Actual}"); // imprime la transición
            }

            if (golem.Actual == Estado.Embiste) // Si ha quedado embistiendo
            {
                Console.WriteLine("  EMBESTIDA"); // lo anuncia justo debajo
            }
        }
    }
}
