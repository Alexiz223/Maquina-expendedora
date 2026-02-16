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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Maquina_expendedora
{
    public partial class Maquina : Form
    {
        maquinaexpendedoraEntities bd = new maquinaexpendedoraEntities();

        int codigoSeleccionado = 0;
        decimal precioSeleccionado = 0;
        string codigorandom = "";
        public Maquina()
        {
            InitializeComponent();
            indicador.BackColor = Color.DarkGray;
            txtcambio.Text = "0";
        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void btnNumeros_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Button btn = sender as System.Windows.Forms.Button;

            if (codigorandom.Length < 2)
            {
                codigorandom += btn.Text;
                productoelegido.Text = codigorandom;
            }
        }



        void Resetear()
        {
            codigoSeleccionado = 0;
            precioSeleccionado = 0;

            txtprecio.Clear();
            productoelegido.Clear();
            txtcantidad.Clear();
            preciodelproducto.Clear();

            progressBar1.Value = 0;
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile(@"Images\coca.png");
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(codigorandom))
            {
                MessageBox.Show("Ingrese un codigo");
                Resetear();
                return;
            }

            codigoSeleccionado = Convert.ToInt32(codigorandom);

            var producto = bd.productos.FirstOrDefault(p => p.codigo == codigoSeleccionado);

            if (producto != null && producto.cantidad > 0)
            {
                precioSeleccionado = (decimal)producto.precio;
                productoelegido.Text = producto.producto;
                preciodelproducto.Text = precioSeleccionado.ToString();

            }
            else
            {
                indicador.BackColor = Color.Red;
                MessageBox.Show("Producto invalido o agotado");
                Resetear();
            }

            codigorandom = "";
        }


        private void one_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void two_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void three_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void four_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void five_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void six_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void seven_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void eight_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void nine_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void zero_Click(object sender, EventArgs e)
        {
            btnNumeros_Click(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            codigorandom = "";
            productoelegido.Clear();
            txtcantidad.Clear();
            txtprecio.Clear();
            preciodelproducto.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BD.DBform oDBform = new BD.DBform();
            oDBform.ShowDialog();
        }

        private System.Windows.Forms.TextBox GetTxtcantidad()
        {
            return txtcantidad;
        }

        private async void pagarproducto_Click(object sender, EventArgs e)
        {

            if (codigoSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto primero");
                return;
            }

            int cantidad;

            if (!int.TryParse(txtcantidad.Text, out cantidad))
            {
                MessageBox.Show("Ingrese una cantidad válida");
                return;
            }

            decimal dineroIngresado;

            if (!decimal.TryParse(txtprecio.Text, out dineroIngresado))
            {
                MessageBox.Show("Ingrese un número válido");
                return;
            }

            decimal total = precioSeleccionado * cantidad;

            if (dineroIngresado < total)
            {
                indicador.BackColor = Color.Red;
                MessageBox.Show("Dinero insuficiente");
                return;
            }

            progressBar1.Value = 0;

            for (int i = 0; i <= 100; i++)
            {
                progressBar1.Value = i;
                await Task.Delay(10);
            }

            decimal cambio = dineroIngresado - total;
            txtcambio.Text = cambio.ToString();

            var producto = bd.productos.FirstOrDefault(p => p.codigo == codigoSeleccionado);

            if (producto != null)
            {
                if (producto.cantidad >= cantidad)
                {
                    producto.cantidad -= cantidad;
                    bd.SaveChanges();
                }
                else
                {
                    MessageBox.Show("No hay suficiente cantidad de productos");
                    return;
                }
            }

            indicador.BackColor = Color.Green;

            Resetear();
        }

        private void txtcambio_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void indicador_Click(object sender, EventArgs e)
        {

        }

        private void txtprecio_TextChanged(object sender, EventArgs e)
        {

        }

        private async void button4_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(codigorandom))
            {
                MessageBox.Show("Ingrese un codigo");
                return;
            }

            codigoSeleccionado = Convert.ToInt32(codigorandom);

            var producto = bd.productos.FirstOrDefault(p => p.codigo == codigoSeleccionado);

            if (producto != null && producto.cantidad > 0)
            {
                precioSeleccionado = (decimal)producto.precio;
                productoelegido.Text = producto.producto;
                preciodelproducto.Text = precioSeleccionado.ToString();

            }
            else
            {
                indicador.BackColor = Color.Red;
                MessageBox.Show("Producto invalido o agotado");
            }

            codigorandom = "";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            codigorandom = "";
            productoelegido.Clear();
            txtcantidad.Clear();
            txtprecio.Clear();
            preciodelproducto.Clear();
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void preciodelproducto_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtcantidad_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcantidad_TextChanged_1(object sender, EventArgs e)
        {
            int cantidad;

            if (int.TryParse(txtcantidad.Text, out cantidad))
            {
                if (cantidad > 0)
                {
                    decimal total = precioSeleccionado * cantidad;
                    preciodelproducto.Text = total.ToString();
                }

            }
        }
    }
}

