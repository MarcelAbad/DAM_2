using System; // Da acceso a Console, Exception y Action
using System.Collections.Generic; // Da acceso a List<T> y KeyNotFoundException

interface IItem // Contrato de todo objeto que se puede guardar
{
    string Nombre { get; } // Debe tener nombre
    int Peso { get; } // Y peso
}

class Herramienta : IItem // Un tipo de objeto
{
    public string Nombre { get; } // Nombre de solo lectura
    public int Peso { get; } // Peso de solo lectura

    public Herramienta(string nombre, int peso) // Constructor
    {
        Nombre = nombre; // Guarda el nombre
        Peso = peso; // Guarda el peso
    }
}

class Pocion : IItem // Otro tipo de objeto
{
    public string Nombre { get; } // Nombre de solo lectura
    public int Peso { get; } // Peso de solo lectura

    public Pocion(string nombre, int peso) // Constructor
    {
        Nombre = nombre; // Guarda el nombre
        Peso = peso; // Guarda el peso
    }
}

class CofreLlenoException : Exception // Excepción propia: hereda de Exception
{
    public CofreLlenoException(string mensaje) : base(mensaje) { } // Pasa el mensaje a Exception
}

class Cofre<T> where T : class, IItem // Genérica: T debe ser una clase que implemente IItem
{
    private readonly List<T> items = new List<T>(); // Contenido del cofre
    private readonly int pesoMax; // Capacidad máxima

    public Cofre(int pesoMax) // Constructor
    {
        this.pesoMax = pesoMax; // Guarda la capacidad
    }

    public int PesoMax // Permite consultar la capacidad
    {
        get { return pesoMax; } // Sin set: no se puede cambiar
    }

    public int PesoTotal // Peso que hay dentro, calculado cada vez
    {
        get // Código que se ejecuta al leer la propiedad
        {
            int suma = 0; // Acumulador
            foreach (T item in items) // Recorre los objetos
            {
                suma += item.Peso; // Suma cada peso (existe gracias a IItem)
            }
            return suma; // Devuelve el total
        }
    }

    public void Agregar(T item) // Mete un objeto en el cofre
    {
        if (item == null) // ¿No hay objeto? (se puede comparar porque T es class)
        {
            throw new ArgumentNullException("item"); // Lanza el error de argumento nulo
        }

        int libre = pesoMax - PesoTotal; // Espacio que queda
        if (item.Peso > libre) // ¿No cabe?
        {
            throw new CofreLlenoException($"{item.Nombre} pesa {item.Peso} y solo quedan {libre}"); // Lanza la excepción propia
        }

        items.Add(item); // Si pasa las comprobaciones, lo guarda
    }

    public T Obtener(string nombre) // Busca un objeto por su nombre
    {
        foreach (T item in items) // Recorre los objetos
        {
            if (item.Nombre == nombre) // ¿Es el que se busca?
            {
                return item; // Devuelve el primero que coincida
            }
        }
        throw new KeyNotFoundException("No existe: " + nombre); // No estaba: lanza el error
    }
}

class Program // Clase del programa principal
{
    static void Intentar(string etiqueta, Action accion) // Action es un método sin parámetros ni resultado
    {
        try // Zona vigilada por si hay errores
        {
            accion(); // Ejecuta lo que se le haya pasado
            Console.WriteLine($"{etiqueta}: ok"); // Solo llega aquí si no hubo error
        }
        catch (CofreLlenoException e) // Captura el cofre lleno
        {
            Console.WriteLine($"{etiqueta}: LLENO - {e.Message}"); // Muestra el mensaje
        }
        catch (KeyNotFoundException e) // Captura la búsqueda fallida
        {
            Console.WriteLine($"{etiqueta}: NO ENCONTRADO - {e.Message}"); // Muestra el mensaje
        }
        catch (Exception e) // Cualquier otro error; va el último por ser el más general
        {
            Console.WriteLine($"{etiqueta}: ERROR {e.GetType().Name}"); // Muestra el tipo de excepción
        }
        finally // Se ejecuta siempre, haya error o no
        {
            Console.WriteLine($"  [fin de {etiqueta}]"); // Marca el final del intento
        }
    }

    static void Main() // Aquí empieza la ejecución
    {
        var herramientas = new Cofre<Herramienta>(15); // Cofre de herramientas, capacidad 15
        var pociones = new Cofre<Pocion>(6); // Cofre de pociones, capacidad 6

        Intentar("Agregar Pico", () => herramientas.Agregar(new Herramienta("Pico", 6))); // Cabe: peso 6
        Intentar("Agregar Pala", () => herramientas.Agregar(new Herramienta("Pala", 4))); // Cabe: peso 10
        Intentar("Agregar Hacha", () => herramientas.Agregar(new Herramienta("Hacha", 7))); // No cabe: solo quedan 5
        Intentar("Agregar nulo", () => herramientas.Agregar(null)); // Provoca ArgumentNullException
        Intentar("Buscar Azada", () => herramientas.Obtener("Azada")); // No existe
        Intentar("Buscar Pala", () => herramientas.Obtener("Pala")); // Existe
        Intentar("Agregar Fuerza", () => pociones.Agregar(new Pocion("Fuerza", 3))); // Cabe: peso 3
        Intentar("Agregar Rapidez", () => pociones.Agregar(new Pocion("Rapidez", 3))); // Cabe justo: peso 6

        Console.WriteLine($"Peso herramientas: {herramientas.PesoTotal}/{herramientas.PesoMax}"); // Resumen de herramientas
        Console.WriteLine($"Peso pociones: {pociones.PesoTotal}/{pociones.PesoMax}"); // Resumen de pociones
    }
}
