/**
 * EJERCICIO 2 - Lanza tres clientes a la vez (A, B y C) para no tener que
 * abrir tres terminales. Cada cliente usa su propio socket y, por tanto,
 * su propio puerto.
 */
public class TresClientes {
  public static void main(String[] args) throws Exception {
    for (String n : new String[] {"A", "B", "C"}) { // recorre los nombres de los tres clientes
      new Thread(() -> {                            // cada cliente se ejecuta en su propio hilo
        try {
          ClienteMensajes.main(new String[] {n});   // ejecuta el cliente pasándole su nombre
        } catch (Exception e) {
          e.printStackTrace();                      // muestra el error si algo falla
        }
      }).start();                                   // arranca el hilo
    }
  }
}
