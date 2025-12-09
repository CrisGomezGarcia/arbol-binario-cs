using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pry_TDA_Arbol
{
    class CValidaciones
    {
        public void SoloLetras(KeyPressEventArgs evt, TextBox caja)
        {
            if (char.IsLetter(evt.KeyChar))
            {
                evt.Handled = false;
            }
            else
            {
                if (char.IsControl(evt.KeyChar))
                {
                    evt.Handled = false;
                }
                else
                {
                    if (char.IsSeparator(evt.KeyChar))
                    {
                        evt.Handled = false;
                    }
                    else
                    {
                        evt.Handled = true;
                    }
                }
            }
        }

        public void SoloNumeros(KeyPressEventArgs E, TextBox caja)
        {
            if (char.IsNumber(E.KeyChar))
            {
                E.Handled = false;
            }
            else
            {
                if (char.IsControl(E.KeyChar))
                {
                    E.Handled = false;
                }
                else
                {
                    E.Handled = true;
                }

            }
        }
    }
}
