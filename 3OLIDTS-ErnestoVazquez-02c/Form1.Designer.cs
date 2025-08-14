
namespace _3OLIDTS_ErnestoVazquez_02c
{
    partial class ventanaPrin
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
            this.tbNombre = new System.Windows.Forms.TextBox();
            this.lbNombre = new System.Windows.Forms.Label();
            this.btmAceptar = new System.Windows.Forms.Button();
            this.btmCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tbNombre
            // 
            this.tbNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbNombre.Location = new System.Drawing.Point(187, 37);
            this.tbNombre.Name = "tbNombre";
            this.tbNombre.Size = new System.Drawing.Size(133, 22);
            this.tbNombre.TabIndex = 0;
            this.tbNombre.Text = "Ej. Ernesto Vazquez";
            // 
            // lbNombre
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.Location = new System.Drawing.Point(49, 37);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(62, 17);
            this.lbNombre.TabIndex = 1;
            this.lbNombre.Text = "Nombre:";
            // 
            // btmAceptar
            // 
            this.btmAceptar.ForeColor = System.Drawing.Color.Green;
            this.btmAceptar.Location = new System.Drawing.Point(52, 106);
            this.btmAceptar.Name = "btmAceptar";
            this.btmAceptar.Size = new System.Drawing.Size(75, 23);
            this.btmAceptar.TabIndex = 2;
            this.btmAceptar.Text = "Aceptar";
            this.btmAceptar.UseVisualStyleBackColor = true;
            // 
            // btmCancelar
            // 
            this.btmCancelar.ForeColor = System.Drawing.Color.Red;
            this.btmCancelar.Location = new System.Drawing.Point(245, 106);
            this.btmCancelar.Name = "btmCancelar";
            this.btmCancelar.Size = new System.Drawing.Size(75, 23);
            this.btmCancelar.TabIndex = 0;
            this.btmCancelar.Text = "Cancelar";
            this.btmCancelar.UseVisualStyleBackColor = true;
            // 
            // ventanaPrin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::_3OLIDTS_ErnestoVazquez_02c.Properties.Resources.il_570xN_2167403171_gczw;
            this.ClientSize = new System.Drawing.Size(382, 203);
            this.Controls.Add(this.btmCancelar);
            this.Controls.Add(this.btmAceptar);
            this.Controls.Add(this.lbNombre);
            this.Controls.Add(this.tbNombre);
            this.Name = "ventanaPrin";
            this.Text = "Practica 02";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbNombre;
        private System.Windows.Forms.Label lbNombre;
        private System.Windows.Forms.Button btmAceptar;
        private System.Windows.Forms.Button btmCancelar;
    }
}

