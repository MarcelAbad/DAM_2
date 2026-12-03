import java.net.*;        // DatagramSocket, DatagramPacket, InetAddress
import java.nio.ByteBuffer; // para montar el datagrama (número de bloque + datos)
import java.nio.file.*;     // Files y Paths para leer el fichero
import java.util.Random;    // para simular la pérdida aleatoria

/**
 * EJERCICIO 3 - Emisor: divide un fichero en bloques de 1000 bytes y los envía
 * como datagramas numerados.
 * Uso: java Emisor <fichero> [probabilidadPerdida entre 0 y 1]
 *
 * Formato de cada datagrama: [4 bytes: nº de bloque][4 bytes: total de bloques][hasta 1000 bytes de datos]
 *
 * OBSERVACIÓN SOBRE LA PÉRDIDA DE PAQUETES:
 * - Sin pérdida, el fichero reconstruido es idéntico al original.
 * - Con pérdida aleatoria (p. ej. 0.2) algunos bloques no llegan. Gracias a la
 *   numeración el receptor detecta cuáles faltan, pero UDP no confirma ni
 *   reenvía, así que el fichero reconstruido queda incompleto (le faltan
 *   trozos). Para evitarlo habría que añadir confirmaciones (ACK) y
 *   retransmisión en la aplicación, es decir, hacer lo que ya hace TCP.
 * - La numeración sirve además para reordenar si los datagramas llegan desordenados.
 */
public class Emisor {
  static final int BLOQUE = 1000; // tamaño de cada bloque de datos en bytes

  public static void main(String[] args) throws Exception {
    byte[] fichero = Files.readAllBytes(Paths.get(args[0])); // lee todo el fichero en memoria
    // Probabilidad de pérdida: segundo argumento si existe, 0 (sin pérdida) por defecto
    double pPerdida = args.length > 1 ? Double.parseDouble(args[1]) : 0;
    int total = (fichero.length + BLOQUE - 1) / BLOQUE;      // nº de bloques (división redondeada hacia arriba)
    DatagramSocket socket = new DatagramSocket();            // socket UDP del emisor
    InetAddress dir = InetAddress.getByName("localhost");    // el receptor está en esta máquina
    Random rnd = new Random();                               // generador de números aleatorios
    int enviados = 0, perdidos = 0;                          // contadores para el resumen final

    for (int i = 0; i < total; i++) { // recorre todos los bloques, i = número de bloque
      int ini = i * BLOQUE;                           // posición del fichero donde empieza este bloque
      int len = Math.min(BLOQUE, fichero.length - ini); // longitud del bloque (el último puede ser más corto)
      ByteBuffer bb = ByteBuffer.allocate(8 + len);   // 4 bytes número + 4 bytes total + datos
      bb.putInt(i).putInt(total).put(fichero, ini, len); // escribe nº de bloque, total y los datos del bloque

      if (rnd.nextDouble() < pPerdida) { // sorteo: con probabilidad pPerdida el bloque "se pierde"
        perdidos++;
        System.out.println("Bloque " + i + " PERDIDO (simulado)");
        continue;                        // no se envía y pasa al siguiente bloque
      }
      // Envía el datagrama al receptor (localhost, puerto 3503)
      socket.send(new DatagramPacket(bb.array(), bb.capacity(), dir, 3503));
      enviados++;
      Thread.sleep(1); // pequeña pausa para no desbordar el buffer del receptor
    }
    System.out.println("Total " + total + " bloques: enviados " + enviados + ", perdidos " + perdidos);
    socket.close(); // libera el puerto
  }
}
