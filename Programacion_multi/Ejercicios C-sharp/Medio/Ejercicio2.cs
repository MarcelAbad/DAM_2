using System; // Da acceso a Console y Math
using System.Collections.Generic; // Da acceso a List<T>

interface IHabilidad // Contrato que debe cumplir toda habilidad
{
    string Nombre { get; } // Toda habilidad tiene un nombre de solo lectura
    int Coste { get; } // Y un coste de energía
    void Aplicar(Personaje usuario, Personaje objetivo); // Y un efecto sobre un objetivo
}

class Personaje // Un personaje que tiene habilidades (composición)
{
    public string Nombre { get; } // Nombre fijo
    public int Vida { get; private set; } // Solo la propia clase cambia la vida
    public int VidaMax { get; } // Tope de vida, fijo
    public int Energia { get; private set; } // Solo la propia clase gasta energía

    private readonly List<IHabilidad> habilidades = new List<IHabilidad>(); // Habilidades aprendidas; la lista no se sustituye

    public Personaje(string nombre, int vida, int vidaMax, int energia) // Constructor
    {
        Nombre = nombre; // Guarda el nombre
        Vida = vida; // Guarda la vida actual
        VidaMax = vidaMax; // Guarda la vida máxima
        Energia = energia; // Guarda la energía
    }

    public void Aprender(IHabilidad h) // Acepta cualquier clase que implemente IHabilidad
    {
        habilidades.Add(h); // La añade al final de la lista
    }

    public void Curar(int cantidad) // Recupera vida
    {
        Vida = Math.Min(VidaMax, Vida + cantidad); // Min impide pasar del máximo
    }

    public void RecibirDano(int dano) // Pierde vida
    {
        Vida = Math.Max(0, Vida - dano); // Max impide bajar de 0
    }

    public void Usar(int indice, Personaje objetivo) // Usa la habilidad de esa posición
    {
        if (indice < 0 || indice >= habilidades.Count) // ¿El índice está fuera de la lista?
        {
            Console.WriteLine($"{Nombre} no tiene la habilidad {indice}"); // Avisa del error
            return; // Sale sin hacer nada más
        }

        IHabilidad h = habilidades[indice]; // Recoge la habilidad elegida
        if (Energia < h.Coste) // ¿Falta energía?
        {
            Console.WriteLine($"{Nombre} no tiene energia para {h.Nombre} ({Energia}/{h.Coste})"); // Muestra energía y coste
            return; // Sale sin gastar nada
        }

        Energia -= h.Coste; // Paga el coste
        h.Aplicar(this, objetivo); // this es el usuario; cada habilidad hace su efecto
        Console.WriteLine($"{Nombre} usa {h.Nombre} sobre {objetivo.Nombre}: {objetivo.Nombre} {objetivo.Vida}/{objetivo.VidaMax} PV"); // Muestra el resultado
    }

    public override string ToString() // Texto que sale al imprimir el personaje
    {
        return $"{Nombre} {Vida}/{VidaMax} PV, energia {Energia}"; // Nombre, vida y energía
    }
}

class MelodiaSanadora : IHabilidad // Habilidad de curación que cumple el contrato
{
    public string Nombre // Nombre exigido por la interfaz
    {
        get { return "Melodia sanadora"; } // Siempre devuelve este texto
    }

    public int Coste // Coste exigido por la interfaz
    {
        get { return 30; } // Cuesta 30 de energía
    }

    public void Aplicar(Personaje usuario, Personaje objetivo) // Efecto de la habilidad
    {
        objetivo.Curar(50); // Cura 50 al objetivo
    }
}

class Llamarada : IHabilidad // Habilidad de ataque
{
    public string Nombre // Nombre de la habilidad
    {
        get { return "Llamarada"; } // Devuelve su nombre
    }

    public int Coste // Coste de la habilidad
    {
        get { return 0; } // Es gratis
    }

    public void Aplicar(Personaje usuario, Personaje objetivo) // Efecto de la habilidad
    {
        objetivo.RecibirDano(40); // Hace 40 de daño
    }
}

class Program // Clase del programa principal
{
    static void Main() // Aquí empieza la ejecución
    {
        Personaje barbara = new Personaje("Barbara", 80, 80, 60); // Vida 80/80, energía 60
        Personaje diluc = new Personaje("Diluc", 40, 120, 0); // Vida 40/120, energía 0

        barbara.Aprender(new MelodiaSanadora()); // Barbara aprende a curar (posición 0)
        diluc.Aprender(new Llamarada()); // Diluc aprende a atacar (posición 0)

        barbara.Usar(0, diluc); // Cura a Diluc: 40 -> 90, energía 30
        barbara.Usar(0, diluc); // Cura otra vez: se queda en 120, energía 0
        barbara.Usar(0, diluc); // Falla: no le queda energía
        barbara.Usar(3, diluc); // Falla: no existe la posición 3
        diluc.Usar(0, barbara); // Ataca a Barbara: 80 -> 40

        Console.WriteLine(barbara); // Llama a ToString() automáticamente
        Console.WriteLine(diluc); // Estado final de Diluc
    }
}
