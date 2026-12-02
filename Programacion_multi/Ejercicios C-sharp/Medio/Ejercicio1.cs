using System; // Da acceso a Console y Math
using System.Collections.Generic; // Da acceso a List<T>

abstract class Pokemon // Clase base abstracta: no se puede hacer new Pokemon()
{
    public string Nombre { get; } // Nombre de solo lectura: solo se asigna en el constructor
    public int Vida { get; protected set; } // Se lee desde fuera, solo la cambian esta clase y sus hijas

    protected Pokemon(string nombre, int vida) // Constructor que solo pueden llamar las subclases
    {
        Nombre = nombre; // Guarda el nombre recibido
        Vida = vida; // Guarda la vida inicial
    }

    public bool EstaVivo // Propiedad calculada de solo lectura
    {
        get { return Vida > 0; } // Es true mientras quede vida
    }

    public abstract int Ataque(); // Sin código aquí: cada subclase está obligada a escribirlo

    public virtual void RecibirDano(int dano) // virtual: las subclases pueden cambiar este método
    {
        Vida = Math.Max(0, Vida - dano); // Resta el daño; Max impide que la vida baje de 0
    }

    public override string ToString() // Cambia el texto que sale al imprimir el objeto
    {
        return $"{Nombre} ({GetType().Name}) {Vida} PV"; // GetType().Name es la clase real (Roca, Electrico...)
    }
}

class Roca : Pokemon // Roca hereda de Pokemon
{
    private readonly int defensa; // Defensa propia de Roca, no cambia nunca

    public Roca(string nombre, int vida, int defensa) : base(nombre, vida) // base(...) llama al constructor de Pokemon
    {
        this.defensa = defensa; // this.defensa es el campo; defensa es el parámetro
    }

    public override int Ataque() // Implementa el método abstracto
    {
        return 25; // Roca siempre hace 25 de daño
    }

    public override void RecibirDano(int dano) // Sustituye la forma de recibir daño
    {
        base.RecibirDano(Math.Max(1, dano - defensa)); // Resta la defensa (mínimo 1) y usa el método del padre
    }
}

class Electrico : Pokemon // Electrico hereda de Pokemon
{
    private int carga; // Carga eléctrica; se gasta al atacar

    public Electrico(string nombre, int vida, int carga) : base(nombre, vida) // Pasa nombre y vida al padre
    {
        this.carga = carga; // Guarda la carga inicial
    }

    public override int Ataque() // Su ataque depende de la carga
    {
        if (carga >= 10) // ¿Tiene carga suficiente?
        {
            carga -= 10; // Gasta 10 de carga
            return 40; // Ataque fuerte
        }
        return 4; // Sin carga: ataque débil y la carga no cambia
    }
}

sealed class Salvaje : Pokemon // sealed: nadie puede heredar de Salvaje
{
    public Salvaje(string nombre, int vida) : base(nombre, vida) { } // Solo pasa los datos al padre

    public override int Ataque() // Implementa el ataque
    {
        return 14; // Siempre hace 14 de daño
    }
}

class Program // Clase que contiene el programa principal
{
    static void Main() // Punto de entrada: aquí empieza la ejecución
    {
        var equipo = new List<Pokemon> // Lista que admite cualquier subclase de Pokemon
        {
            new Roca("Onix", 120, 6), // Primer miembro: vida 120, defensa 6
            new Electrico("Pikachu", 60, 25) // Segundo miembro: vida 60, carga 25
        };
        Pokemon salvaje = new Salvaje("Snorlax", 160); // El enemigo, con 160 de vida

        for (int ronda = 1; ronda <= 10; ronda++) // Como máximo 10 rondas
        {
            foreach (Pokemon p in equipo) // Cada miembro del equipo ataca, en orden
            {
                int golpe = p.Ataque(); // Polimorfismo: se ejecuta el Ataque de su clase real
                salvaje.RecibirDano(golpe); // El salvaje pierde vida
                Console.WriteLine($"R{ronda} {p.Nombre} ataca {golpe} -> {salvaje.Nombre} {salvaje.Vida} PV"); // Muestra el ataque

                if (!salvaje.EstaVivo) // ¿Ha caído el salvaje?
                {
                    Console.WriteLine($"{salvaje.Nombre} ha muerto en la ronda {ronda}"); // Anuncia la ronda
                    Console.WriteLine("Supervivientes:"); // Cabecera de la lista
                    foreach (Pokemon s in equipo) // Recorre el equipo
                    {
                        if (s.EstaVivo) // Solo los que siguen vivos
                        {
                            Console.WriteLine("  " + s); // Al concatenar se llama a ToString()
                        }
                    }
                    return; // Termina el programa
                }
            }

            Pokemon objetivo = equipo.Find(p => p.EstaVivo); // La lambda busca el primer miembro vivo
            if (objetivo == null) // Find devuelve null si no encuentra ninguno
            {
                Console.WriteLine("Los pokemon han caido"); // El equipo ha perdido
                return; // Termina el programa
            }

            int ataque = salvaje.Ataque(); // El salvaje calcula su golpe
            objetivo.RecibirDano(ataque); // El objetivo lo recibe (Roca aplica su defensa)
            Console.WriteLine($"R{ronda} {salvaje.Nombre} ataca {ataque} -> {objetivo.Nombre} {objetivo.Vida} PV"); // Muestra el contraataque
        }
    }
}
