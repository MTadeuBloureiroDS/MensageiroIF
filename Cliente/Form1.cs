using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cliente
{
    public partial class Form1 : Form
    {
        // Apelido do usuário logado (preenchido pelo LoginControl).
        public string Apelido { get; set; }

        public Form1()
        {
            InitializeComponent();
            ShowControl(new LoginControl(this));
        }

        public void ShowControl(UserControl uc)
        {
            pnlContent.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(uc);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        // Devolve a mensagem de erro, ou null se apelido e senha estão válidos.
        public static string Validar(string apelido, string senha)
        {
            if (string.IsNullOrEmpty(apelido) || !Regex.IsMatch(apelido, @"^[A-Za-z0-9_]{1,20}$", RegexOptions.CultureInvariant))
                return "O apelido deve ter de 1 a 20 caracteres: letras, números ou sublinhado.";
            if (apelido == "servidor")
                return "Esse apelido é reservado.";
            if (string.IsNullOrEmpty(senha) || !Regex.IsMatch(senha, @"^[0-9]{1,9}$", RegexOptions.CultureInvariant))
                return "A senha deve ser um número de 1 a 9 dígitos.";
            return null;
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
