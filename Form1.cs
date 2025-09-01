using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lista_Enlazada_Simple
{
    public partial class Form1 : Form
    {
        Lista l = new Lista();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            l.insertar(int.Parse(textBox1.Text));
            l.mostrar(listBox1);
            textBox1.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            l.eliminar(int.Parse(textBox1.Text));
            listBox1.Items.Clear();
            l.mostrar(listBox1);
            textBox1.Clear();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (l.buscar(int.Parse(textBox1.Text)) == true)
            {
                MessageBox.Show($"El numero {textBox1.Text}  existe ");
            }
            else
            {
                MessageBox.Show($"El numero {textBox1.Text} no existe ");
            }
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            l.ordenar();
            listBox1.Items.Clear();
            l.mostrar(listBox1);
        }

        private void txtOrdenDescen_Click(object sender, EventArgs e)
        {
            l.ordenardescen();
            listBox1.Items.Clear();
            l.mostrar(listBox1);
        }
    }
}
