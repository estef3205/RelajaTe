using System;
using System.Collections.Generic;

namespace RelajaTe
{
    class Program
    {
        static void Main(string[] args)
        {
            Cola pedidos = new Cola();

            // Datos hardcodeados
            List<string> clientes = new List<string>
            {
                "Supermercado Aurora",
                "Tienda El Trébol",
                "Almacén Salud Natural",
                "Distribuidor Central",
                "Mercado Santa Rosa"
            };

            List<string> productos = new List<string>
            {
                "Té de manzanilla - caja 50u",
                "Té de menta - caja 50u",
                "Té verde - caja 50u",
                "Jugo relajante frutos rojos - caja 24u",
                "Jugo relajante tropical - caja 24u"
            };

            int opcion;
            do
            {
                Console.WriteLine("\n=== Sistema de Pedidos RelajaTe ===");
                Console.WriteLine("1. Mostrar pedidos en cola");
                Console.WriteLine("2. Insertar nuevo pedido");
                Console.WriteLine("3. Eliminar pedido (FIFO)");
                Console.WriteLine("4. Ver frente de la cola");
                Console.WriteLine("5. Ver cantidad de pedidos");
                Console.WriteLine("6. Limpiar cola");
                Console.WriteLine("7. Mostrar pedidos recursivamente");
                Console.WriteLine("8. Ordenar productos (Timsort)");
                Console.WriteLine("9. Ordenar pedidos por cliente (Timsort)");
                Console.WriteLine("10. Agregar nuevo cliente");
                Console.WriteLine("11. Buscar pedido por cliente");
                Console.WriteLine("12. Eliminar pedido por cliente");
                Console.WriteLine("0. Salir");
                Console.Write("Opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("❌ Entrada inválida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        pedidos.Mostrar();
                        break;

                    case 2:
                        Console.WriteLine("\nClientes disponibles:");
                        for (int i = 0; i < clientes.Count; i++)
                            Console.WriteLine($"{i + 1}. {clientes[i]}");
                        Console.Write("Seleccione cliente: ");
                        if (!int.TryParse(Console.ReadLine(), out int cIndex) || cIndex < 1 || cIndex > clientes.Count)
                        {
                            Console.WriteLine("❌ Cliente inválido.");
                            break;
                        }

                        Console.WriteLine("\nProductos disponibles:");
                        for (int i = 0; i < productos.Count; i++)
                            Console.WriteLine($"{i + 1}. {productos[i]}");
                        Console.Write("Seleccione producto: ");
                        if (!int.TryParse(Console.ReadLine(), out int pIndex) || pIndex < 1 || pIndex > productos.Count)
                        {
                            Console.WriteLine("❌ Producto inválido.");
                            break;
                        }

                        Console.Write("Ingrese la cantidad de cajas: ");
                        if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
                        {
                            Console.WriteLine("❌ Cantidad inválida.");
                            break;
                        }

                        pedidos.Enqueue(clientes[cIndex - 1], productos[pIndex - 1], cantidad);
                        Console.WriteLine("✅ Pedido agregado.");
                        break;


                    case 3:
                        Console.WriteLine("Eliminado: " + pedidos.Dequeue());
                        break;

                    case 4:
                        Nodo? frente = pedidos.Frente();
                        if (frente == null) Console.WriteLine("Cola vacía.");
                        else Console.WriteLine($"Frente → Cliente: {frente.Cliente}, Producto: {frente.Producto}");
                        break;

                    case 5:
                        Console.WriteLine($"Cantidad de pedidos: {pedidos.Count()}");
                        break;

                    case 6:
                        pedidos.Clear();
                        Console.WriteLine("Cola limpiada.");
                        break;

                    case 7:
                        Console.WriteLine("\nMostrando pedidos (recursivo):");
                        Nodo? inicio = pedidos.Frente();
                        if (inicio == null)
                            Console.WriteLine("Cola vacía.");
                        else
                            Recursividad.MostrarRecursivo(inicio);
                        break;


                    case 8:
                        Timsort.OrdenarLista(productos);
                        Console.WriteLine("\nProductos ordenados:");
                        foreach (var prod in productos) Console.WriteLine("- " + prod);
                        break;

                    case 9:
                        List<string> pedidosLista = new List<string>(pedidos.ObtenerPedidosComoArray());
                        Timsort.OrdenarLista(pedidosLista);
                        Console.WriteLine("\nPedidos ordenados por cliente:");
                        foreach (var ped in pedidosLista) Console.WriteLine("- " + ped);
                        break;

                    case 10:
                        Console.Write("Ingrese el nombre del nuevo cliente: ");
                        string nuevo_cliente = Console.ReadLine() ?? "";
                        if (!string.IsNullOrWhiteSpace(nuevo_cliente))
                        {
                            clientes.Add(nuevo_cliente);
                            Console.WriteLine($"✅ Cliente '{nuevo_cliente}' agregado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("❌ Nombre inválido, no se agregó.");
                        }
                        break;

                    case 11:
                        Console.Write("Ingrese el nombre del cliente a buscar: ");
                        string? clienteBuscar = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(clienteBuscar))
                        {
                            Nodo? encontrado = pedidos.BuscarPorCliente(clienteBuscar);
                            if (encontrado != null)
                                Console.WriteLine($"✅ Pedido encontrado → Cliente: {encontrado.Cliente}, Producto: {encontrado.Producto}, Cantidad: {encontrado.Cantidad} cajas");
                            else
                                Console.WriteLine("❌ Cliente no tiene pedidos en la cola.");
                        }
                        break;

                    case 12:
                        Console.Write("Ingrese el nombre del cliente a eliminar: ");
                        string? clienteEliminar = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(clienteEliminar))
                        {
                            bool eliminado = pedidos.EliminarPorCliente(clienteEliminar);
                            if (eliminado)
                                Console.WriteLine("✅ Pedido eliminado.");
                            else
                                Console.WriteLine("❌ Cliente no encontrado en la cola.");
                        }
                        break;
                    
                    case 0:
                        Console.WriteLine("👋 Gracias por usar nuestro sistema de pedidos RelajaTe!!!");
                        break;

                    default:
                        Console.WriteLine("❌ Opción inválida.");
                        break;
                }

            } while (opcion != 0);
        }
    }
}
