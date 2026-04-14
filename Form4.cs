using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace biblioteca
{
    public partial class LibrosForm : Form
    {
        private List<Libro> listaLibros = new List<Libro>();

        public LibrosForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Libro nuevoLibro = new Libro()
            {
                IdLibro = textBox1.Text,
                Titulo = textBox2.Text,
                ISBN = textBox3.Text,
                Autor = comboBox1.Text,
                Categoria = comboBox2.Text,
                FechaPublicacion = dateTimePicker1.Value,
                NumeroPaginas = textBox4.Text,
                Editorial = textBox5.Text,
                StockDisponible = textBox6.Text
            };

            listaLibros.Add(nuevoLibro);
            MessageBox.Show("Libro guardado correctamente!");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }
    }

    public class Libro
    {
        public string IdLibro { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string Autor { get; set; } = string.Empty;
        public string Categoria { get; set; } = string.Empty;
        public DateTime FechaPublicacion { get; set; }
        public string NumeroPaginas { get; set; } = string.Empty;
        public string Editorial { get; set; } = string.Empty;
        public string StockDisponible { get; set; } = string.Empty;
    }
}