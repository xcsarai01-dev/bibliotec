using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace biblioteca
{
    public partial class AutoresForm : Form
    {
        private List<Autor> listaAutores = new List<Autor>();

        public AutoresForm()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Autor nuevoAutor = new Autor()
            {
                IdAutor = autor.Text,
                Nombre = nombre.Text,
                Apellido = apellido.Text,
                FechaNacimiento = dateTimePicker1.Value,
                Nacionalidad = nacionalidad.Text,
                Biografia = biografia.Text
            };

            listaAutores.Add(nuevoAutor);
            MessageBox.Show("Autor guardado correctamente!");
        }
    }

    public class Autor
    {
        public string IdAutor { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }
        public string Nacionalidad { get; set; } = string.Empty;
        public string Biografia { get; set; } = string.Empty;
    }
}