import java.net.*;

public class ServidorUDP {

  public static void main(String[] args) throws Exception {
  
    DatagramSocket socket = new DatagramSocket(3500); // escucha en el puerto 3500
    
    byte[] buffer = new byte[1024]; // Array donde se guardan los datagramas que van llegando 
    
    while (true) {
    
      DatagramPacket peticion = new DatagramPacket(buffer, buffer.length); // se crea el datagrama que se va a usar para recibir el siguiente datagrama
      socket.receive(peticion);       // se bloquea hasta recibir un datagrama
      String msg = new String(peticion.getData(), 0, peticion.getLength()); // convierte a String los bytes recibidos, empezando en la posición 0 del array, y 							                      tomando solo los bytes que realmente trajo el datagrama																				
      System.out.println("Recibido: " + msg); // muestra el mensaje recibido
      
      byte[] resp = msg.toUpperCase().getBytes(); // convierte a mayúsculas el mensaje recibido
      
      DatagramPacket respuesta = new DatagramPacket(resp, resp.length, peticion.getAddress(), peticion.getPort()); // se crea el datagrama para enviar
      socket.send(respuesta);  // contesta al cliente								   // la respuesta al cliente	
    }
  }
}

