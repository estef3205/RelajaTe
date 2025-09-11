using System;

namespace RelajaTe
{
    public class Cola
    {
        private Nodo? frente;
        private Nodo? fin;
        private int cantidad_elementos;

        public Cola()
        {
            frente = null;
            fin = null;
            cantidad_elementos = 0;
        }

        public void Enqueue(string cliente, string producto, int cantidad)
        {
            Nodo nuevo = new Nodo(cliente, producto, cantidad);
            if (IsEmpty())
            {
                frente = nuevo;
                fin = nuevo;
            }
            else
            {
                fin!.Siguiente = nuevo;
                fin = nuevo;
            }
            cantidad_elementos++;
        }

        public string Dequeue()
        {
            if (IsEmpty()) return "Cola vacía";

            string valor = $"Cliente: {frente!.Cliente}, Producto: {frente.Producto}, Cantidad: {frente.Cantidad} cajas";
            frente = frente.Siguiente;
            cantidad_elementos--;

            if (frente == null) fin = null;

            return valor;
        }

        public Nodo? Frente()
        {
            return frente;
        }

        public int Count()
        {
            return cantidad_elementos;
        }

        public bool IsEmpty()
        {
            return cantidad_elementos == 0;
        }

        public void Clear()
        {
            frente = null;
            fin = null;
            cantidad_elementos = 0;
        }

        public void Mostrar()
        {
            if (IsEmpty())
            {
                Console.WriteLine("No hay pedidos en la cola.");
                return;
            }

            Nodo? aux = frente;
            Console.WriteLine("\nPedidos en cola:");
            while (aux != null)
            {
                Console.WriteLine($"- Cliente: {aux.Cliente} | Producto: {aux.Producto} | Cantidad: {aux.Cantidad} cajas");
                aux = aux.Siguiente;
            }
        }

        public string[] ObtenerPedidosComoArray()
        {
            string[] pedidos = new string[cantidad_elementos];
            Nodo? aux = frente;
            int i = 0;
            while (aux != null)
            {
                pedidos[i++] = $"{aux.Cliente} - {aux.Producto} - {aux.Cantidad} cajas";
                aux = aux.Siguiente;
            }
            return pedidos;
        }

        // Buscar un pedido por cliente
        public Nodo? BuscarPorCliente(string cliente)
        {
            Nodo? aux = frente;
            while (aux != null)
            {
                if (aux.Cliente.Equals(cliente, StringComparison.OrdinalIgnoreCase))
                    return aux;
                aux = aux.Siguiente;
            }
            return null;
        }

        // Eliminar un pedido por cliente
        public bool EliminarPorCliente(string cliente)
        {
            if (IsEmpty()) return false;

            // Caso especial: el frente es el que se elimina
            if (frente!.Cliente.Equals(cliente, StringComparison.OrdinalIgnoreCase))
            {
                Dequeue();
                return true;
            }

            Nodo? actual = frente;
            Nodo? anterior = null;

            while (actual != null)
            {
                if (actual.Cliente.Equals(cliente, StringComparison.OrdinalIgnoreCase))
                {
                    if (anterior != null)
                    {
                        anterior.Siguiente = actual.Siguiente;
                        if (actual == fin) fin = anterior;
                    }
                    cantidad_elementos--;
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            return false;
        }
    }
}
