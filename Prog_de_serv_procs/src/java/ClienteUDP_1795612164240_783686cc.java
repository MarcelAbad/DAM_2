import java.net.*;

public class ClienteUDP {

  public static void main(String[] args) throws Exception {
  
    DatagramSocket socket = new DatagramSocket(); // puerto efímero
    byte[] datos = "hola servidor".getBytes(); // se convierte el mensaje a bytes
    
    DatagramPacket envio = new DatagramPacket(datos, datos.length, InetAddress.getByName("localhost"), 3500); // se crea el datagrama a enviar y se 
        												      // especifica el servidor y el puerto 
    socket.send(envio); // envía el mensaje al cliente							      // a enviar. El getByName convierte el 
													      // el nombre de máquina o dominio a ip	
    byte[] buffer = new byte[1024]; // array de bytes para guardar los datagramas recibidos
    
    DatagramPacket recibo = new DatagramPacket(buffer, buffer.length); // se crea el datagrama donde se guardará la respuesta del servidor 
    socket.receive(recibo);  // espera la respuesta
    
    System.out.println("Respuesta: " + new String(recibo.getData(), 0, recibo.getLength())); // se convierte a String la respuesta del servidor
    socket.close(); // cierra el socket							     // parámetro 1: devuelve el array de bytes donde  
  }											     // estan los datos recibidos, parámetro 2: posición
}											     // del array desde donde se empieza a construir el 
											     // string, parámetro 3: es la longitud del mensaje recibido
