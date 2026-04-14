namespace biblioteca
{
    partial class AutoresForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AutoresForm));
            button1 = new Button();
            dateTimePicker1 = new DateTimePicker();
            biografia = new TextBox();
            nacionalidad = new TextBox();
            apellido = new TextBox();
            nombre = new TextBox();
            autor = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(1062, 374);
            button1.Margin = new Padding(5);
            button1.Name = "button1";
            button1.Size = new Size(149, 53);
            button1.TabIndex = 27;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(259, 328);
            dateTimePicker1.Margin = new Padding(5);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(346, 29);
            dateTimePicker1.TabIndex = 26;
            // 
            // biografia
            // 
            biografia.Location = new Point(565, 199);
            biografia.Margin = new Padding(5);
            biografia.Multiline = true;
            biografia.Name = "biografia";
            biografia.Size = new Size(323, 34);
            biografia.TabIndex = 25;
            // 
            // nacionalidad
            // 
            nacionalidad.Location = new Point(565, 129);
            nacionalidad.Margin = new Padding(5);
            nacionalidad.Name = "nacionalidad";
            nacionalidad.Size = new Size(323, 29);
            nacionalidad.TabIndex = 24;
            // 
            // apellido
            // 
            apellido.Location = new Point(144, 262);
            apellido.Margin = new Padding(5);
            apellido.Name = "apellido";
            apellido.Size = new Size(277, 29);
            apellido.TabIndex = 23;
            // 
            // nombre
            // 
            nombre.Location = new Point(144, 194);
            nombre.Margin = new Padding(5);
            nombre.Name = "nombre";
            nombre.Size = new Size(277, 29);
            nombre.TabIndex = 22;
            // 
            // autor
            // 
            autor.Location = new Point(144, 131);
            autor.Margin = new Padding(5);
            autor.Name = "autor";
            autor.Size = new Size(277, 29);
            autor.TabIndex = 21;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(434, 199);
            label7.Margin = new Padding(8, 0, 8, 0);
            label7.Name = "label7";
            label7.Size = new Size(87, 24);
            label7.TabIndex = 20;
            label7.Text = "Biografia";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(434, 132);
            label6.Margin = new Padding(8, 0, 8, 0);
            label6.Name = "label6";
            label6.Size = new Size(118, 24);
            label6.TabIndex = 19;
            label6.Text = "Nacionalidad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(38, 333);
            label5.Margin = new Padding(8, 0, 8, 0);
            label5.Name = "label5";
            label5.Size = new Size(180, 24);
            label5.TabIndex = 18;
            label5.Text = "Fecha de nacimiento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(38, 267);
            label4.Margin = new Padding(8, 0, 8, 0);
            label4.Name = "label4";
            label4.Size = new Size(80, 24);
            label4.TabIndex = 17;
            label4.Text = "Apellido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 197);
            label3.Margin = new Padding(8, 0, 8, 0);
            label3.Name = "label3";
            label3.Size = new Size(77, 24);
            label3.TabIndex = 16;
            label3.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 134);
            label2.Margin = new Padding(8, 0, 8, 0);
            label2.Name = "label2";
            label2.Size = new Size(85, 24);
            label2.TabIndex = 15;
            label2.Text = "ID Autor";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(413, 19);
            label1.Margin = new Padding(8, 0, 8, 0);
            label1.Name = "label1";
            label1.Size = new Size(97, 29);
            label1.TabIndex = 14;
            label1.Text = "Autores";
            // 
            // button2
            // 
            button2.Location = new Point(719, 296);
            button2.Name = "button2";
            button2.Size = new Size(127, 61);
            button2.TabIndex = 34;
            button2.Text = "Guardar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // AutoresForm
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(937, 462);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dateTimePicker1);
            Controls.Add(biografia);
            Controls.Add(nacionalidad);
            Controls.Add(apellido);
            Controls.Add(nombre);
            Controls.Add(autor);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Bell MT", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "AutoresForm";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private DateTimePicker dateTimePicker1;
        private TextBox biografia;
        private TextBox nacionalidad;
        private TextBox apellido;
        private TextBox nombre;
        private TextBox autor;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button button2;
    }
}