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

namespace pry_TDA_Arbol
{
    class CAlumno
    {
        private int matricula;
        private string nombre;
        private string equipo;
        private string materia;
        private string deporte;

        public int Matricula
        {
            get { return matricula; }
            set { matricula = value; }
        }
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public string Equipo
        {
            get { return equipo; }
            set { equipo = value; }
        }
        public string Materia
        {
            get { return materia; }
            set { materia = value; }
        }
        public string Deporte
        {
            get { return deporte; }
            set { deporte = value; }
        }
        public CAlumno()
        {
            this.matricula = 0;
            this.nombre = string.Empty;
            this.equipo = string.Empty;
            this.materia = string.Empty;
            this.deporte = string.Empty;
        }
        public CAlumno(CAlumno info)
        {
            this.matricula = info.Matricula;
            this.nombre = info.Nombre;
            this.equipo = info.Equipo;
            this.materia = info.Materia;
            this.deporte = info.Deporte;
        }
        public CAlumno(int matricula, string nombre, string equipo, string materia, string deporte)
        {
            this.matricula = matricula;
            this.nombre = nombre;
            this.equipo = equipo;
            this.materia = materia;
            this.deporte = deporte;
        }
    }
}
