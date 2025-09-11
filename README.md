# **INDICE**

* [1. Descripción](#1-descripción)
  * [1.1. Nodo.cs](#11-nodocs)
  * [1.2. Cola.cs](#12-colacs)
  * [1.3. Timsort.cs](#13-timsortcs)
  * [1.4. Recursividad.cs](#14-recursividadcs)
  * [1.5. Program.cs](#15-programcs)

---

# 1. Descripción

Este proyecto es un **sistema de pedidos en consola** para la empresa ficticia **RelajaTe**, que fabrica y distribuye **tés y jugos relajantes** a supermercados, tiendas y almacenes.

Se utilizan conceptos de **estructuras de datos** como:

* **Cola con Nodos** → para gestionar los pedidos.
* **Recursividad** → para mostrar los pedidos en la cola.
* **Timsort** → para ordenar productos y pedidos por cliente.

Los datos de **clientes** y **productos** están predefinidos (hardcodeados) y el usuario puede gestionar pedidos mediante un menú en consola.

---

**Estilo de nombrado:**

* Clases → **PascalCase** (`Nodo`, `Cola`, `Program`, `Timsort`, `Recursividad`)
* Métodos → **PascalCase** (`Enqueue`, `Dequeue`, `MostrarRecursivo`, `OrdenarLista`, `Clear`, `Mostrar`)
* Variables → **snake\_case** (`c_index`, `p_index`, `opcion`, `pedidos_lista`, `frente`, `aux`)

---

## 1.1. **Nodo.cs**

Representa la estructura básica de cada pedido en la cola.

* **Atributos:**

  * `Cliente` (string) → nombre del cliente.
  * `Producto` (string) → producto solicitado.
  * `Siguiente` (Nodo) → referencia al siguiente pedido en la cola.

* **Constructor:** inicializa `Cliente`, `Producto` y pone `Siguiente` en `null`.

---

## 1.2. **Cola.cs**

Implementa la cola dinámica de pedidos.

* **Atributos privados:**

  * `frente` → primer nodo.
  * `fin` → último nodo.
  * `cantidad` → número de elementos en la cola.

* **Métodos principales:**

  * `Enqueue(cliente, producto)` → agrega un pedido al final.
  * `Dequeue()` → elimina y devuelve el primer pedido.
  * `Frente()` → devuelve el primer nodo sin eliminarlo.
  * `Count()` → devuelve la cantidad de pedidos.
  * `IsEmpty()` → indica si la cola está vacía.
  * `Clear()` → limpia la cola.
  * `Mostrar()` → imprime la cola completa.
  * `ObtenerPedidosComoArray()` → devuelve la cola en forma de array (para ordenamiento).

---

## 1.3. **Timsort.cs**

Clase para ordenar listas de strings usando el algoritmo **Timsort**, que es el que internamente utiliza `.Sort()` en C#.

* **Método:**

  * `OrdenarLista(lista)` → ordena una lista de strings (productos o pedidos).

---

## 1.4. **Recursividad.cs**

Muestra la cola de pedidos utilizando recursividad.

* **Método:**

  * `MostrarRecursivo(nodo)` → recorre e imprime los pedidos desde el primer nodo hasta el último, llamándose a sí mismo.

---

## 1.5. **Program.cs**

Archivo principal que gestiona el menú interactivo en consola.

* **Clientes fijos (hardcodeados):**

  * Supermercado Aurora
  * Tienda El Trébol
  * Almacén Salud Natural
  * Distribuidor Central
  * Mercado Santa Rosa

* **Productos fijos (hardcodeados):**

  * Té de manzanilla - caja 50u
  * Té de menta - caja 50u
  * Té verde - caja 50u
  * Jugo relajante frutos rojos - caja 24u
  * Jugo relajante tropical - caja 24u

* **Menú:**

  1. Mostrar pedidos en cola
  2. Insertar nuevo pedido
  3. Eliminar pedido
  4. Ver frente de la cola
  5. Ver cantidad de pedidos
  6. Limpiar cola
  7. Mostrar pedidos recursivamente
  8. Ordenar productos (Timsort)
  9. Ordenar pedidos por cliente (Timsort)
  10. Salir

---

## Flujo del programa

1. Se cargan clientes y productos predefinidos.
2. El usuario selecciona una opción del menú.
3. Dependiendo de la opción:

   * Se agregan pedidos (`Enqueue`).
   * Se eliminan pedidos (`Dequeue`).
   * Se muestra la cola con bucle o recursividad.
   * Se ordenan productos o pedidos con **Timsort**.
   * Se consulta el frente o la cantidad de pedidos.
   * Se limpia la cola.
4. El menú se repite hasta que el usuario elija salir.

---

## Ejecución

1. Abrir la carpeta del proyecto en la terminal como se ve en la imagen.

   ![alt text](image.png)

2. Ejecutar con:
   <pre>
   dotnet run </pre>

3. Usar las opciones del menú para gestionar los pedidos y probar el proyecto.
