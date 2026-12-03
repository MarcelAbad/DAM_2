import java.io.*;         // OutputStream
import java.net.*;        // DatagramSocket, DatagramPacket, SocketTimeoutException
import java.nio.ByteBuffer; // para leer el número de bloque y los datos del datagrama
import java.nio.file.*;     // Files y Paths para escribir el fichero
import java.util.*;         // Map, TreeMap, List, ArrayList

/**
 * EJERCICIO 3 - Receptor: recibe los bloques numerados, los ordena por su
 * número y reconstruye el fichero. Indica qué bloques faltan si hubo pérdidas.
 * Uso: java Receptor <ficheroSalida>   (arrancarlo ANTES que el emisor)
 * Termina solo cuando pasan 3 segundos sin recibir nada.
 */
public class Receptor {
  public static void main(String[] args) throws Exception {
    DatagramSocket socket = new DatagramSocket(3503); // escucha en el puerto 3503
    socket.setSoTimeout(3000);                        // 3 s sin datagramas = fin de la transmisión
    // TreeMap: guarda los bloques ordenados automáticamente por número de bloque (clave)
    Map<Integer, byte[]> bloques = new TreeMap<>();
    int total = -1;                                   // nº total de bloques (lo indica cada datagrama)
    byte[] buf = new byte[1008];                      // buffer: 8 bytes de cabecera + 1000 de datos
    System.out.println("Receptor esperando en el puerto 3503...");
    try {
      while (true) { // recibe datagramas hasta que salte el timeout
        DatagramPacket p = new DatagramPacket(buf, buf.length); // datagrama vacío para recibir
        socket.receive(p);                            // espera un datagrama
        // IMPORTANTE: se usa getLength() (bytes realmente recibidos) y NO getData().length (siempre 1008).
        // Si no, el último bloque, que es más corto, se rellenaría con basura.
        ByteBuffer bb = ByteBuffer.wrap(p.getData(), 0, p.getLength());
        int num = bb.getInt();                        // primeros 4 bytes: número de bloque
        total = bb.getInt();                          // siguientes 4 bytes: total de bloques
        byte[] datos = new byte[p.getLength() - 8];   // el resto son los datos del bloque
        bb.get(datos);                                // copia los datos
        bloques.put(num, datos);                      // guarda el bloque en su posición según el número
      }
    } catch (SocketTimeoutException e) {
      // Pasaron 3 s sin recibir nada: se da por terminada la transmisión
    }
    socket.close();

    // Busca qué bloques faltan comparando con la lista 0..total-1
    List<Integer> faltan = new ArrayList<>();
    for (int i = 0; i < total; i++) if (!bloques.containsKey(i)) faltan.add(i);

    // Escribe el fichero reconstruido con los bloques en orden de número
    try (OutputStream out = Files.newOutputStream(Paths.get(args[0]))) {
      for (byte[] b : bloques.values()) out.write(b); // values() de un TreeMap sale ordenado por clave
    }
    System.out.println("Recibidos " + bloques.size() + " de " + total + " bloques. Faltan: " + faltan);
    System.out.println(faltan.isEmpty()
        ? "Fichero completo."
        : "Fichero INCOMPLETO: UDP no reenvía los bloques perdidos.");
  }
}
