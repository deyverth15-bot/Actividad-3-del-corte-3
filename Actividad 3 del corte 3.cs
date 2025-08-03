using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
    }
}


namespace WindowsFormsApp3
{
    public class Persona
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public string Sexo { get; set; } // "m" o "f"
    }

    public partial class Form1 : Form
    {
        private List<Persona> personas = new List<Persona>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Persona p = new Persona();

            // Validación simple
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                !int.TryParse(txtEdad.Text, out int edad) ||
                (txtSexo.Text.ToLower() != "m" && txtSexo.Text.ToLower() != "f"))
            {
                MessageBox.Show("Datos inválidos. Verifica nombre, edad numérica y sexo (m/f).");
                return;
            }

            p.Nombre = txtNombre.Text;
            p.Edad = edad;
            p.Sexo = txtSexo.Text.ToLower();

            personas.Add(p);

            MessageBox.Show("Persona agregada correctamente.");
            txtNombre.Clear();
            txtEdad.Clear();
            txtSexo.Clear();
        }

        private void btnEstad_Click(object sender, EventArgs e)
        {
            int menores = 0;
            int hombres = 0;
            int mujeres = 0;

            foreach (var persona in personas)
            {
                if (persona.Edad < 18)
                    menores++;

                if (persona.Sexo == "m")
                    hombres++;
                else if (persona.Sexo == "f")
                    mujeres++;
            }

            lstResultados.Items.Add("Menores de edad: " + menores);
            lstResultados.Items.Add("Total hombres: " + hombres);
            lstResultados.Items.Add("Total mujeres: " + mujeres);
        }

        private void btnPension_Click(object sender, EventArgs e)
        {
            int pensionHombres = 0;
            int pensionMujeres = 0;

            foreach (var p in personas)
            {
                if (p.Sexo == "m" && p.Edad >= 62)
                    pensionHombres++;
                else if (p.Sexo == "f" && p.Edad >= 60)
                    pensionMujeres++;
            }

            lstResultados.Items.Add("Hombres que cobran pensión: " + pensionHombres);
            lstResultados.Items.Add("Mujeres que cobran pensión: " + pensionMujeres);
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            lstResultados.Items.Add("----- Datos ingresados -----");
            foreach (var p in personas)
            {
                lstResultados.Items.Add("Nombre: " + p.Nombre + ", Edad: " + p.Edad + ", Sexo: " + p.Sexo);
            }
        }
    }
}
    