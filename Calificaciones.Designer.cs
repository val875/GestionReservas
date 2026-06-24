namespace RestauranteReservas
{
    partial class FrmCalificaciones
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCalificaciones));
            this.cboRestaurantes = new System.Windows.Forms.ComboBox();
            this.nudPuntuacion = new System.Windows.Forms.NumericUpDown();
            this.txtComentario = new System.Windows.Forms.TextBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.lblCalificaciones = new System.Windows.Forms.Label();
            this.lblRestaurantes = new System.Windows.Forms.Label();
            this.lblPuntuacion = new System.Windows.Forms.Label();
            this.lblComentario = new System.Windows.Forms.Label();
            this.pcCalificaciones = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudPuntuacion)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcCalificaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // cboRestaurantes
            // 
            this.cboRestaurantes.FormattingEnabled = true;
            this.cboRestaurantes.Location = new System.Drawing.Point(291, 108);
            this.cboRestaurantes.Name = "cboRestaurantes";
            this.cboRestaurantes.Size = new System.Drawing.Size(121, 24);
            this.cboRestaurantes.TabIndex = 0;
            // 
            // nudPuntuacion
            // 
            this.nudPuntuacion.Location = new System.Drawing.Point(291, 201);
            this.nudPuntuacion.Name = "nudPuntuacion";
            this.nudPuntuacion.Size = new System.Drawing.Size(120, 22);
            this.nudPuntuacion.TabIndex = 1;
            // 
            // txtComentario
            // 
            this.txtComentario.Location = new System.Drawing.Point(291, 303);
            this.txtComentario.Name = "txtComentario";
            this.txtComentario.Size = new System.Drawing.Size(100, 22);
            this.txtComentario.TabIndex = 2;
            // 
            // btnEnviar
            // 
            this.btnEnviar.Font = new System.Drawing.Font("Cooper Black", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnviar.Location = new System.Drawing.Point(339, 388);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(137, 38);
            this.btnEnviar.TabIndex = 3;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // lblCalificaciones
            // 
            this.lblCalificaciones.AutoSize = true;
            this.lblCalificaciones.Font = new System.Drawing.Font("Cooper Black", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCalificaciones.Location = new System.Drawing.Point(299, 28);
            this.lblCalificaciones.Name = "lblCalificaciones";
            this.lblCalificaciones.Size = new System.Drawing.Size(189, 29);
            this.lblCalificaciones.TabIndex = 4;
            this.lblCalificaciones.Text = "Calificaciones";
            // 
            // lblRestaurantes
            // 
            this.lblRestaurantes.AutoSize = true;
            this.lblRestaurantes.Font = new System.Drawing.Font("Cooper Black", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRestaurantes.Location = new System.Drawing.Point(84, 108);
            this.lblRestaurantes.Name = "lblRestaurantes";
            this.lblRestaurantes.Size = new System.Drawing.Size(167, 26);
            this.lblRestaurantes.TabIndex = 5;
            this.lblRestaurantes.Text = "Restaurantes";
            // 
            // lblPuntuacion
            // 
            this.lblPuntuacion.AutoSize = true;
            this.lblPuntuacion.Font = new System.Drawing.Font("Cooper Black", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntuacion.Location = new System.Drawing.Point(84, 197);
            this.lblPuntuacion.Name = "lblPuntuacion";
            this.lblPuntuacion.Size = new System.Drawing.Size(148, 26);
            this.lblPuntuacion.TabIndex = 6;
            this.lblPuntuacion.Text = "Puntuacion";
            // 
            // lblComentario
            // 
            this.lblComentario.AutoSize = true;
            this.lblComentario.Font = new System.Drawing.Font("Cooper Black", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComentario.Location = new System.Drawing.Point(84, 303);
            this.lblComentario.Name = "lblComentario";
            this.lblComentario.Size = new System.Drawing.Size(150, 26);
            this.lblComentario.TabIndex = 7;
            this.lblComentario.Text = "Comentario";
            // 
            // pcCalificaciones
            // 
            this.pcCalificaciones.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pcCalificaciones.BackgroundImage")));
            this.pcCalificaciones.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pcCalificaciones.Location = new System.Drawing.Point(486, 79);
            this.pcCalificaciones.Name = "pcCalificaciones";
            this.pcCalificaciones.Size = new System.Drawing.Size(291, 246);
            this.pcCalificaciones.TabIndex = 8;
            this.pcCalificaciones.TabStop = false;
            // 
            // FrmCalificaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Magenta;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pcCalificaciones);
            this.Controls.Add(this.lblComentario);
            this.Controls.Add(this.lblPuntuacion);
            this.Controls.Add(this.lblRestaurantes);
            this.Controls.Add(this.lblCalificaciones);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.txtComentario);
            this.Controls.Add(this.nudPuntuacion);
            this.Controls.Add(this.cboRestaurantes);
            this.Name = "FrmCalificaciones";
            this.Text = "Calificaciones";
            ((System.ComponentModel.ISupportInitialize)(this.nudPuntuacion)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcCalificaciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cboRestaurantes;
        private System.Windows.Forms.NumericUpDown nudPuntuacion;
        private System.Windows.Forms.TextBox txtComentario;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Label lblCalificaciones;
        private System.Windows.Forms.Label lblRestaurantes;
        private System.Windows.Forms.Label lblPuntuacion;
        private System.Windows.Forms.Label lblComentario;
        private System.Windows.Forms.PictureBox pcCalificaciones;
    }
}