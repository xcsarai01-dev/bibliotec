using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace biblioteca
{
    public partial class PrestamosForm : Form
    {
        private List<Prestamo> listaPrestamos = new List<Prestamo>();

        public PrestamosForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Prestamo nuevoPrestamo = new Prestamo()
            {
                IdPrestamo = textBox1.Text,
                Usuario = comboBox1.Text,
                Libro = comboBox2.Text,
                FechaPrestamo = dateTimePicker1.Value,
                FechaDevolucion = dateTimePicker2.Value,
                Estado = comboBox3.Text,
                Multa = textBox2.Text
            };

            listaPrestamos.Add(nuevoPrestamo);
            MessageBox.Show("Préstamo registrado correctamente!");
        }

        private void PrestamosForm_Load(object sender, EventArgs e)
        {

        }
    }

    public class Prestamo
    {
        public string IdPrestamo { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Libro { get; set; } = string.Empty;
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string Multa { get; set; } = string.Empty;
    }
}