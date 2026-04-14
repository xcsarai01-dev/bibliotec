namespace biblioteca
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            AutoresForm af = new AutoresForm();
            af.Show(); 
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CategoriaForm cf = new CategoriaForm();
            cf.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LibrosForm lf = new LibrosForm();
            lf.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            UsuariosForm uf = new UsuariosForm();
            uf.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            PrestamosForm pf = new PrestamosForm();
            pf.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ReservasForm rf = new ReservasForm();
            rf.Show();
        }
    }
}
