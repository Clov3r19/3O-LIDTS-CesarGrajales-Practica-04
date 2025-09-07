namespace _3OLIDTS_DavidVelasco_actividad04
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
            this.LNombre = new System.Windows.Forms.Label();
            this.Lapellidos = new System.Windows.Forms.Label();
            this.Ltelefono = new System.Windows.Forms.Label();
            this.Lestatura = new System.Windows.Forms.Label();
            this.Ledad = new System.Windows.Forms.Label();
            this.gbgeneros = new System.Windows.Forms.GroupBox();
            this.rbfemenino = new System.Windows.Forms.RadioButton();
            this.rbmasculino = new System.Windows.Forms.RadioButton();
            this.btguardar = new System.Windows.Forms.Button();
            this.btlimpiar = new System.Windows.Forms.Button();
            this.tbnombre = new System.Windows.Forms.TextBox();
            this.tbestatura = new System.Windows.Forms.TextBox();
            this.tbtelefono = new System.Windows.Forms.TextBox();
            this.tbapellidos = new System.Windows.Forms.TextBox();
            this.tbedad = new System.Windows.Forms.TextBox();
            this.gbgeneros.SuspendLayout();
            this.SuspendLayout();
            // 
            // LNombre
            // 
            this.LNombre.AutoSize = true;
            this.LNombre.BackColor = System.Drawing.Color.Transparent;
            this.LNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LNombre.Location = new System.Drawing.Point(77, 15);
            this.LNombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.LNombre.Name = "LNombre";
            this.LNombre.Size = new System.Drawing.Size(50, 13);
            this.LNombre.TabIndex = 0;
            this.LNombre.Text = "Nombre";
            this.LNombre.Click += new System.EventHandler(this.LNombre_Click);
            // 
            // Lapellidos
            // 
            this.Lapellidos.AutoSize = true;
            this.Lapellidos.BackColor = System.Drawing.Color.Transparent;
            this.Lapellidos.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lapellidos.Location = new System.Drawing.Point(77, 43);
            this.Lapellidos.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lapellidos.Name = "Lapellidos";
            this.Lapellidos.Size = new System.Drawing.Size(58, 13);
            this.Lapellidos.TabIndex = 1;
            this.Lapellidos.Text = "Apellidos";
            this.Lapellidos.Click += new System.EventHandler(this.Lapellidos_Click);
            // 
            // Ltelefono
            // 
            this.Ltelefono.AutoSize = true;
            this.Ltelefono.BackColor = System.Drawing.Color.Transparent;
            this.Ltelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ltelefono.Location = new System.Drawing.Point(77, 73);
            this.Ltelefono.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Ltelefono.Name = "Ltelefono";
            this.Ltelefono.Size = new System.Drawing.Size(57, 13);
            this.Ltelefono.TabIndex = 2;
            this.Ltelefono.Text = "Telefono";
            this.Ltelefono.Click += new System.EventHandler(this.Ltelefono_Click);
            // 
            // Lestatura
            // 
            this.Lestatura.AutoSize = true;
            this.Lestatura.BackColor = System.Drawing.Color.Transparent;
            this.Lestatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lestatura.Location = new System.Drawing.Point(77, 99);
            this.Lestatura.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lestatura.Name = "Lestatura";
            this.Lestatura.Size = new System.Drawing.Size(54, 13);
            this.Lestatura.TabIndex = 3;
            this.Lestatura.Text = "Estatura";
            this.Lestatura.Click += new System.EventHandler(this.Lestatura_Click);
            // 
            // Ledad
            // 
            this.Ledad.AutoSize = true;
            this.Ledad.BackColor = System.Drawing.Color.Transparent;
            this.Ledad.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ledad.Location = new System.Drawing.Point(77, 129);
            this.Ledad.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Ledad.Name = "Ledad";
            this.Ledad.Size = new System.Drawing.Size(36, 13);
            this.Ledad.TabIndex = 4;
            this.Ledad.Text = "Edad";
            this.Ledad.Click += new System.EventHandler(this.Ledad_Click);
            // 
            // gbgeneros
            // 
            this.gbgeneros.BackColor = System.Drawing.Color.Transparent;
            this.gbgeneros.Controls.Add(this.rbfemenino);
            this.gbgeneros.Controls.Add(this.rbmasculino);
            this.gbgeneros.Location = new System.Drawing.Point(80, 174);
            this.gbgeneros.Margin = new System.Windows.Forms.Padding(2);
            this.gbgeneros.Name = "gbgeneros";
            this.gbgeneros.Padding = new System.Windows.Forms.Padding(2);
            this.gbgeneros.Size = new System.Drawing.Size(209, 81);
            this.gbgeneros.TabIndex = 5;
            this.gbgeneros.TabStop = false;
            this.gbgeneros.Text = "Genero";
            // 
            // rbfemenino
            // 
            this.rbfemenino.AutoSize = true;
            this.rbfemenino.Location = new System.Drawing.Point(114, 35);
            this.rbfemenino.Margin = new System.Windows.Forms.Padding(2);
            this.rbfemenino.Name = "rbfemenino";
            this.rbfemenino.Size = new System.Drawing.Size(71, 17);
            this.rbfemenino.TabIndex = 1;
            this.rbfemenino.TabStop = true;
            this.rbfemenino.Text = "Femenino";
            this.rbfemenino.UseVisualStyleBackColor = true;
            this.rbfemenino.CheckedChanged += new System.EventHandler(this.rbfemenino_CheckedChanged);
            // 
            // rbmasculino
            // 
            this.rbmasculino.AutoSize = true;
            this.rbmasculino.Location = new System.Drawing.Point(20, 35);
            this.rbmasculino.Margin = new System.Windows.Forms.Padding(2);
            this.rbmasculino.Name = "rbmasculino";
            this.rbmasculino.Size = new System.Drawing.Size(73, 17);
            this.rbmasculino.TabIndex = 0;
            this.rbmasculino.TabStop = true;
            this.rbmasculino.Text = "Masculino";
            this.rbmasculino.UseVisualStyleBackColor = true;
            this.rbmasculino.CheckedChanged += new System.EventHandler(this.rbmasculino_CheckedChanged);
            // 
            // btguardar
            // 
            this.btguardar.BackColor = System.Drawing.Color.PaleGreen;
            this.btguardar.Location = new System.Drawing.Point(80, 285);
            this.btguardar.Margin = new System.Windows.Forms.Padding(2);
            this.btguardar.Name = "btguardar";
            this.btguardar.Size = new System.Drawing.Size(77, 38);
            this.btguardar.TabIndex = 6;
            this.btguardar.Text = "Guardar";
            this.btguardar.UseVisualStyleBackColor = false;
            this.btguardar.Click += new System.EventHandler(this.btguardar_Click);
            // 
            // btlimpiar
            // 
            this.btlimpiar.BackColor = System.Drawing.Color.Red;
            this.btlimpiar.Location = new System.Drawing.Point(163, 285);
            this.btlimpiar.Margin = new System.Windows.Forms.Padding(2);
            this.btlimpiar.Name = "btlimpiar";
            this.btlimpiar.Size = new System.Drawing.Size(67, 38);
            this.btlimpiar.TabIndex = 7;
            this.btlimpiar.Text = "Limpiar";
            this.btlimpiar.UseVisualStyleBackColor = false;
            this.btlimpiar.Click += new System.EventHandler(this.btlimpiar_Click);
            // 
            // tbnombre
            // 
            this.tbnombre.Location = new System.Drawing.Point(154, 15);
            this.tbnombre.Margin = new System.Windows.Forms.Padding(2);
            this.tbnombre.Name = "tbnombre";
            this.tbnombre.Size = new System.Drawing.Size(76, 20);
            this.tbnombre.TabIndex = 8;
            this.tbnombre.TextChanged += new System.EventHandler(this.tbnombre_TextChanged);
            // 
            // tbestatura
            // 
            this.tbestatura.Location = new System.Drawing.Point(154, 99);
            this.tbestatura.Margin = new System.Windows.Forms.Padding(2);
            this.tbestatura.Name = "tbestatura";
            this.tbestatura.Size = new System.Drawing.Size(76, 20);
            this.tbestatura.TabIndex = 9;
            this.tbestatura.TextChanged += new System.EventHandler(this.tbestatura_TextChanged);
            // 
            // tbtelefono
            // 
            this.tbtelefono.Location = new System.Drawing.Point(154, 73);
            this.tbtelefono.Margin = new System.Windows.Forms.Padding(2);
            this.tbtelefono.Name = "tbtelefono";
            this.tbtelefono.Size = new System.Drawing.Size(76, 20);
            this.tbtelefono.TabIndex = 10;
            this.tbtelefono.TextChanged += new System.EventHandler(this.tbtelefono_TextChanged);
            // 
            // tbapellidos
            // 
            this.tbapellidos.Location = new System.Drawing.Point(154, 43);
            this.tbapellidos.Margin = new System.Windows.Forms.Padding(2);
            this.tbapellidos.Name = "tbapellidos";
            this.tbapellidos.Size = new System.Drawing.Size(76, 20);
            this.tbapellidos.TabIndex = 11;
            this.tbapellidos.TextChanged += new System.EventHandler(this.tbapellidos_TextChanged);
            // 
            // tbedad
            // 
            this.tbedad.Location = new System.Drawing.Point(154, 129);
            this.tbedad.Margin = new System.Windows.Forms.Padding(2);
            this.tbedad.Name = "tbedad";
            this.tbedad.Size = new System.Drawing.Size(76, 20);
            this.tbedad.TabIndex = 12;
            this.tbedad.TextChanged += new System.EventHandler(this.tbedad_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 445);
            this.Controls.Add(this.tbedad);
            this.Controls.Add(this.tbapellidos);
            this.Controls.Add(this.tbtelefono);
            this.Controls.Add(this.tbestatura);
            this.Controls.Add(this.tbnombre);
            this.Controls.Add(this.btlimpiar);
            this.Controls.Add(this.btguardar);
            this.Controls.Add(this.gbgeneros);
            this.Controls.Add(this.Ledad);
            this.Controls.Add(this.Lestatura);
            this.Controls.Add(this.Ltelefono);
            this.Controls.Add(this.Lapellidos);
            this.Controls.Add(this.LNombre);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbgeneros.ResumeLayout(false);
            this.gbgeneros.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LNombre;
        private System.Windows.Forms.Label Lapellidos;
        private System.Windows.Forms.Label Ltelefono;
        private System.Windows.Forms.Label Lestatura;
        private System.Windows.Forms.Label Ledad;
        private System.Windows.Forms.GroupBox gbgeneros;
        private System.Windows.Forms.Button btguardar;
        private System.Windows.Forms.Button btlimpiar;
        private System.Windows.Forms.TextBox tbnombre;
        private System.Windows.Forms.TextBox tbestatura;
        private System.Windows.Forms.TextBox tbtelefono;
        private System.Windows.Forms.TextBox tbapellidos;
        private System.Windows.Forms.TextBox tbedad;
        private System.Windows.Forms.RadioButton rbfemenino;
        private System.Windows.Forms.RadioButton rbmasculino;
    }
}

