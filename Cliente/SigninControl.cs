using System;
using System.Windows.Forms;
using MensageiroIF.biblioteca;

namespace Cliente
{
    public partial class SigninControl : UserControl
    {
        private readonly Form1 _form;
        public SigninControl(Form1 form)
        {
            InitializeComponent();
            _form = form;
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private async void Signin_Click(object sender, EventArgs e)
        {
            string apelido = ApelidoTxtBox.Text.Trim();
            string senha = SenhaTxtBox.Text.Trim();

            string erro = Form1.Validar(apelido, senha);
            if (erro != null)
            {
                MessageBox.Show(erro, "Criar conta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Signin.Enabled = false;
            try
            {
                // SIGNIN|apelido|senha
                string comando = AnalisadorDeProtocolo.SIGNIN + "|" + apelido + "|" + senha;
                string resposta = await Conexao.EnviarComando(apelido, comando);

                if (resposta == null)
                {
                    MessageBox.Show("O servidor não respondeu. Verifique se ele está rodando e se a pasta das caixas é a mesma.",
                        "Criar conta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (Conexao.EhOK(resposta, AnalisadorDeProtocolo.SIGNIN))
                {
                    MessageBox.Show("Conta criada! Agora faça o login.", "Criar conta",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _form.ShowControl(new LoginControl(_form));
                    return;
                }
                else
                {
                    MessageBox.Show(Conexao.TextoDoErro(resposta), "Criar conta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao falar com o servidor: " + ex.Message, "Criar conta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (!IsDisposed)
                Signin.Enabled = true;
        }

        private void Voltar_Click(object sender, EventArgs e)
        {
            _form.ShowControl(new LoginControl(_form));
        }
    }
}
