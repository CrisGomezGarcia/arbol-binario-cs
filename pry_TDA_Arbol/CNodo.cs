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
using System.Windows.Forms;

namespace pry_TDA_Arbol
{
    class CNodo
    {
        CNodo izq;
        CNodo der;
        CAlumno dato;

        public CAlumno Dato
        {
            get { return dato; }
            set { dato = value; }
        }
        internal CNodo Izq
        {
            get { return izq; }
            set { izq = value; }
        }
        internal CNodo Der
        {
            get { return der; }
            set { der = value; }
        }
        public CNodo()
        {

        }
        public CNodo(CAlumno dato)
        {
            this.dato = dato;
            izq = null;
            der = null;
        }

        #region "dibujo";
        private const int Radio = 30;
        private const int DistanciaH = 80;
        private const int DistanciaV = 10;
        private int Coordenada_X;
        private int Coordenada_Y;

        public void PosicionNodo(ref int x_min, int y_min)
        {
            int aux, aux2;
            Coordenada_Y = (int)(y_min + Radio / 2);

            //obtiene la posicion del sub-arbol izquierdo
            if (izq != null)
                izq.PosicionNodo(ref x_min, y_min + Radio + DistanciaV);
            if (izq != null && der != null)
                x_min += DistanciaH;
            //si existe el nodo derecho
            if (der != null)
                der.PosicionNodo(ref x_min, y_min + Radio + DistanciaV);
            if (izq != null && der != null)
                Coordenada_X = (int)((izq.Coordenada_X + der.Coordenada_X) / 2);
            else if (izq != null)
            {
                aux = izq.Coordenada_X;
                izq.Coordenada_X = Coordenada_X - 80;
                Coordenada_X = aux;
            }
            else if (der != null)
            {
                aux2 = der.Coordenada_X;
                der.Coordenada_X = Coordenada_X + 80;
                Coordenada_X = aux2;
            }
            else
            {
                Coordenada_X = (int)(x_min + Radio / 2);
                x_min += Radio;
            }
        }
        public void DibujarRamas(Graphics grafico, Pen lapiz)
        {
            if (izq != null)
            {
                grafico.DrawLine(lapiz, Coordenada_X, Coordenada_Y, izq.Coordenada_X, izq.Coordenada_Y);
                izq.DibujarRamas(grafico, lapiz);
            }

            if (der != null)
            {
                grafico.DrawLine(lapiz, Coordenada_X, Coordenada_Y, der.Coordenada_X, der.Coordenada_Y);
                der.DibujarRamas(grafico, lapiz);
            }
        }
        public void DibujarNodo(Graphics grafico, Font fuente, Brush relleno, Brush rellenofuente, Pen lapiz, Brush enc)
        {
            Rectangle rec = new Rectangle((int)(Coordenada_X - Radio / 2), (int)(Coordenada_Y - Radio / 2), Radio, Radio);
            //prueba
            grafico.FillEllipse(enc, rec);
            grafico.FillEllipse(relleno, rec);
            grafico.DrawEllipse(lapiz, rec);

            StringFormat formato = new StringFormat();
            formato.Alignment = StringAlignment.Center;
            formato.LineAlignment = StringAlignment.Center;
            grafico.DrawString(dato.Matricula.ToString(), fuente, rellenofuente, Coordenada_X, Coordenada_Y, formato);

            //Dibujar los nodos de los hijos derechos he izquierdo
            if (izq != null)
                izq.DibujarNodo(grafico, fuente, relleno, rellenofuente, lapiz, enc);
            if (der != null)
                der.DibujarNodo(grafico, fuente, relleno, rellenofuente, lapiz, enc);
        }
        public void Colorear(Graphics grafico, Font fuente, Brush relleno, Brush rellenofuente, Pen lapiz)
        {
            Rectangle rect = new Rectangle((int)(Coordenada_X - Radio / 2), (int)(Coordenada_Y - Radio / 2), Radio, Radio);
            //prueba
            grafico.FillEllipse(relleno, rect);
            grafico.DrawEllipse(lapiz, rect);

            StringFormat formato = new StringFormat();
            formato.Alignment = StringAlignment.Center;
            formato.LineAlignment = StringAlignment.Center;
            grafico.DrawString(dato.Matricula.ToString(), fuente, relleno, Coordenada_X, Coordenada_Y, formato);
        }
        #endregion
    }
}