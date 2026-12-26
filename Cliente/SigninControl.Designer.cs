namespace Cliente
{
    partial class SigninControl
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

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Signin = new System.Windows.Forms.Button();
            this.ApelidoTxtBox = new System.Windows.Forms.TextBox();
            this.ApelidoBox = new System.Windows.Forms.Label();
            this.SenhaBox = new System.Windows.Forms.Label();
            this.SenhaTxtBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Voltar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Signin
            // 
            this.Signin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Signin.Location = new System.Drawing.Point(203, 250);
            this.Signin.Name = "Signin";
            this.Signin.Size = new System.Drawing.Size(106, 61);
            this.Signin.TabIndex = 8;
            this.Signin.Text = "Signin";
            this.Signin.UseVisualStyleBackColor = true;
            this.Signin.Click += new System.EventHandler(this.Signin_Click);
            // 
            // ApelidoTxtBox
            // 
            this.ApelidoTxtBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.ApelidoTxtBox.Location = new System.Drawing.Point(149, 91);
            this.ApelidoTxtBox.Name = "ApelidoTxtBox";
            this.ApelidoTxtBox.Size = new System.Drawing.Size(197, 23);
            this.ApelidoTxtBox.TabIndex = 9;
            // 
            // ApelidoBox
            // 
            this.ApelidoBox.AutoSize = true;
            this.ApelidoBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.ApelidoBox.Location = new System.Drawing.Point(64, 94);
            this.ApelidoBox.Name = "ApelidoBox";
            this.ApelidoBox.Size = new System.Drawing.Size(59, 17);
            this.ApelidoBox.TabIndex = 10;
            this.ApelidoBox.Text = "Apelido:";
            // 
            // SenhaBox
            // 
            this.SenhaBox.AutoSize = true;
            this.SenhaBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.SenhaBox.Location = new System.Drawing.Point(64, 142);
            this.SenhaBox.Name = "SenhaBox";
            this.SenhaBox.Size = new System.Drawing.Size(53, 17);
            this.SenhaBox.TabIndex = 12;
            this.SenhaBox.Text = "Senha:";
            this.SenhaBox.Click += new System.EventHandler(this.label1_Click);
            // 
            // SenhaTxtBox
            // 
            this.SenhaTxtBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.SenhaTxtBox.Location = new System.Drawing.Point(149, 139);
            this.SenhaTxtBox.Name = "SenhaTxtBox";
            this.SenhaTxtBox.Size = new System.Drawing.Size(197, 23);
            this.SenhaTxtBox.TabIndex = 11;
            this.SenhaTxtBox.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F);
            this.label1.Location = new System.Drawing.Point(155, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 39);
            this.label1.TabIndex = 13;
            this.label1.Text = "Criar Conta";
            // 
            // Voltar
            // 
            this.Voltar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Voltar.Location = new System.Drawing.Point(416, 275);
            this.Voltar.Name = "Voltar";
            this.Voltar.Size = new System.Drawing.Size(63, 36);
            this.Voltar.TabIndex = 14;
            this.Voltar.Text = "Voltar";
            this.Voltar.UseVisualStyleBackColor = true;
            this.Voltar.Click += new System.EventHandler(this.Voltar_Click);
            // 
            // SigninControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Voltar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.SenhaBox);
            this.Controls.Add(this.SenhaTxtBox);
            this.Controls.Add(this.ApelidoBox);
            this.Controls.Add(this.ApelidoTxtBox);
            this.Controls.Add(this.Signin);
            this.Name = "SigninControl";
            this.Size = new System.Drawing.Size(512, 338);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Signin;
        private System.Windows.Forms.TextBox ApelidoTxtBox;
        private System.Windows.Forms.Label ApelidoBox;
        private System.Windows.Forms.Label SenhaBox;
        private System.Windows.Forms.TextBox SenhaTxtBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Voltar;
    }
}
