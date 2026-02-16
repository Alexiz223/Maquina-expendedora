using Maquina_expendedora.BD;
using Maquina_expendedora.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Maquina_expendedora.BD
{
    public partial class DBform : Form
    {
        public DBform()
        {
            InitializeComponent();
        }

        private void Refrescar()
        {
            using (maquinaexpendedoraEntities db = new maquinaexpendedoraEntities())
            {
                var lst = from d in db.productos
                          select d;

                dataGridView1.DataSource = lst.ToList();
            }
        }


        private void DBform_Load(object sender, EventArgs e)
        {
            Refrescar();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                maquinaexpendedoraEntities bd = new maquinaexpendedoraEntities();

                int codigo = Convert.ToInt32(txtcodigo.Text);

                var producto = bd.productos.FirstOrDefault(p => p.codigo == codigo);

                if (producto != null)
                {
                    producto.producto = txtNombre.Text;
                    producto.precio = (int?)Convert.ToDecimal(txtPrecio.Text);
                    producto.cantidad = Convert.ToInt32(txtCantidad.Text);

                    bd.SaveChanges();

                    MessageBox.Show("Producto actualizado correctamente");
                }
                else
                {
                    MessageBox.Show("Producto no encontrado");
                }
                Refrescar();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            maquinaexpendedoraEntities bd = new maquinaexpendedoraEntities();
            int codigo = Convert.ToInt32(txtcodigo.Text);

            var producto = bd.productos.FirstOrDefault(p => p.codigo == codigo);

            if (producto != null)
            {
                bd.productos.Remove(producto);
                bd.SaveChanges();

                MessageBox.Show("Producto eliminado correctamente");
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
            }
            Refrescar();
        }

        private void Volverbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

