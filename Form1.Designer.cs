namespace PROYECTO_FINAL_TOTAL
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
            this.msBarraNavegacion = new System.Windows.Forms.MenuStrip();
            this.iNICIOToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mISRESERVASToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cALIFICACIONESToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sALIRToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pcLogoReserveria = new System.Windows.Forms.PictureBox();
            this.lblTexto = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pbImagen = new System.Windows.Forms.PictureBox();
            this.msBarraNavegacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcLogoReserveria)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).BeginInit();
            this.SuspendLayout();
            // 
            // msBarraNavegacion
            // 
            this.msBarraNavegacion.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("msBarraNavegacion.BackgroundImage")));
            this.msBarraNavegacion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.msBarraNavegacion.Font = new System.Drawing.Font("Cooper Black", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.msBarraNavegacion.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.msBarraNavegacion.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.iNICIOToolStripMenuItem,
            this.sALIRToolStripMenuItem});
            this.msBarraNavegacion.Location = new System.Drawing.Point(0, 0);
            this.msBarraNavegacion.Name = "msBarraNavegacion";
            this.msBarraNavegacion.Size = new System.Drawing.Size(800, 37);
            this.msBarraNavegacion.TabIndex = 12;
            this.msBarraNavegacion.Text = "msBarraNavegacion";
            // 
            // iNICIOToolStripMenuItem
            // 
            this.iNICIOToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mISRESERVASToolStripMenuItem,
            this.cAToolStripMenuItem,
            this.cALIFICACIONESToolStripMenuItem});
            this.iNICIOToolStripMenuItem.Name = "iNICIOToolStripMenuItem";
            this.iNICIOToolStripMenuItem.Size = new System.Drawing.Size(115, 33);
            this.iNICIOToolStripMenuItem.Text = "INICIO";
            // 
            // mISRESERVASToolStripMenuItem
            // 
            this.mISRESERVASToolStripMenuItem.Name = "mISRESERVASToolStripMenuItem";
            this.mISRESERVASToolStripMenuItem.Size = new System.Drawing.Size(415, 34);
            this.mISRESERVASToolStripMenuItem.Text = "RESERVAS";
            this.mISRESERVASToolStripMenuItem.Click += new System.EventHandler(this.mISRESERVASToolStripMenuItem_Click);
            // 
            // cAToolStripMenuItem
            // 
            this.cAToolStripMenuItem.Name = "cAToolStripMenuItem";
            this.cAToolStripMenuItem.Size = new System.Drawing.Size(415, 34);
            this.cAToolStripMenuItem.Text = "GESTIÓN DE RESERVAS";
            this.cAToolStripMenuItem.Click += new System.EventHandler(this.cAToolStripMenuItem_Click);
            // 
            // cALIFICACIONESToolStripMenuItem
            // 
            this.cALIFICACIONESToolStripMenuItem.Name = "cALIFICACIONESToolStripMenuItem";
            this.cALIFICACIONESToolStripMenuItem.Size = new System.Drawing.Size(415, 34);
            this.cALIFICACIONESToolStripMenuItem.Text = "CALIFICACIONES";
            this.cALIFICACIONESToolStripMenuItem.Click += new System.EventHandler(this.cALIFICACIONESToolStripMenuItem_Click_1);
            // 
            // sALIRToolStripMenuItem
            // 
            this.sALIRToolStripMenuItem.Name = "sALIRToolStripMenuItem";
            this.sALIRToolStripMenuItem.Size = new System.Drawing.Size(109, 33);
            this.sALIRToolStripMenuItem.Text = "SALIR";
            this.sALIRToolStripMenuItem.Click += new System.EventHandler(this.sALIRToolStripMenuItem_Click);
            // 
            // pcLogoReserveria
            // 
            this.pcLogoReserveria.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pcLogoReserveria.BackgroundImage")));
            this.pcLogoReserveria.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pcLogoReserveria.Location = new System.Drawing.Point(582, 0);
            this.pcLogoReserveria.Name = "pcLogoReserveria";
            this.pcLogoReserveria.Size = new System.Drawing.Size(229, 70);
            this.pcLogoReserveria.TabIndex = 13;
            this.pcLogoReserveria.TabStop = false;
            // 
            // lblTexto
            // 
            this.lblTexto.AutoSize = true;
            this.lblTexto.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTexto.Location = new System.Drawing.Point(0, 217);
            this.lblTexto.Name = "lblTexto";
            this.lblTexto.Size = new System.Drawing.Size(452, 133);
            this.lblTexto.TabIndex = 16;
            this.lblTexto.Text = resources.GetString("lblTexto.Text");
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Cooper Black", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(0, 73);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(405, 126);
            this.lblTitulo.TabIndex = 15;
            this.lblTitulo.Text = "Descubre una nueva \r\nforma de disfrutar \r\nde la gastronomía.";
            // 
            // pbImagen
            // 
            this.pbImagen.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pbImagen.BackgroundImage")));
            this.pbImagen.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbImagen.Location = new System.Drawing.Point(441, 60);
            this.pbImagen.Name = "pbImagen";
            this.pbImagen.Size = new System.Drawing.Size(435, 392);
            this.pbImagen.TabIndex = 14;
            this.pbImagen.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PapayaWhip;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTexto);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.pbImagen);
            this.Controls.Add(this.pcLogoReserveria);
            this.Controls.Add(this.msBarraNavegacion);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MainMenuStrip = this.msBarraNavegacion;
            this.Name = "Form1";
            this.msBarraNavegacion.ResumeLayout(false);
            this.msBarraNavegacion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pcLogoReserveria)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbImagen)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip msBarraNavegacion;
        private System.Windows.Forms.ToolStripMenuItem iNICIOToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mISRESERVASToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cAToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cALIFICACIONESToolStripMenuItem;
        private System.Windows.Forms.PictureBox pcLogoReserveria;
        private System.Windows.Forms.Label lblTexto;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.PictureBox pbImagen;
        private System.Windows.Forms.ToolStripMenuItem sALIRToolStripMenuItem;
    }

}

