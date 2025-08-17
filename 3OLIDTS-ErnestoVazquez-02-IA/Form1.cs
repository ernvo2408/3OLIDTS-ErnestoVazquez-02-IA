using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3OLIDTS_ErnestoVazquez_02_IA
{
    public partial class Form1 : Form
    {
        private bool textoInicial = true;

        public Form1()
        {
            InitializeComponent();
        }

        // Se ejecuta cuando carga el formulario
        private void Form1_Load(object sender, EventArgs e)
        {
            // Estilo del Label
            lbaviso.Text = "Ingrese su nombre:";
            lbaviso.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lbaviso.ForeColor = Color.DarkSlateGray;

            // Deshabilitar el botón hasta que haya texto
            btSaludo.Enabled = false;
        }

        // Se ejecuta cuando se hace clic en el botón Aceptar
        private void btSaludo_Click(object sender, EventArgs e)
        {
            string nombre = tbnombre.Text.Trim();
            if (!string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show($"¡Hola, {nombre}!", "Saludo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Por favor, escribe tu nombre.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Se ejecuta cuando se hace clic en el botón Cancelar
        private void btCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Se ejecuta cuando el texto del TextBox cambia
        private void tbnombre_TextChanged(object sender, EventArgs e)
        {
            btSaludo.Enabled = !string.IsNullOrWhiteSpace(tbnombre.Text);
        }

        // Se ejecuta cuando se hace clic en el TextBox
        private void tbnombre_Click(object sender, EventArgs e)
        {
            if (textoInicial)
            {
                tbnombre.Text = "";
                textoInicial = false;
            }
        }

        private void lbaviso_Click(object sender, EventArgs e)
        {
            //Puedes agregar funcionalidad si lo deseas
        }
    }
}