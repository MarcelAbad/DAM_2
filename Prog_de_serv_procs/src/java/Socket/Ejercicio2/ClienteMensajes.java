import java.net.*; // DatagramSocket, DatagramPacket, InetAddress

/**
 * EJERCICIO 2 - Cliente que envía un mensaje al servidor y muestra la respuesta.
 * Uso: java ClienteMensajes <nombre>
 * Se puede ejecutar 3 veces con nombres distintos, o usar TresClientes.
 */
public class ClienteMensajes {
  public static void main(String[] args) throws Exception {
    String nombre = args.length > 0 ? args[0] : "Cliente"; // nombre del cliente (primer argumento) o "Cliente" por defecto
    DatagramSocket socket = new DatagramSocket(); // el sistema operativo asigna a cada cliente un puerto local distinto
    socket.setSoTimeout(3000);                    // espera máxima de 3 s por la respuesta
    byte[] datos = ("Hola desde " + nombre).getBytes(); // mensaje a enviar, en bytes
    // Envía el mensaje al servidor (localhost, puerto 3502)
    socket.send(new DatagramPacket(datos, datos.length, InetAddress.getByName("localhost"), 3502));
    byte[] buf = new byte[1024];                  // buffer para la respuesta
    DatagramPacket resp = new DatagramPacket(buf, buf.length); // datagrama vacío para recibirla
    socket.receive(resp);                         // espera la respuesta del servidor
    // Muestra el nombre, el puerto local de este cliente y la respuesta recibida
    System.out.println(nombre + " (puerto local " + socket.getLocalPort() + ") recibió: "
        + new String(resp.getData(), 0, resp.getLength()));
    socket.close();                               // libera el puerto
  }
}
