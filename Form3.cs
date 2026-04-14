using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace biblioteca
{
    public partial class CategoriaForm : Form
    {
        private List<Categoria> listaCategorias = new List<Categoria>();

        public CategoriaForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Categoria nuevaCategoria = new Categoria()
            {
                IdCategoria = textBox1.Text,
                Nombre = textBox2.Text,
                Descripcion = textBox3.Text
            };

            listaCategorias.Add(nuevaCategoria);
            MessageBox.Show("Categoría guardada correctamente!");
        }
    }

    public class Categoria
    {
        public string IdCategoria { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}