using System;

namespace RelajaTe
{
    public class Recursividad
    {
        // Mostrar recursivamente la cola de pedidos
        public static void MostrarRecursivo(Nodo nodo)
        {
            if (nodo == null) return;
            Console.WriteLine($"- Cliente: {nodo.Cliente} | Producto: {nodo.Producto}");
            MostrarRecursivo(nodo.Siguiente);
        }
    }
}
