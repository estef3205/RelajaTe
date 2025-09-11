namespace RelajaTe
{
    public class Nodo
    {
        public string Cliente { get; set; }
        public string Producto { get; set; }
        public int Cantidad { get; set; }
        public Nodo? Siguiente { get; set; }

        public Nodo(string cliente, string producto, int cantidad)
        {
            Cliente = cliente;
            Producto = producto;
            Cantidad = cantidad;
            Siguiente = null;
        }
    }
}
