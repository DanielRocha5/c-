namespace Cliente
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblGenero = new System.Windows.Forms.Label();
            this.lblFechaDeNacimiento = new System.Windows.Forms.Label();
            this.lblFechaDeIngreso = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtFechaDeNacimiento = new System.Windows.Forms.TextBox();
            this.txtFechaDeIngreso = new System.Windows.Forms.TextBox();
            this.lblFoto = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblSalario1 = new System.Windows.Forms.Label();
            this.lblSalario2 = new System.Windows.Forms.Label();
            this.txtSalario = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.lblCalculos = new System.Windows.Forms.Label();
            this.txtCalcularEdad = new System.Windows.Forms.TextBox();
            this.txtCalcularAntiguedad = new System.Windows.Forms.TextBox();
            this.txtCalcularPrestaciones = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.lblPuntoDeExtencion = new System.Windows.Forms.Label();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.checkboxGenero = new System.Windows.Forms.CheckedListBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Datos Generles ";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombre.Location = new System.Drawing.Point(22, 65);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(63, 18);
            this.lblNombre.TabIndex = 1;
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApellido.Location = new System.Drawing.Point(22, 101);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(65, 18);
            this.lblApellido.TabIndex = 2;
            this.lblApellido.Text = "Apellido:";
            this.lblApellido.Click += new System.EventHandler(this.lblApellido_Click);
            // 
            // lblGenero
            // 
            this.lblGenero.AutoSize = true;
            this.lblGenero.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenero.Location = new System.Drawing.Point(22, 133);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(59, 18);
            this.lblGenero.TabIndex = 3;
            this.lblGenero.Text = "Genero:";
            // 
            // lblFechaDeNacimiento
            // 
            this.lblFechaDeNacimiento.AutoSize = true;
            this.lblFechaDeNacimiento.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaDeNacimiento.Location = new System.Drawing.Point(22, 166);
            this.lblFechaDeNacimiento.Name = "lblFechaDeNacimiento";
            this.lblFechaDeNacimiento.Size = new System.Drawing.Size(145, 18);
            this.lblFechaDeNacimiento.TabIndex = 4;
            this.lblFechaDeNacimiento.Text = "Fecha de Nacimiento: ";
            // 
            // lblFechaDeIngreso
            // 
            this.lblFechaDeIngreso.AutoSize = true;
            this.lblFechaDeIngreso.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaDeIngreso.Location = new System.Drawing.Point(22, 196);
            this.lblFechaDeIngreso.Name = "lblFechaDeIngreso";
            this.lblFechaDeIngreso.Size = new System.Drawing.Size(116, 18);
            this.lblFechaDeIngreso.TabIndex = 5;
            this.lblFechaDeIngreso.Text = "Fecha de Ingreso:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(193, 65);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(218, 20);
            this.txtNombre.TabIndex = 6;
            this.txtNombre.TextChanged += new System.EventHandler(this.txtNombre_TextChanged);
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(192, 99);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(218, 20);
            this.txtApellido.TabIndex = 7;
            // 
            // txtFechaDeNacimiento
            // 
            this.txtFechaDeNacimiento.Location = new System.Drawing.Point(192, 166);
            this.txtFechaDeNacimiento.Name = "txtFechaDeNacimiento";
            this.txtFechaDeNacimiento.Size = new System.Drawing.Size(218, 20);
            this.txtFechaDeNacimiento.TabIndex = 9;
            // 
            // txtFechaDeIngreso
            // 
            this.txtFechaDeIngreso.Location = new System.Drawing.Point(192, 205);
            this.txtFechaDeIngreso.Name = "txtFechaDeIngreso";
            this.txtFechaDeIngreso.Size = new System.Drawing.Size(218, 20);
            this.txtFechaDeIngreso.TabIndex = 10;
            // 
            // lblFoto
            // 
            this.lblFoto.AutoSize = true;
            this.lblFoto.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFoto.Location = new System.Drawing.Point(419, 26);
            this.lblFoto.Name = "lblFoto";
            this.lblFoto.Size = new System.Drawing.Size(77, 18);
            this.lblFoto.TabIndex = 11;
            this.lblFoto.Text = "Fotografia: ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Cliente.Properties.Resources.Employee;
            this.pictureBox1.Location = new System.Drawing.Point(440, 47);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(175, 184);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 12;
            this.pictureBox1.TabStop = false;
            // 
            // lblSalario1
            // 
            this.lblSalario1.AutoSize = true;
            this.lblSalario1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalario1.Location = new System.Drawing.Point(22, 262);
            this.lblSalario1.Name = "lblSalario1";
            this.lblSalario1.Size = new System.Drawing.Size(50, 18);
            this.lblSalario1.TabIndex = 13;
            this.lblSalario1.Text = "Salario";
            // 
            // lblSalario2
            // 
            this.lblSalario2.AutoSize = true;
            this.lblSalario2.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalario2.Location = new System.Drawing.Point(189, 308);
            this.lblSalario2.Name = "lblSalario2";
            this.lblSalario2.Size = new System.Drawing.Size(54, 18);
            this.lblSalario2.TabIndex = 14;
            this.lblSalario2.Text = "Salario:";
            // 
            // txtSalario
            // 
            this.txtSalario.Location = new System.Drawing.Point(259, 306);
            this.txtSalario.Name = "txtSalario";
            this.txtSalario.Size = new System.Drawing.Size(183, 20);
            this.txtSalario.TabIndex = 15;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.button1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.Location = new System.Drawing.Point(461, 301);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(93, 25);
            this.button1.TabIndex = 16;
            this.button1.Text = "Modificar";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // lblCalculos
            // 
            this.lblCalculos.AutoSize = true;
            this.lblCalculos.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalculos.Location = new System.Drawing.Point(22, 359);
            this.lblCalculos.Name = "lblCalculos";
            this.lblCalculos.Size = new System.Drawing.Size(59, 18);
            this.lblCalculos.TabIndex = 17;
            this.lblCalculos.Text = "Calculos";
            // 
            // txtCalcularEdad
            // 
            this.txtCalcularEdad.Location = new System.Drawing.Point(159, 391);
            this.txtCalcularEdad.Name = "txtCalcularEdad";
            this.txtCalcularEdad.Size = new System.Drawing.Size(183, 20);
            this.txtCalcularEdad.TabIndex = 18;
            // 
            // txtCalcularAntiguedad
            // 
            this.txtCalcularAntiguedad.Location = new System.Drawing.Point(159, 422);
            this.txtCalcularAntiguedad.Name = "txtCalcularAntiguedad";
            this.txtCalcularAntiguedad.Size = new System.Drawing.Size(183, 20);
            this.txtCalcularAntiguedad.TabIndex = 19;
            // 
            // txtCalcularPrestaciones
            // 
            this.txtCalcularPrestaciones.Location = new System.Drawing.Point(159, 455);
            this.txtCalcularPrestaciones.Name = "txtCalcularPrestaciones";
            this.txtCalcularPrestaciones.Size = new System.Drawing.Size(183, 20);
            this.txtCalcularPrestaciones.TabIndex = 20;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(358, 391);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(183, 25);
            this.button2.TabIndex = 21;
            this.button2.Text = "Calcular Edad";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(357, 419);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(184, 25);
            this.button3.TabIndex = 22;
            this.button3.Text = "Calcular Antiguedad ";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(358, 450);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(183, 25);
            this.button4.TabIndex = 23;
            this.button4.Text = "Calcular Prestaciones ";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // lblPuntoDeExtencion
            // 
            this.lblPuntoDeExtencion.AutoSize = true;
            this.lblPuntoDeExtencion.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntoDeExtencion.Location = new System.Drawing.Point(22, 503);
            this.lblPuntoDeExtencion.Name = "lblPuntoDeExtencion";
            this.lblPuntoDeExtencion.Size = new System.Drawing.Size(137, 18);
            this.lblPuntoDeExtencion.TabIndex = 24;
            this.lblPuntoDeExtencion.Text = "Puntos de Extencion ";
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(159, 561);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(167, 25);
            this.button5.TabIndex = 25;
            this.button5.Text = "Opcion 1";
            this.button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            this.button6.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.Location = new System.Drawing.Point(332, 561);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(167, 25);
            this.button6.TabIndex = 26;
            this.button6.Text = "Opcion 2";
            this.button6.UseVisualStyleBackColor = true;
            // 
            // checkboxGenero
            // 
            this.checkboxGenero.FormattingEnabled = true;
            this.checkboxGenero.Items.AddRange(new object[] {
            "- Masculino.",
            "- Femenino.",
            "- Enfermo mental q se cree otra cosa( Otro) "});
            this.checkboxGenero.Location = new System.Drawing.Point(192, 125);
            this.checkboxGenero.Name = "checkboxGenero";
            this.checkboxGenero.Size = new System.Drawing.Size(218, 34);
            this.checkboxGenero.TabIndex = 27;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(631, 634);
            this.Controls.Add(this.checkboxGenero);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.lblPuntoDeExtencion);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.txtCalcularPrestaciones);
            this.Controls.Add(this.txtCalcularAntiguedad);
            this.Controls.Add(this.txtCalcularEdad);
            this.Controls.Add(this.lblCalculos);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtSalario);
            this.Controls.Add(this.lblSalario2);
            this.Controls.Add(this.lblSalario1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblFoto);
            this.Controls.Add(this.txtFechaDeIngreso);
            this.Controls.Add(this.txtFechaDeNacimiento);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblFechaDeIngreso);
            this.Controls.Add(this.lblFechaDeNacimiento);
            this.Controls.Add(this.lblGenero);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "OrtizOL - Sistema Manejador de Empleados ";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.Label lblFechaDeNacimiento;
        private System.Windows.Forms.Label lblFechaDeIngreso;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtFechaDeNacimiento;
        private System.Windows.Forms.TextBox txtFechaDeIngreso;
        private System.Windows.Forms.Label lblFoto;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblSalario1;
        private System.Windows.Forms.Label lblSalario2;
        private System.Windows.Forms.TextBox txtSalario;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblCalculos;
        private System.Windows.Forms.TextBox txtCalcularEdad;
        private System.Windows.Forms.TextBox txtCalcularAntiguedad;
        private System.Windows.Forms.TextBox txtCalcularPrestaciones;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label lblPuntoDeExtencion;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.CheckedListBox checkboxGenero;
    }
}

