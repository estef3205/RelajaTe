namespace RelajaTe
{
    public class Nodo
    {
        public string Cliente;
        public string Producto;
        public Nodo Siguiente;

        public Nodo(string cliente, string producto)
        {
            Cliente = cliente;
            Producto = producto;
            Siguiente = null;
        }
    }
}
