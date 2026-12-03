import java.net.*; // Clases de red de Java: DatagramSocket, DatagramPacket, InetAddress...

/**
 * EJERCICIO 1 - Servidor de la calculadora remota (UDP).
 * Recibe una operación en texto (por ejemplo "12x5" o "20+56"), la calcula
 * y devuelve el resultado al cliente. Si se divide por cero devuelve un
 * mensaje de error en lugar de lanzar una excepción.
 */
public class ServidorCalculadora {

  // Recibe el texto de la operación y devuelve el resultado (o un mensaje de error) como texto
  static String calcular(String op) {
    op = op.trim().replace(" ", ""); // quita espacios al principio, al final y entre medias

    int pos = -1; // posición del operador dentro del texto; -1 = todavía no encontrado
    // Empieza en i = 1 (no en 0) para que un signo '-' inicial se interprete como número negativo (-3*4)
    for (int i = 1; i < op.length(); i++) {
      char c = op.charAt(i); // carácter actual
      if ("+-xX*/".indexOf(c) >= 0) { // ¿es uno de los operadores admitidos? (x, X y * significan multiplicar)
        pos = i;                      // guarda dónde está el operador
        break;                        // ya no hace falta seguir buscando
      }
    }
    // Si no se encontró ningún operador, el formato no es válido
    if (pos < 0) return "ERROR: formato no válido. Use por ejemplo 12x5 o 20+56";

    try {
      double a = Double.parseDouble(op.substring(0, pos));  // primer operando: texto antes del operador
      double b = Double.parseDouble(op.substring(pos + 1)); // segundo operando: texto después del operador
      char o = op.charAt(pos);                              // el operador
      double r;                                             // aquí se guarda el resultado
      switch (o) {
        case '+': r = a + b; break; // suma
        case '-': r = a - b; break; // resta
        case '/':                   // división
          // CONTROL DE DIVISIÓN POR CERO: se comprueba antes de dividir y se devuelve el mensaje de error
          if (b == 0) return "ERROR: no se puede dividir por cero, operación no realizada";
          r = a / b;
          break;
        default: r = a * b;         // x, X o *: multiplicación
      }
      // Si el resultado es un número entero lo muestra sin decimales (60 en vez de 60.0)
      return (r == Math.rint(r) && Math.abs(r) < 1e15) ? String.valueOf((long) r) : String.valueOf(r);
    } catch (NumberFormatException e) {
      // Se ejecuta si lo que hay a los lados del operador no es un número (por ejemplo "a+b")
      return "ERROR: operandos no válidos";
    }
  }

  public static void main(String[] args) throws Exception {
    DatagramSocket socket = new DatagramSocket(3501); // abre el socket UDP y escucha en el puerto 3501
    byte[] buffer = new byte[1024];                   // array donde se guardan los bytes de cada datagrama recibido
    System.out.println("Calculadora UDP escuchando en el puerto 3501");
    while (true) { // bucle infinito: el servidor atiende peticiones hasta que se cierre con Ctrl+C
      DatagramPacket peticion = new DatagramPacket(buffer, buffer.length); // datagrama vacío donde se recibirá la petición
      socket.receive(peticion); // se bloquea aquí hasta que llega un datagrama
      // Convierte a String solo los bytes que realmente llegaron (getLength), no todo el buffer
      String op = new String(peticion.getData(), 0, peticion.getLength());
      String res = calcular(op);                // calcula la operación
      System.out.println(op + " -> " + res);    // muestra en la consola del servidor la operación y su resultado
      byte[] resp = res.getBytes();             // pasa el resultado a bytes para poder enviarlo
      // Responde a la IP y al puerto de origen de la petición (los trae el propio datagrama recibido)
      socket.send(new DatagramPacket(resp, resp.length, peticion.getAddress(), peticion.getPort()));
    }
  }
}
