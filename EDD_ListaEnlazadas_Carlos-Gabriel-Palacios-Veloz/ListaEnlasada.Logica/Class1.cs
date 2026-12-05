using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ListaEnlasada.Logica.Class1;

namespace ListaEnlasada.Logica
{
    public class Class1
    {
        public class Nodo
        {
            public int Dato { get; set; }
            public Nodo Siguiente { get; set; }

            public Nodo(int dato)
            {
                Dato = dato;
                Siguiente = null;
            }
        }
    }

    public class MiListaEnlazada
    {
        // Campos
        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;

        // Constructor
        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        // Propiedades
        public bool EstaVacia => _cantidad == 0;

        public int Cantidad => _cantidad;

        // Método llenar
        public void Llenar()
        {
            Llenar(1, 100);
        }

        // Método llenar con parámetros
        public void Llenar(int minimo, int maximo)
        {
            Random random = new Random();

            for (int i = 0; i < 100; i++)
            {
                Agregar(random.Next(minimo, maximo));
            }
        }

        // Método agregar
        public void Agregar(int numero)
        {
            Nodo nuevo = new Nodo(numero);

            if (EstaVacia)
            {
                _inicio = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
            }

            _fin = nuevo;
            _cantidad++;
        }

        // Método insertar
        public void Insertar(int numero, int posicion)
        {
            if (posicion < 0 || posicion > _cantidad)
                throw new Exception("Posición inválida");

            Nodo nuevo = new Nodo(numero);

            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;

                if (EstaVacia)
                    _fin = nuevo;
            }
            else
            {
                Nodo actual = _inicio;

                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente;
                }

                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;

                if (nuevo.Siguiente == null)
                    _fin = nuevo;
            }

            _cantidad++;
        }

        // Método eliminar
        public void Eliminar(int posicion)
        {
            if (EstaVacia)
                throw new Exception("La lista está vacía");

            if (posicion < 0 || posicion >= _cantidad)
                throw new Exception("Posición inválida");

            if (posicion == 0)
            {
                _inicio = _inicio.Siguiente;

                if (_inicio == null)
                    _fin = null;
            }
            else
            {
                Nodo actual = _inicio;

                for (int i = 0; i < posicion - 1; i++)
                {
                    actual = actual.Siguiente;
                }

                actual.Siguiente = actual.Siguiente.Siguiente;

                if (actual.Siguiente == null)
                    _fin = actual;
            }

            _cantidad--;
        }

        // Método ToString
        public override string ToString()
        {
            if (EstaVacia)
                return "La lista está vacía";

            string salida = "";
            Nodo actual = _inicio;
            int contador = 0;

            while (actual != null)
            {
                salida += actual.Dato + "\t";
                actual = actual.Siguiente;

                contador++;

                if (contador % 10 == 0)
                    salida += "\n";
            }

            return salida;
        }
    }
}
