namespace Cliente
{
    partial class HomeControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlEsquerda = new System.Windows.Forms.Panel();
            this.lstUsuarios = new System.Windows.Forms.ListBox();
            this.lblOnline = new System.Windows.Forms.Label();
            this.btnSair = new System.Windows.Forms.Button();
            this.pnlDireita = new System.Windows.Forms.Panel();
            this.txtConversa = new System.Windows.Forms.TextBox();
            this.pnlEnvio = new System.Windows.Forms.Panel();
            this.txtMensagem = new System.Windows.Forms.TextBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.lblConversa = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.tmrCaixa = new System.Windows.Forms.Timer(this.components);
            this.pnlEsquerda.SuspendLayout();
            this.pnlDireita.SuspendLayout();
            this.pnlEnvio.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlEsquerda
            // 
            this.pnlEsquerda.Controls.Add(this.lstUsuarios);
            this.pnlEsquerda.Controls.Add(this.lblOnline);
            this.pnlEsquerda.Controls.Add(this.btnSair);
            this.pnlEsquerda.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlEsquerda.Location = new System.Drawing.Point(0, 0);
            this.pnlEsquerda.Name = "pnlEsquerda";
            this.pnlEsquerda.Padding = new System.Windows.Forms.Padding(8);
            this.pnlEsquerda.Size = new System.Drawing.Size(180, 338);
            this.pnlEsquerda.TabIndex = 0;
            // 
            // lstUsuarios
            // 
            this.lstUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstUsuarios.FormattingEnabled = true;
            this.lstUsuarios.IntegralHeight = false;
            this.lstUsuarios.Location = new System.Drawing.Point(8, 28);
            this.lstUsuarios.Name = "lstUsuarios";
            this.lstUsuarios.Size = new System.Drawing.Size(164, 272);
            this.lstUsuarios.TabIndex = 0;
            this.lstUsuarios.SelectedIndexChanged += new System.EventHandler(this.lstUsuarios_SelectedIndexChanged);
            // 
            // lblOnline
            // 
            this.lblOnline.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOnline.Location = new System.Drawing.Point(8, 8);
            this.lblOnline.Name = "lblOnline";
            this.lblOnline.Size = new System.Drawing.Size(164, 20);
            this.lblOnline.TabIndex = 1;
            this.lblOnline.Text = "Usuários online";
            this.lblOnline.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSair
            // 
            this.btnSair.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnSair.Location = new System.Drawing.Point(8, 300);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(164, 30);
            this.btnSair.TabIndex = 2;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = true;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // pnlDireita
            // 
            this.pnlDireita.Controls.Add(this.txtConversa);
            this.pnlDireita.Controls.Add(this.pnlEnvio);
            this.pnlDireita.Controls.Add(this.lblConversa);
            this.pnlDireita.Controls.Add(this.lblStatus);
            this.pnlDireita.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDireita.Location = new System.Drawing.Point(180, 0);
            this.pnlDireita.Name = "pnlDireita";
            this.pnlDireita.Padding = new System.Windows.Forms.Padding(0, 8, 8, 8);
            this.pnlDireita.Size = new System.Drawing.Size(332, 338);
            this.pnlDireita.TabIndex = 1;
            // 
            // txtConversa
            // 
            this.txtConversa.BackColor = System.Drawing.SystemColors.Window;
            this.txtConversa.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConversa.Location = new System.Drawing.Point(0, 28);
            this.txtConversa.Multiline = true;
            this.txtConversa.Name = "txtConversa";
            this.txtConversa.ReadOnly = true;
            this.txtConversa.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtConversa.Size = new System.Drawing.Size(324, 252);
            this.txtConversa.TabIndex = 0;
            // 
            // pnlEnvio
            // 
            this.pnlEnvio.Controls.Add(this.txtMensagem);
            this.pnlEnvio.Controls.Add(this.btnEnviar);
            this.pnlEnvio.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlEnvio.Location = new System.Drawing.Point(0, 280);
            this.pnlEnvio.Name = "pnlEnvio";
            this.pnlEnvio.Size = new System.Drawing.Size(324, 32);
            this.pnlEnvio.TabIndex = 1;
            // 
            // txtMensagem
            // 
            this.txtMensagem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMensagem.Enabled = false;
            this.txtMensagem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtMensagem.Location = new System.Drawing.Point(0, 0);
            this.txtMensagem.Name = "txtMensagem";
            this.txtMensagem.Size = new System.Drawing.Size(244, 23);
            this.txtMensagem.TabIndex = 0;
            this.txtMensagem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMensagem_KeyDown);
            // 
            // btnEnviar
            // 
            this.btnEnviar.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnEnviar.Enabled = false;
            this.btnEnviar.Location = new System.Drawing.Point(244, 0);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(80, 32);
            this.btnEnviar.TabIndex = 1;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // lblConversa
            // 
            this.lblConversa.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblConversa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblConversa.Location = new System.Drawing.Point(0, 8);
            this.lblConversa.Name = "lblConversa";
            this.lblConversa.Size = new System.Drawing.Size(324, 20);
            this.lblConversa.TabIndex = 2;
            this.lblConversa.Text = "Selecione um usuário para conversar";
            this.lblConversa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(0, 312);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(324, 18);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tmrCaixa
            // 
            this.tmrCaixa.Interval = 500;
            this.tmrCaixa.Tick += new System.EventHandler(this.tmrCaixa_Tick);
            // 
            // HomeControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlDireita);
            this.Controls.Add(this.pnlEsquerda);
            this.Name = "HomeControl";
            this.Size = new System.Drawing.Size(512, 338);
            this.Load += new System.EventHandler(this.HomeControl_Load);
            this.pnlEsquerda.ResumeLayout(false);
            this.pnlDireita.ResumeLayout(false);
            this.pnlDireita.PerformLayout();
            this.pnlEnvio.ResumeLayout(false);
            this.pnlEnvio.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEsquerda;
        private System.Windows.Forms.ListBox lstUsuarios;
        private System.Windows.Forms.Label lblOnline;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Panel pnlDireita;
        private System.Windows.Forms.TextBox txtConversa;
        private System.Windows.Forms.Panel pnlEnvio;
        private System.Windows.Forms.TextBox txtMensagem;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Label lblConversa;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer tmrCaixa;
    }
}
