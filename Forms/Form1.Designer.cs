namespace plicativo_Escola
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuStrip2 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.pnlmenuprincipal = new System.Windows.Forms.Panel();
            this.lblBemvindoprofessor = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // contextMenuStrip2
            // 
            this.contextMenuStrip2.Name = "contextMenuStrip2";
            this.contextMenuStrip2.Size = new System.Drawing.Size(61, 4);
            // 
            // pnlmenuprincipal
            // 
            this.pnlmenuprincipal.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlmenuprincipal.Location = new System.Drawing.Point(2, 44);
            this.pnlmenuprincipal.Name = "pnlmenuprincipal";
            this.pnlmenuprincipal.Size = new System.Drawing.Size(792, 409);
            this.pnlmenuprincipal.TabIndex = 2;
            this.pnlmenuprincipal.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // lblBemvindoprofessor
            // 
            this.lblBemvindoprofessor.AutoSize = true;
            this.lblBemvindoprofessor.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lblBemvindoprofessor.Location = new System.Drawing.Point(653, 18);
            this.lblBemvindoprofessor.Name = "lblBemvindoprofessor";
            this.lblBemvindoprofessor.Size = new System.Drawing.Size(104, 13);
            this.lblBemvindoprofessor.TabIndex = 3;
            this.lblBemvindoprofessor.Text = "Bem vindo Professor";
            this.lblBemvindoprofessor.Click += new System.EventHandler(this.lblBemvindoprofessor_Click);
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblBemvindoprofessor);
            this.Controls.Add(this.pnlmenuprincipal);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.Name = "frmPrincipal";
            this.Text = "Escola vive bem";
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip2;
        private System.Windows.Forms.Panel pnlmenuprincipal;
        private System.Windows.Forms.Label lblBemvindoprofessor;
    }
}

