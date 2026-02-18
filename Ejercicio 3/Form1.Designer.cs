namespace Ejercicio_3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNumeroRegistro = new TextBox();
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            btnGuardar = new Button();
            btnLeer = new Button();
            label1 = new Label();
            label2 = new Label();
            lblResultado = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // txtNumeroRegistro
            // 
            txtNumeroRegistro.Location = new Point(245, 67);
            txtNumeroRegistro.Name = "txtNumeroRegistro";
            txtNumeroRegistro.Size = new Size(125, 27);
            txtNumeroRegistro.TabIndex = 0;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(138, 141);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(138, 199);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(125, 27);
            txtEdad.TabIndex = 2;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(82, 289);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(146, 29);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar Registro";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLeer
            // 
            btnLeer.Location = new Point(360, 289);
            btnLeer.Name = "btnLeer";
            btnLeer.Size = new Size(115, 29);
            btnLeer.TabIndex = 4;
            btnLeer.Text = "Leer Registro";
            btnLeer.UseVisualStyleBackColor = true;
            btnLeer.Click += btnLeer_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 212);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 5;
            label1.Text = "Edad:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 141);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 6;
            label2.Text = "Nombre:";
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Location = new Point(272, 375);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(27, 20);
            lblResultado.TabIndex = 7;
            lblResultado.Text = "---";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(112, 70);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 8;
            label3.Text = "N. Registro:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(lblResultado);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnLeer);
            Controls.Add(btnGuardar);
            Controls.Add(txtEdad);
            Controls.Add(txtNombre);
            Controls.Add(txtNumeroRegistro);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumeroRegistro;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private Button btnGuardar;
        private Button btnLeer;
        private Label label1;
        private Label label2;
        private Label lblResultado;
        private Label label3;
    }
}
