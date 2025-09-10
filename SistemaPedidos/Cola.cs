using System;

namespace RelajaTe
{
    public class Cola
    {
        private Nodo frente;
        private Nodo fin;
        private int cantidad;

        public Cola()
        {
            frente = null;
            fin = null;
            cantidad = 0;
        }

        public void Enqueue(string cliente, string producto)
        {
            Nodo nuevo = new Nodo(cliente, producto);
            if (IsEmpty())
            {
                frente = nuevo;
                fin = nuevo;
            }
            else
            {
                fin.Siguiente = nuevo;
                fin = nuevo;
            }
            cantidad++;
        }

        public string Dequeue()
        {
            if (IsEmpty()) return "Cola vacía";

            string valor = $"Cliente: {frente.Cliente}, Producto: {frente.Producto}";
            frente = frente.Siguiente;
            cantidad--;

            if (frente == null) fin = null;

            return valor;
        }

        public Nodo Frente()
        {
            return frente;
        }

        public int Count()
        {
            return cantidad;
        }

        public bool IsEmpty()
        {
            return cantidad == 0;
        }

        public void Clear()
        {
            frente = null;
            fin = null;
            cantidad = 0;
        }

        public void Mostrar()
        {
            if (IsEmpty())
            {
                Console.WriteLine("No hay pedidos en la cola.");
                return;
            }

            Nodo aux = frente;
            Console.WriteLine("\nPedidos en cola:");
            while (aux != null)
            {
                Console.WriteLine($"- Cliente: {aux.Cliente} | Producto: {aux.Producto}");
                aux = aux.Siguiente;
            }
        }

        public string[] ObtenerPedidosComoArray()
        {
            string[] pedidos = new string[cantidad];
            Nodo aux = frente;
            int i = 0;
            while (aux != null)
            {
                pedidos[i++] = $"{aux.Cliente} - {aux.Producto}";
                aux = aux.Siguiente;
            }
            return pedidos;
        }
    }
}