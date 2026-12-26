using System;
using System.Windows.Forms;
using MensageiroIF.biblioteca;

namespace Cliente
{
    public partial class LoginControl : UserControl
    {
        private readonly Form1 _form;
        public LoginControl(Form1 form)
        {
            InitializeComponent();
            _form = form;
        }
        private void Signin_Click_1(object sender, EventArgs e)
        {
            _form.ShowControl(new SigninControl(_form));
        }
        private void LoginControl_Load(object sender, EventArgs e)
        {

        }

        private async void Login_Click_1(object sender, EventArgs e)
        {
            string apelido = ApelidoTxtBox.Text.Trim();
            string senha = SenhaTxtBox.Text.Trim();

            string erro = Form1.Validar(apelido, senha);
            if (erro != null)
            {
                MessageBox.Show(erro, "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Login.Enabled = false;
            Signin.Enabled = false;
            try
            {
                // LOGIN|apelido|senha
                string comando = AnalisadorDeProtocolo.LOGIN + "|" + apelido + "|" + senha;
                string resposta = await Conexao.EnviarComando(apelido, comando);

                if (resposta == null)
                {
                    MessageBox.Show("O servidor não respondeu. Verifique se ele está rodando e se a pasta das caixas é a mesma.",
                        "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (Conexao.EhOK(resposta, AnalisadorDeProtocolo.LOGIN))
                {
                    _form.Apelido = apelido;
                    _form.ShowControl(new HomeControl(_form));
                    return;
                }
                else
                {
                    MessageBox.Show(Conexao.TextoDoErro(resposta), "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha ao falar com o servidor: " + ex.Message, "Login",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (!IsDisposed)
            {
                Login.Enabled = true;
                Signin.Enabled = true;
            }
        }
    }
}
