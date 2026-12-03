import java.net.*; // DatagramSocket, DatagramPacket

/**
 * EJERCICIO 2 - Servidor que recibe mensajes de varios clientes.
 * Imprime la IP y el puerto de cada datagrama junto con el mensaje.
 *
 * PREGUNTA: ¿Cómo sabe a quién responder?
 * RESPUESTA: UDP no tiene conexión, pero cada DatagramPacket recibido lleva
 * dentro la IP y el puerto de origen del emisor (los rellena el sistema
 * operativo). El servidor los lee con getAddress() y getPort() y los usa como
 * destino del datagrama de respuesta. Los tres clientes tienen la misma IP
 * (localhost) pero cada DatagramSocket tiene un puerto local distinto, y esa
 * pareja IP:puerto es lo que los distingue. El servidor no guarda ningún
 * estado: contesta a cada datagrama usando el origen de ese mismo datagrama.
 */
public class ServidorMensajes {
  public static void main(String[] args) throws Exception {
    DatagramSocket socket = new DatagramSocket(3502); // escucha en el puerto 3502
    byte[] buffer = new byte[1024];                   // buffer de recepción
    System.out.println("Servidor UDP escuchando en el puerto 3502");
    while (true) { // atiende datagramas indefinidamente
      DatagramPacket peticion = new DatagramPacket(buffer, buffer.length); // datagrama vacío para recibir
      socket.receive(peticion); // espera a que llegue un datagrama de cualquier cliente
      String msg = new String(peticion.getData(), 0, peticion.getLength()); // texto del mensaje
      // Imprime IP y puerto de origen (sacados del datagrama) y el mensaje
      System.out.println("De " + peticion.getAddress().getHostAddress() + ":" + peticion.getPort() + " -> " + msg);
      byte[] resp = ("Recibido: " + msg).getBytes(); // respuesta de confirmación, en bytes
      // La respuesta se envía a la IP y puerto que trajo el datagrama recibido: así sabe a quién contestar
      socket.send(new DatagramPacket(resp, resp.length, peticion.getAddress(), peticion.getPort()));
    }
  }
}
