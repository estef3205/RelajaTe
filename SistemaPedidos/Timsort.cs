using System;
using System.Collections.Generic;

namespace RELAJATE
{
    public class Timsort
    {
        // Ordenar lista de strings (productos, clientes, pedidos, etc.)
        public static void OrdenarLista(List<string> lista)
        {
            lista.Sort(); // En .NET -> usa Timsort internamente
        }
    }
}