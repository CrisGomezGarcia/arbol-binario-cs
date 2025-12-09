/*UNIVERSIDAD TECNOLÓGICA DE LA HUASTECA HIDALGUENSE
TSU EN TECNOLOGÍAS DE LA INFORMACIÓN Y COMUNICACIÓN ÁREA SISTEMAS INFORMÁTICOS

ALUMNO: CRISTIAN GÓMEZ GARCÍA
MATRICULA: 20160954
CUATRIMESTRE: 4°     GRUPO: "C"

MATERIA: ESTRUCTURA DE DATOS
DOCENTE: EFRÉN JUÁREZ-CASTILLO*/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Text;

namespace pry_TDA_Arbol
{
    public partial class frmAlumno : Form
    {
        CAlumno alumno;
        CArbol arbol = new CArbol();
        CNodo aux;
        CValidaciones validar = new CValidaciones();
        Graphics grafico;
        int cont = 0;

        bool PreOrd = false;
        bool InOrd = false;
        bool PostOrd = false;
        bool resp;

        Boolean Existe(CNodo nodo)
        {
            try
            {
                int x = nodo.Dato.Matricula;
                return true;
            }
            catch
            {
                return false;
            }
        }

        void preorden(CNodo nodo)
        {
            if (Existe(nodo))
            {
                preorden(nodo.Izq);
                preorden(nodo.Der);
            }
        }

        public frmAlumno()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtMatricula.Text.Equals(string.Empty) || txtNombre.Text.Equals(string.Empty) || txtEquipo.Text.Equals(string.Empty) || txtMateria.Text.Equals(string.Empty) || txtDeporte.Text.Equals(string.Empty))
                {
                    MessageBox.Show("Lleno todos los campos");
                }
                else
                {
                    aux = arbol.Raiz;
                    int Matricula = int.Parse(txtMatricula.Text);
                    string Nombre = txtNombre.Text;
                    string Equipo = txtEquipo.Text;
                    string Materia = txtMateria.Text;
                    string Deporte = txtDeporte.Text;
                    alumno = new CAlumno(Matricula, Nombre, Equipo, Materia, Deporte);
                    resp = arbol.Insertar(alumno);
                    if (resp == false)
                    {
                        lboxElementos.Items.Add(txtMatricula.Text);
                        cont++;
                        txtNodos.Text = cont.ToString();
                    }
                    foreach (Control caja in this.groupBox1.Controls.OfType<TextBox>().OrderBy(tb => tb.TabIndex))
                    {
                        if (caja is TextBox)
                        {
                            caja.Text = "";
                        }
                    }
                    Refresh();
                    //Refresh();
                }

