using System;

class Nodo
{
    public int Dato;
    public Nodo Siguiente;

    public Nodo(int dato)
    {
        Dato = dato;
        Siguiente = null;
    }
}

class ListaEnlazada
{
    private Nodo cabeza;

    public ListaEnlazada()
    {
        cabeza = null;
    }

    // Insertar al final
    public void InsertarFinal(int dato)
    {
        Nodo nuevo = new Nodo(dato);

        if (cabeza == null)
        {
            cabeza = nuevo;
            return;
        }

        Nodo actual = cabeza;
        while (actual.Siguiente != null)
        {
            actual = actual.Siguiente;
        }

        actual.Siguiente = nuevo;
    }

    // Mostrar lista
    public void Mostrar()
    {
        if (cabeza == null)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        Nodo actual = cabeza;
        while (actual != null)
        {
            Console.Write(actual.Dato + " -> ");
            actual = actual.Siguiente;
        }
        Console.WriteLine("null");
    }

    // ----------------------------------
    // EJERCICIO 1: CONTAR ELEMENTOS
    // ----------------------------------
    public int ContarElementos()
    {
        int contador = 0;
        Nodo actual = cabeza;

        while (actual != null)
        {
            contador++;
            actual = actual.Siguiente;
        }

        return contador;
    }

    // ----------------------------------
    // EJERCICIO 2: INVERTIR LISTA
    // ----------------------------------
    public void Invertir()
    {
        Nodo anterior = null;
        Nodo actual = cabeza;
        Nodo siguiente = null;

        while (actual != null)
        {
            siguiente = actual.Siguiente;
            actual.Siguiente = anterior;
            anterior = actual;
            actual = siguiente;
        }

        cabeza = anterior;
    }
}

class Program
{
    static void Main(string[] args)
    {
        ListaEnlazada lista = new ListaEnlazada();
        int opcion;

        do
        {
            Console.WriteLine("\n====== LISTAS ENLAZADAS ======");
            Console.WriteLine("1. Insertar número");
            Console.WriteLine("2. Mostrar lista");
            Console.WriteLine("3. Contar elementos (Ejercicio 1)");
            Console.WriteLine("4. Invertir lista (Ejercicio 2)");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Ingrese un número válido.");
                opcion = -1;
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese un número entero: ");
                    int dato;

                    if (int.TryParse(Console.ReadLine(), out dato))
                    {
                        lista.InsertarFinal(dato);
                        Console.WriteLine("Número insertado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("Dato inválido.");
                    }
                    break;

                case 2:
                    Console.WriteLine("\nContenido de la lista:");
                    lista.Mostrar();
                    break;

                case 3:
                    int total = lista.ContarElementos();
                    Console.WriteLine("Número total de elementos: " + total);
                    break;

                case 4:
                    Console.WriteLine("\nLista antes de invertir:");
                    lista.Mostrar();

                    lista.Invertir();

                    Console.WriteLine("Lista después de invertir:");
                    lista.Mostrar();
                    break;

                case 0:
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opción incorrecta.");
                    break;
            }

        } while (opcion != 0);
    }
}
