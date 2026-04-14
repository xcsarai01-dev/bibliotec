namespace biblioteca
{
    partial class ReservasForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReservasForm));
            label1 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label7 = new Label();
            textBox1 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(403, 21);
            label1.Margin = new Padding(15, 0, 15, 0);
            label1.Name = "label1";
            label1.Size = new Size(98, 29);
            label1.TabIndex = 37;
            label1.Text = "Reserva";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(35, 356);
            label6.Name = "label6";
            label6.Size = new Size(167, 25);
            label6.TabIndex = 50;
            label6.Text = "Fecha expiracion";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(35, 294);
            label5.Name = "label5";
            label5.Size = new Size(140, 25);
            label5.TabIndex = 49;
            label5.Text = "Fecha reserva";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(35, 221);
            label4.Name = "label4";
            label4.Size = new Size(63, 25);
            label4.TabIndex = 48;
            label4.Text = "Libro";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(35, 152);
            label3.Name = "label3";
            label3.Size = new Size(84, 25);
            label3.TabIndex = 47;
            label3.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 73);
            label2.Name = "label2";
            label2.Size = new Size(117, 25);
            label2.TabIndex = 46;
            label2.Text = "ID Reserva";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(459, 73);
            label7.Name = "label7";
            label7.Size = new Size(75, 25);
            label7.TabIndex = 51;
            label7.Text = "Estado";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(176, 67);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(253, 31);
            textBox1.TabIndex = 52;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(229, 294);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(377, 31);
            dateTimePicker1.TabIndex = 53;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(229, 351);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(377, 31);
            dateTimePicker2.TabIndex = 54;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(176, 152);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(253, 33);
            comboBox1.TabIndex = 55;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(176, 218);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(253, 33);
            comboBox2.TabIndex = 56;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(570, 65);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(264, 33);
            comboBox3.TabIndex = 57;
            // 
            // ReservasForm
            // 
            AutoScaleDimensions = new SizeF(13F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(945, 462);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox1);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Bell MT", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Margin = new Padding(6, 5, 6, 5);
            Name = "ReservasForm";
            Text = "Reservas";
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
        private Label label7;
        private TextBox textBox1;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
    }
}