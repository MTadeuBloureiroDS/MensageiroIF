namespace Cliente
{
    partial class LoginControl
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
            this.Login = new System.Windows.Forms.Button();
            this.TextoEntrar = new System.Windows.Forms.Label();
            this.Signin = new System.Windows.Forms.Button();
            this.TextoSemConta = new System.Windows.Forms.Label();
            this.SenhaBox = new System.Windows.Forms.Label();
            this.SenhaTxtBox = new System.Windows.Forms.TextBox();
            this.ApelidoBox = new System.Windows.Forms.Label();
            this.ApelidoTxtBox = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Login
            // 
            this.Login.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Login.Location = new System.Drawing.Point(39, 247);
            this.Login.Name = "Login";
            this.Login.Size = new System.Drawing.Size(106, 61);
            this.Login.TabIndex = 9;
            this.Login.Text = "Login";
            this.Login.UseVisualStyleBackColor = true;
            this.Login.Click += new System.EventHandler(this.Login_Click_1);
            // 
            // TextoEntrar
            // 
            this.TextoEntrar.AutoSize = true;
            this.TextoEntrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextoEntrar.Location = new System.Drawing.Point(192, 30);
            this.TextoEntrar.Name = "TextoEntrar";
            this.TextoEntrar.Size = new System.Drawing.Size(128, 46);
            this.TextoEntrar.TabIndex = 8;
            this.TextoEntrar.Text = "Entrar";
            // 
            // Signin
            // 
            this.Signin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Signin.Location = new System.Drawing.Point(367, 247);
            this.Signin.Name = "Signin";
            this.Signin.Size = new System.Drawing.Size(106, 61);
            this.Signin.TabIndex = 7;
            this.Signin.Text = "Signin";
            this.Signin.UseVisualStyleBackColor = true;
            this.Signin.Click += new System.EventHandler(this.Signin_Click_1);
            // 
            // TextoSemConta
            // 
            this.TextoSemConta.AutoSize = true;
            this.TextoSemConta.Location = new System.Drawing.Point(367, 231);
            this.TextoSemConta.Name = "TextoSemConta";
            this.TextoSemConta.Size = new System.Drawing.Size(106, 13);
            this.TextoSemConta.TabIndex = 10;
            this.TextoSemConta.Text = "Não tem uma conta?";
            // 
            // SenhaBox
            // 
            this.SenhaBox.AutoSize = true;
            this.SenhaBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.SenhaBox.Location = new System.Drawing.Point(115, 159);
            this.SenhaBox.Name = "SenhaBox";
            this.SenhaBox.Size = new System.Drawing.Size(53, 17);
            this.SenhaBox.TabIndex = 16;
            this.SenhaBox.Text = "Senha:";
            // 
            // SenhaTxtBox
            // 
            this.SenhaTxtBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.SenhaTxtBox.Location = new System.Drawing.Point(200, 156);
            this.SenhaTxtBox.Name = "SenhaTxtBox";
            this.SenhaTxtBox.Size = new System.Drawing.Size(197, 23);
            this.SenhaTxtBox.TabIndex = 15;
            // 
            // ApelidoBox
            // 
            this.ApelidoBox.AutoSize = true;
            this.ApelidoBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.ApelidoBox.Location = new System.Drawing.Point(115, 111);
            this.ApelidoBox.Name = "ApelidoBox";
            this.ApelidoBox.Size = new System.Drawing.Size(59, 17);
            this.ApelidoBox.TabIndex = 14;
            this.ApelidoBox.Text = "Apelido:";
            // 
            // ApelidoTxtBox
            // 
            this.ApelidoTxtBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.ApelidoTxtBox.Location = new System.Drawing.Point(200, 108);
            this.ApelidoTxtBox.Name = "ApelidoTxtBox";
            this.ApelidoTxtBox.Size = new System.Drawing.Size(197, 23);
            this.ApelidoTxtBox.TabIndex = 13;
            // 
            // LoginControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.SenhaBox);
            this.Controls.Add(this.SenhaTxtBox);
            this.Controls.Add(this.ApelidoBox);
            this.Controls.Add(this.ApelidoTxtBox);
            this.Controls.Add(this.TextoSemConta);
            this.Controls.Add(this.Login);
            this.Controls.Add(this.TextoEntrar);
            this.Controls.Add(this.Signin);
            this.Name = "LoginControl";
            this.Size = new System.Drawing.Size(512, 338);
            this.Load += new System.EventHandler(this.LoginControl_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Login;
        private System.Windows.Forms.Label TextoEntrar;
        private System.Windows.Forms.Button Signin;
        private System.Windows.Forms.Label TextoSemConta;
        private System.Windows.Forms.Label SenhaBox;
        private System.Windows.Forms.TextBox SenhaTxtBox;
        private System.Windows.Forms.Label ApelidoBox;
        private System.Windows.Forms.TextBox ApelidoTxtBox;
    }
}
