using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace biblioteca
{
    public partial class UsuariosForm : Form
    {
        private List<Usuario> listaUsuarios = new List<Usuario>();

        public UsuariosForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Usuario nuevoUsuario = new Usuario()
            {
                IdUsuario = usuario.Text,
                Nombre = nombre.Text,
                Apellido = apellido.Text,
                Email = email.Text,
                Telefono = telefono.Text,
                Direccion = direcciones.Text,
                FechaRegistro = dateTimePicker1.Value,
                Estado = estado.Text
            };

            listaUsuarios.Add(nuevoUsuario);
            MessageBox.Show("Usuario guardado correctamente!");
        }
    }

    public class Usuario
    {
        public string IdUsuario { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}