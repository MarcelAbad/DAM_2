import java.net.*;       // DatagramSocket, DatagramPacket, InetAddress
import java.util.Scanner; // para leer lo que el usuario escribe por teclado

/**
 * EJERCICIO 1 - Cliente de la calculadora remota (UDP).
 * Lee operaciones por teclado, las envía al servidor y muestra la respuesta.
 */
public class ClienteCalculadora {
  public static void main(String[] args) throws Exception {
    DatagramSocket socket = new DatagramSocket(); // socket UDP; el sistema le asigna un puerto libre
    socket.setSoTimeout(3000);                    // si el servidor no responde en 3 s, receive() lanza una excepción
    InetAddress dir = InetAddress.getByName("localhost"); // dirección del servidor (esta misma máquina)
    Scanner sc = new Scanner(System.in);          // lector del teclado
    System.out.println("Operación (ej. 12x5, 20+56, 5/0). 'salir' para terminar:");
    while (sc.hasNextLine()) {                    // repite mientras haya líneas que leer
      String linea = sc.nextLine();               // lee una operación escrita por el usuario
      if (linea.equalsIgnoreCase("salir")) break; // si escribe "salir" termina el bucle
      byte[] datos = linea.getBytes();            // convierte el texto a bytes
      // Envía el datagrama al servidor: datos, longitud, IP destino y puerto destino (3501)
      socket.send(new DatagramPacket(datos, datos.length, dir, 3501));
      byte[] buf = new byte[1024];                // buffer donde se recibirá la respuesta
      DatagramPacket resp = new DatagramPacket(buf, buf.length); // datagrama vacío para la respuesta
      try {
        socket.receive(resp);                     // espera la respuesta del servidor
        // Muestra solo los bytes recibidos (getLength)
        System.out.println("= " + new String(resp.getData(), 0, resp.getLength()));
      } catch (SocketTimeoutException e) {
        // Pasaron 3 s sin respuesta (servidor apagado o datagrama perdido)
        System.out.println("Sin respuesta del servidor");
      }
    }
    socket.close(); // libera el puerto
  }
}
