/*UNIVERSIDAD TECNOLÓGICA DE LA HUASTECA HIDALGUENSE
TSU EN TECNOLOGÍAS DE LA INFORMACIÓN Y COMUNICACIÓN ÁREA SISTEMAS INFORMÁTICOS

ALUMNO: CRISTIAN GÓMEZ GARCÍA
MATRICULA: 20160954
CUATRIMESTRE: 4°     GRUPO: "C"

MATERIA: ESTRUCTURA DE DATOS
DOCENTE: EFRÉN JUÁREZ-CASTILLO*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace pry_TDA_Arbol
{
    class CArbol
    {
        static CNodo raiz;
        internal CNodo Raiz
        {
            get { return raiz; }
            set { raiz = value; }
        }
        public CArbol()
        {
            raiz = null;
        }
        public bool Insertar(CAlumno dato)
        {
            if (raiz == null)
            {
                raiz = new CNodo(dato);
            }
            else
            {
                CNodo aux = raiz;
                bool crear = false;

                while (crear == false)
                {
                    if (dato.Matricula < aux.Dato.Matricula)
                        if (aux.Izq == null)
                        {
                            aux.Izq = new CNodo(dato);
                            crear = true;
                        }
                        else
                            aux = aux.Izq;
                    else
                        if (dato.Matricula > aux.Dato.Matricula)
                            if (aux.Der == null)
                            {
                                aux.Der = new CNodo(dato);
                                crear = true;
                            }
                            else
                                aux = aux.Der;
                        else
                            if (dato.Matricula == aux.Dato.Matricula)
                            {
                                MessageBox.Show("La Matrícula ya existe");
                                return true;
                            }
                }
            }
            return false;
        }
        public ListBox Imprime_InOrden(CNodo raiz, ListBox lista)
        {
            if (raiz != null)
            {
                Imprime_InOrden(raiz.Izq, lista);
                lista.Items.Add(raiz.Dato.Matricula);
                Imprime_InOrden(raiz.Der, lista);
            }
            return lista;
        }
        public ListBox Imprime_PreOrden(CNodo raiz, ListBox lista)
        {
            if (raiz != null)
            {
                lista.Items.Add(raiz.Dato.Matricula);
                Imprime_PreOrden(raiz.Izq, lista);
                Imprime_PreOrden(raiz.Der, lista);
            }
            return lista;
        }
        public ListBox Imprime_PosOrden(CNodo raiz, ListBox lista)
        {
            if (raiz != null)
            {
                Imprime_PosOrden(raiz.Izq, lista);
                Imprime_PosOrden(raiz.Der, lista);
                lista.Items.Add(raiz.Dato.Matricula);
            }
            return lista;
        }
        public CNodo BuscarNodo(int dato)
        {
            CNodo aux = raiz;
            while (aux != null)
            {
                if (dato == aux.Dato.Matricula)
                    return aux;
                else
                {
                    if (dato <= aux.Dato.Matricula)
                        aux = aux.Izq;
                    else
                        aux = aux.Der;
                }
            }
            return aux;
        }
        public CNodo DesMayIzq(CNodo nodo)
        {
            CNodo aux = nodo;
            if (aux.Izq != null)
            {
                aux = aux.Izq;
                while (aux.Der != null)
                {
                    aux = aux.Der;
                }
                return aux;
            }
            else
                return aux;
        }
        public bool BuscarBool(int dato)
        {
            CNodo aux = raiz;
            while (aux != null)
            {
                if (dato == aux.Dato.Matricula)
                    return true;
                else
                {
                    if (dato <= aux.Dato.Matricula)
                        aux = aux.Izq;
                    else
                        aux = aux.Der;
                }
            }
            return false;

        }
        public CNodo[] Buscar_Nodos(int dato)
        {
            CNodo[] arr = new CNodo[4];
            CNodo aux = raiz;
            CNodo aux2 = null;

            while (aux != null)
            {
                if (dato == aux.Dato.Matricula)
                {
                    arr[0] = aux2;
                    arr[1] = aux;
                    arr[2] = aux.Izq;
                    arr[3] = aux.Der;
                    return arr;
                }
                else
                {
                    if (dato <= aux.Dato.Matricula)
                    {
                        aux2 = aux;
                        aux = aux.Izq;
                    }
                    else
                    {
                        aux2 = aux;
                        aux = aux.Der;
                    }
                }
            }
            return arr;
        }
        public bool EliminarHoja(CNodo aux, CNodo padre)
        {
            if (aux != null)
            {
                if (aux.Izq == null && aux.Der == null)
                {
                    if (aux == raiz)
                    {
                        raiz = null;
                        return true;
                    }

                    else
                    {
                        if (aux == padre.Izq)
                            padre.Izq = null;
                        else
                            padre.Der = null;
                        return true;
                    }
                }
            }
            return false;
        }
        public bool EliminarHijo(CNodo aux, CNodo padre)
        {
            if (aux != null)
            {
                if (aux.Izq != null ^ aux.Der != null)
                {
                    CNodo hijo;
                    if (aux.Izq != null)
                        hijo = aux.Izq;
                    else
                        hijo = aux.Der;

                    if (aux == raiz)
                    {
                        raiz = hijo;
                    }
                    else
                    {
                        if (aux == padre.Izq)
                            padre.Izq = hijo;
                        else
                            padre.Der = hijo;
                        return true;
                    }

                }
            }
            return false;
        }
        public bool EliminaHijos(CNodo aux, CNodo padre)
        {
            CNodo[] arr;
            if (aux != null)
            {
                if (aux.Izq != null)
                {
                    CNodo hijo = DesMayIzq(aux);
                    arr = Buscar_Nodos(hijo.Dato.Matricula);
                    if (hijo.Izq != null)
                        arr[3] = hijo.Izq;
                    CNodo hijo_aux = hijo;
                    Eliminar(hijo.Dato.Matricula);
                    aux.Dato = hijo_aux.Dato;
                }
            }
            return false;
        }
        public bool Eliminar(int dato)
        {
            CNodo[] salida = Buscar_Nodos(dato);
            if (salida[1] == null)
                return false;
            else
            {
                CNodo aux = salida[1];
                CNodo padre = salida[0];
                CNodo hijo_izq = salida[2];
                CNodo hijo_der = salida[3];

                if (hijo_izq == null && hijo_der == null)
                    EliminarHoja(aux, padre);
                else if (hijo_izq != null && hijo_der != null)
                    EliminaHijos(aux, hijo_der);
                else
                    EliminarHijo(aux, padre);
                return true;
            }
        }
        public CNodo ObtenerRaiz()
        {
            CNodo tree = new CNodo();
            return raiz;
        }
        public void DibujarArbol(Graphics grafico, Font fuente, Brush relleno, Brush rellenofuente, Pen lapiz, Brush enc)
        {
            int x = 400;
            int y = 350;

            if (raiz == null)
            {
                return;
            }

            raiz.PosicionNodo(ref x, y);
            raiz.DibujarRamas(grafico, lapiz);
            raiz.DibujarNodo(grafico, fuente, relleno, rellenofuente, lapiz, enc);
        }
        public int x_1 = 400;
        public int y_2 = 75;
        public void Colorear(Graphics grafico, Font fuente, Brush relleno, Brush rellenofuente, Pen lapiz, CNodo nodo, bool postOrd, bool inOrd, bool preOrd)
        {
            Brush entorno = Brushes.Red;
            if (inOrd)
            {
                if (nodo != null)
                {
                    Colorear(grafico, fuente, relleno, rellenofuente, lapiz, nodo.Izq, postOrd, inOrd, preOrd);
                    nodo.Colorear(grafico, fuente, entorno, rellenofuente, lapiz);
                    Thread.Sleep(1000);
                    nodo.Colorear(grafico, fuente, relleno, rellenofuente, lapiz);
                    Colorear(grafico, fuente, relleno, rellenofuente, lapiz, nodo.Der, postOrd, inOrd, preOrd);
                }
            }
            else if (preOrd)
            {
                if (nodo != null)
                {
                    /*nodo.Colorear(grafico, fuente, entorno, rellenofuente, lapiz);
                    Thread.Sleep(1000);
                    nodo.Colorear(grafico, fuente, relleno, rellenofuente, lapiz);
                    Colorear(grafico, fuente, relleno, rellenofuente, lapiz, nodo.Izq, postOrd, inOrd, preOrd);
                    Colorear(grafico, fuente, relleno, rellenofuente, lapiz, nodo.Der, postOrd, inOrd, preOrd);*/

                    nodo.Colorear(grafico, fuente, entorno, rellenofuente, lapiz);
                    Thread.Sleep(1000);
                    nodo.Colorear(grafico, fuente, relleno, rellenofuente, lapiz);
                    Colorear(grafico, fuente, relleno, rellenofuente, lapiz, nodo.Izq, postOrd, inOrd, preOrd);
                    Colorear(grafico, fuente, relleno, rellenofuente, lapiz, nodo.Der, postOrd, inOrd, preOrd);
                }

            }
            else if (postOrd)
            {
                if (nodo != null)
                {
                    Colorear(grafico, fuente, relleno, rellenofuente, lapiz, nodo.Izq, postOrd, inOrd, preOrd);
                    Colorear(grafico, fuente, relleno, rellenofuente, lapiz, nodo.Der, postOrd, inOrd, preOrd);
                    nodo.Colorear(grafico, fuente, entorno, rellenofuente, lapiz);
                    Thread.Sleep(1000);
                    nodo.Colorear(grafico, fuente, relleno, rellenofuente, lapiz);
                }
            }
            else
            {
                nodo.Colorear(grafico, fuente, entorno, rellenofuente, lapiz);
                Thread.Sleep(1000);
                nodo.Colorear(grafico, fuente, entorno, rellenofuente, lapiz);
            }
        }
    }
}
