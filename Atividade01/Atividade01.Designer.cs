namespace Atividade01
{
    partial class Atividade01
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
			this.lblNome = new System.Windows.Forms.Label();
			this.txtNome = new System.Windows.Forms.TextBox();
			this.btnSaudacao = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblNome
			// 
			this.lblNome.AutoSize = true;
			this.lblNome.Font = new System.Drawing.Font("Arial", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNome.Location = new System.Drawing.Point(236, 93);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(384, 55);
			this.lblNome.TabIndex = 0;
			this.lblNome.Text = "Digite seu nome:";
			this.lblNome.Click += new System.EventHandler(this.label1_Click);
			// 
			// txtNome
			// 
			this.txtNome.Font = new System.Drawing.Font("Arial", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtNome.Location = new System.Drawing.Point(246, 187);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(312, 39);
			this.txtNome.TabIndex = 1;
			// 
			// btnSaudacao
			// 
			this.btnSaudacao.Font = new System.Drawing.Font("Arial", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSaudacao.Location = new System.Drawing.Point(280, 260);
			this.btnSaudacao.Name = "btnSaudacao";
			this.btnSaudacao.Size = new System.Drawing.Size(235, 45);
			this.btnSaudacao.TabIndex = 2;
			this.btnSaudacao.Text = "Exibir Saudação";
			this.btnSaudacao.UseVisualStyleBackColor = true;
			this.btnSaudacao.Click += new System.EventHandler(this.btnSaudacao_Click);
			// 
			// Atividade01
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.btnSaudacao);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.lblNome);
			this.Name = "Atividade01";
			this.Text = "Atividade 01";
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Button btnSaudacao;
    }
}

