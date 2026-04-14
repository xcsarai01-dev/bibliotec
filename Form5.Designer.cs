namespace biblioteca
{
    partial class UsuariosForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UsuariosForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            usuario = new TextBox();
            nombre = new TextBox();
            apellido = new TextBox();
            email = new TextBox();
            telefono = new TextBox();
            direcciones = new TextBox();
            estado = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(418, 24);
            label1.Margin = new Padding(15, 0, 15, 0);
            label1.Name = "label1";
            label1.Size = new Size(96, 29);
            label1.TabIndex = 35;
            label1.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 92);
            label2.Name = "label2";
            label2.Size = new Size(102, 24);
            label2.TabIndex = 36;
            label2.Text = "ID Usuario";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 171);
            label3.Name = "label3";
            label3.Size = new Size(77, 24);
            label3.TabIndex = 37;
            label3.Text = "Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(54, 240);
            label4.Name = "label4";
            label4.Size = new Size(80, 24);
            label4.TabIndex = 38;
            label4.Text = "Apellido";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(54, 313);
            label5.Name = "label5";
            label5.Size = new Size(59, 24);
            label5.TabIndex = 39;
            label5.Text = "Email";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(54, 375);
            label6.Name = "label6";
            label6.Size = new Size(84, 24);
            label6.TabIndex = 40;
            label6.Text = "Telefono";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(438, 92);
            label7.Name = "label7";
            label7.Size = new Size(92, 24);
            label7.TabIndex = 41;
            label7.Text = "Direccion";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(438, 171);
            label8.Name = "label8";
            label8.Size = new Size(155, 24);
            label8.TabIndex = 42;
            label8.Text = "Fecha de registro";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(438, 240);
            label9.Name = "label9";
            label9.Size = new Size(66, 24);
            label9.TabIndex = 43;
            label9.Text = "Estado";
            // 
            // usuario
            // 
            usuario.Location = new Point(174, 87);
            usuario.Name = "usuario";
            usuario.Size = new Size(213, 29);
            usuario.TabIndex = 44;
            // 
            // nombre
            // 
            nombre.Location = new Point(174, 168);
            nombre.Name = "nombre";
            nombre.Size = new Size(213, 29);
            nombre.TabIndex = 45;
            // 
            // apellido
            // 
            apellido.Location = new Point(174, 235);
            apellido.Name = "apellido";
            apellido.Size = new Size(213, 29);
            apellido.TabIndex = 46;
            // 
            // email
            // 
            email.Location = new Point(174, 308);
            email.Name = "email";
            email.Size = new Size(213, 29);
            email.TabIndex = 47;
            // 
            // telefono
            // 
            telefono.Location = new Point(174, 375);
            telefono.Name = "telefono";
            telefono.Size = new Size(213, 29);
            telefono.TabIndex = 48;
            // 
            // direcciones
            // 
            direcciones.Location = new Point(610, 89);
            direcciones.Name = "direcciones";
            direcciones.Size = new Size(251, 29);
            direcciones.TabIndex = 49;
            // 
            // estado
            // 
            estado.FormattingEnabled = true;
            estado.Location = new Point(610, 240);
            estado.Name = "estado";
            estado.Size = new Size(251, 32);
            estado.TabIndex = 50;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(610, 171);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(251, 29);
            dateTimePicker1.TabIndex = 51;
            // 
            // button1
            // 
            button1.Location = new Point(535, 338);
            button1.Name = "button1";
            button1.Size = new Size(127, 61);
            button1.TabIndex = 55;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = true;
            // 
            // UsuariosForm
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(947, 463);
            Controls.Add(button1);
            Controls.Add(dateTimePicker1);
            Controls.Add(estado);
            Controls.Add(direcciones);
            Controls.Add(telefono);
            Controls.Add(email);
            Controls.Add(apellido);
            Controls.Add(nombre);
            Controls.Add(usuario);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Bell MT", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "UsuariosForm";
            Text = "Form5";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox usuario;
        private TextBox nombre;
        private TextBox apellido;
        private TextBox email;
        private TextBox telefono;
        private TextBox direcciones;
        private ComboBox estado;
        private DateTimePicker dateTimePicker1;
        private Button button1;
    }
}