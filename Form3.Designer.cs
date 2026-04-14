namespace biblioteca

{
    partial class CategoriaForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CategoriaForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bell MT", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(406, 20);
            label1.Margin = new Padding(8, 0, 8, 0);
            label1.Name = "label1";
            label1.Size = new Size(118, 29);
            label1.TabIndex = 26;
            label1.Text = "Categoria";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 83);
            label2.Name = "label2";
            label2.Size = new Size(119, 24);
            label2.TabIndex = 27;
            label2.Text = "ID Categoria";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 167);
            label3.Name = "label3";
            label3.Size = new Size(189, 24);
            label3.TabIndex = 28;
            label3.Text = "Nombre de categoria ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(65, 266);
            label4.Name = "label4";
            label4.Size = new Size(110, 24);
            label4.TabIndex = 29;
            label4.Text = "Descripcion";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(236, 83);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(277, 29);
            textBox1.TabIndex = 30;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(236, 166);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(277, 29);
            textBox2.TabIndex = 31;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(236, 248);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(277, 59);
            textBox3.TabIndex = 32;
            // 
            // button1
            // 
            button1.Location = new Point(682, 151);
            button1.Name = "button1";
            button1.Size = new Size(127, 61);
            button1.TabIndex = 33;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = true;
            // 
            // CategoriaForm
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(943, 465);
            Controls.Add(button1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Bell MT", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "CategoriaForm";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private Button button1;
    }
}