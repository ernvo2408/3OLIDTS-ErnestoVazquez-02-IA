
namespace _3OLIDTS_ErnestoVazquez_02_IA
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
            this.btSaludo = new System.Windows.Forms.Button();
            this.lbaviso = new System.Windows.Forms.Label();
            this.tbnombre = new System.Windows.Forms.TextBox();
            this.btCancelar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btSaludo
            // 
            this.btSaludo.Location = new System.Drawing.Point(149, 186);
            this.btSaludo.Name = "btSaludo";
            this.btSaludo.Size = new System.Drawing.Size(75, 23);
            this.btSaludo.TabIndex = 0;
            this.btSaludo.Text = "Aceptar";
            this.btSaludo.UseVisualStyleBackColor = true;
            this.btSaludo.Click += new System.EventHandler(this.btSaludo_Click);
            // 
            // lbaviso
            // 
            this.lbaviso.AutoSize = true;
            this.lbaviso.Location = new System.Drawing.Point(146, 121);
            this.lbaviso.Name = "lbaviso";
            this.lbaviso.Size = new System.Drawing.Size(46, 17);
            this.lbaviso.TabIndex = 1;
            this.lbaviso.Text = "Ingrese su nombre:";
            this.lbaviso.Click += new System.EventHandler(this.lbaviso_Click);
            // 
            // tbnombre
            // 
            this.tbnombre.Location = new System.Drawing.Point(330, 121);
            this.tbnombre.Name = "tbnombre";
            this.tbnombre.Size = new System.Drawing.Size(100, 22);
            this.tbnombre.TabIndex = 2;
            this.tbnombre.TextChanged += new System.EventHandler(this.tbnombre_TextChanged);
            this.tbnombre.Text = "";
            // 
            // btCancelar
            // 
            this.btCancelar.Location = new System.Drawing.Point(330, 185);
            this.btCancelar.Name = "btCancelar";
            this.btCancelar.Size = new System.Drawing.Size(75, 23);
            this.btCancelar.TabIndex = 3;
            this.btCancelar.Text = "Cancelar";
            this.btCancelar.UseVisualStyleBackColor = true;
            this.btCancelar.Click += new System.EventHandler(this.btCancelar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btCancelar);
            this.Controls.Add(this.tbnombre);
            this.Controls.Add(this.lbaviso);
            this.Controls.Add(this.btSaludo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btSaludo;
        private System.Windows.Forms.Label lbaviso;
        private System.Windows.Forms.TextBox tbnombre;
        private System.Windows.Forms.Button btCancelar;
    }
}

