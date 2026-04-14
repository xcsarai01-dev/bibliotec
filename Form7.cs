using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace biblioteca
{
    public partial class ReservasForm : Form
    {
        private List<Reserva> listaReservas = new List<Reserva>();

        public ReservasForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Reserva nuevaReserva = new Reserva()
            {
                IdReserva = textBox1.Text,
                Usuario = comboBox1.Text,
                Libro = comboBox2.Text,
                FechaReserva = dateTimePicker1.Value,
                FechaExpiracion = dateTimePicker2.Value,
                Estado = comboBox3.Text
            };

            listaReservas.Add(nuevaReserva);
            MessageBox.Show("Reserva registrada correctamente!");
        }
    }

    public class Reserva
    {
        public string IdReserva { get; set; } = string.Empty;
        public string Usuario { get; set; } = string.Empty;
        public string Libro { get; set; } = string.Empty;
        public DateTime FechaReserva { get; set; }
        public DateTime FechaExpiracion { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}