                txtMatricula.Focus();
            }
            catch { }
        }

        private void txtEliminar_Click(object sender, EventArgs e)
        {
            DialogResult mensaje = MessageBox.Show("¿Esta seguro de eliminar el siguiente registro:" +
                                                   "\nMatricula: " + aux.Dato.Matricula +
                                                   "\nNombre :" + aux.Dato.Nombre +
                                                   "\nEquipo fav.: " + aux.Dato.Equipo +
                                                   "\nMateria fav.: " +
                                                   "\nDeporte fav.:" + aux.Dato.Deporte + "?", "Eliminar Registro", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (mensaje == DialogResult.Yes)
            {
                int dato = Convert.ToInt32(lboxElementos.SelectedItem);
                arbol.Eliminar(dato);
                lboxElementos.Items.Remove(lboxElementos.SelectedItem);
                cont--;
                // txtNombre.Text = cont.ToString();
                // Refresh();
                Refresh();
            }





        }

        private void frmAlumno_Paint(object sender, PaintEventArgs e)
        {
            if (resp == false || resp == true)
            {
                e.Graphics.Clear(this.BackColor);
                e.Graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                grafico = e.Graphics;
                arbol.DibujarArbol(grafico, this.Font, Brushes.Yellow, Brushes.Black, Pens.Black, Brushes.Snow);
                if (PreOrd == true || InOrd == true || PostOrd == true)
                {
                    arbol.Colorear(grafico, this.Font, Brushes.Yellow, Brushes.Black, Pens.Black, arbol.ObtenerRaiz(), PostOrd, InOrd, PreOrd);
                }
                PreOrd = false;
                InOrd = false;
                PostOrd = false;
            }
        }

        private void btnPreOrd_Click(object sender, EventArgs e)
        {
            lboxPreOrden.Items.Clear();
            lboxPreOrden = arbol.Imprime_PreOrden(arbol.Raiz, lboxPreOrden);
        }

        private void bntInOrd_Click(object sender, EventArgs e)
        {
            lboxInOrden.Items.Clear();
            lboxInOrden = arbol.Imprime_InOrden(arbol.Raiz, lboxInOrden);
        }

        private void btnPosOrd_Click(object sender, EventArgs e)
        {
            lboxPostOrd.Items.Clear();
            lboxPostOrd = arbol.Imprime_PosOrden(arbol.Raiz, lboxPostOrd);
        }

        private void lboxElementos_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if ((string)lboxElementos.SelectedItem != null)
                {
                    int matricula = Convert.ToInt32(lboxElementos.SelectedItem);
                    aux = arbol.BuscarNodo(matricula);
                    if (matricula == aux.Dato.Matricula)
                    {
                        txtDetMat.Text = aux.Dato.Matricula.ToString();
                        txtDetNom.Text = aux.Dato.Nombre;
                        txtDetEquipo.Text = aux.Dato.Equipo;
                        txtDetMateria.Text = aux.Dato.Materia;
                        txtDetDeporte.Text = aux.Dato.Deporte;
                    }
                }

            }
            catch
            {
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                int matricula = Convert.ToInt32(txtBuscar.Text);
                bool resp = arbol.BuscarBool(matricula);
                int index = lboxElementos.FindStringExact(matricula.ToString(), -1);
                if (index > -1)
                {
                    lboxElementos.SetSelected(index, resp);
                    MessageBox.Show("La matrícula: \"" + matricula + "\" se encuentra en la posición: \"" + index + "\".");
                }
                else
                {
                    MessageBox.Show("La matrícula: \"" + matricula + "\" no se encontró en la lista.");
                }
                Refresh();
                Refresh();
            }
            catch
            {
            }
        }

        private void chkPreOrd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPreOrd.Checked)
            {
                chkInOrd.Checked = false;
                chkPostOrd.Checked = false;
            }
        }

        private void chkInOrd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkInOrd.Checked)
            {
                chkPreOrd.Checked = false;
                chkPostOrd.Checked = false;
            }
        }

        private void chkPostOrd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPostOrd.Checked)
            {
                chkPreOrd.Checked = false;
                chkInOrd.Checked = false;
            }
        }

        private void btnRecorrer_Click(object sender, EventArgs e)
        {
            if (chkPreOrd.Checked)
            {
                PreOrd = true;
            }
            else if (chkInOrd.Checked)
            {
                InOrd = true;
            }
            else if (chkPostOrd.Checked)
            {
                PostOrd = true;
            }
            else
                MessageBox.Show("Seleccione una opción");
            Refresh();
            Refresh();
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            validar.SoloLetras(e, txtNombre);
        }

        private void txtEquipo_KeyPress(object sender, KeyPressEventArgs e)
        {
            validar.SoloLetras(e, txtEquipo);
        }

        private void txtMateria_KeyPress(object sender, KeyPressEventArgs e)
        {
            validar.SoloLetras(e, txtMateria);
        }

        private void txtDeporte_KeyPress(object sender, KeyPressEventArgs e)
        {
            validar.SoloLetras(e, txtDeporte);
        }

        private void txtMatricula_KeyPress(object sender, KeyPressEventArgs e)
        {
            validar.SoloNumeros(e, txtMatricula);
        }
    }
}
