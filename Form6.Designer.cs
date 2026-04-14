namespace biblioteca
{
    partial class PrestamosForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PrestamosForm));
            label1 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label8 = new Label();
            Prestamos = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(408, 21);
            label1.Margin = new Padding(15, 0, 15, 0);
            label1.Name = "label1";
            label1.Size = new Size(115, 29);
            label1.TabIndex = 36;
            label1.Text = "Prestamo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(40, 369);
            label6.Name = "label6";
            label6.Size = new Size(197, 25);
            label6.TabIndex = 45;
            label6.Text = "Fecha de devolucion";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(40, 307);
            label5.Name = "label5";
            label5.Size = new Size(157, 25);
            label5.TabIndex = 44;
            label5.Text = "Fecha prestamo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(40, 234);
            label4.Name = "label4";
            label4.Size = new Size(63, 25);
            label4.TabIndex = 43;
            label4.Text = "Libro";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(40, 165);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 42;
            label3.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 86);
            label2.Name = "label2";
            label2.Size = new Size(131, 25);
            label2.TabIndex = 41;
            label2.Text = "ID Prestamo";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(476, 165);
            label8.Name = "label8";
            label8.Size = new Size(67, 25);
            label8.TabIndex = 47;
            label8.Text = "Multa";
            // 
            // Prestamos
            // 
            Prestamos.AutoSize = true;
            Prestamos.Location = new Point(476, 86);
            Prestamos.Name = "Prestamos";
            Prestamos.Size = new Size(75, 25);
            Prestamos.TabIndex = 46;
            Prestamos.Text = "Estado";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(197, 80);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(246, 31);
            textBox1.TabIndex = 48;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(564, 159);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(280, 31);
            textBox2.TabIndex = 49;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(197, 159);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(246, 33);
            comboBox1.TabIndex = 50;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(197, 226);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(246, 33);
            comboBox2.TabIndex = 51;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(564, 80);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(280, 33);
            comboBox3.TabIndex = 52;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(260, 302);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(380, 31);
            dateTimePicker1.TabIndex = 53;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(260, 363);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(380, 31);
            dateTimePicker2.TabIndex = 54;
            // 
            // PrestamosForm
            // 
            AutoScaleDimensions = new SizeF(13F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(948, 469);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label8);
            Controls.Add(Prestamos);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Bell MT", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Margin = new Padding(6, 5, 6, 5);
            Name = "PrestamosForm";
            Text = "Form6";
            Load += PrestamosForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label8;
        private Label Prestamos;
        private TextBox textBox1;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
    }
}