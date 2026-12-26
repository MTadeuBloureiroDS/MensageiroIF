using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MensageiroIF.biblioteca;

namespace Cliente
{
    // Tela de chat.
    //
    // Fluxo de uma mensagem:
    //   1. Enviar -> o cliente monta "ENVIAR|eu|destino|data|texto" e coloca na caixa do SERVIDOR.
    //   2. O servidor (que fica em loop) valida (logado? destinatário online? texto ok?),
    //      grava no historico.txt e guarda a mensagem na caixa do destinatário.
    //   3. Este controle lê a PRÓPRIA caixa a cada 500 ms e mostra o que chegou.
    //
    // Importante: só existe UM leitor da caixa do usuário (o timer). Por isso aqui NÃO se usa
    // Conexao.EnviarComando, que esvazia a caixa e engoliria as mensagens recebidas.
    public partial class HomeControl : UserControl
    {
        private const int LIMITE_LINHA = 250;       // ServicoDeHistorico.Registrar rejeita a linha ENVIAR inteira acima disso
        private const int TIMEOUT_SEGUNDOS = 10;    // sem resposta do servidor
        private const int TICKS_ENTRE_LISTAR = 6;   // 6 x 500 ms = atualiza usuários online a cada 3 s

        private readonly Form1 _form;
        private CanalArquivo _canal;

        // Comandos enviados ao servidor que ainda não tiveram resposta (o servidor responde na ordem).
        private readonly List<Pendente> _pendentes = new List<Pendente>();
        private readonly SemaphoreSlim _envioLock = new SemaphoreSlim(1, 1);

        private readonly List<string> _online = new List<string>();
        private readonly HashSet<string> _naoLidas = new HashSet<string>();
        private readonly HashSet<string> _linhasExibidas = new HashSet<string>();

        private string _conversaCom;
        private bool _lendo;
        private bool _encerrando;
        private bool _atualizandoLista;
        private int _ticks;

        private sealed class Pendente
        {
            public string Comando { get; }
            public string Linha { get; }
            public DateTime Quando { get; }

            public Pendente(string comando, string linha)
            {
                Comando = comando;
                Linha = linha;
                Quando = DateTime.UtcNow;
            }
        }

        private sealed class ItemUsuario
        {
            public string Apelido;
            public bool Nova;
            public override string ToString() { return Nova ? Apelido + "  (nova)" : Apelido; }
        }

        public HomeControl(Form1 form)
        {
            InitializeComponent();
            _form = form;
            Disposed += (s, e) =>
            {
                tmrCaixa.Stop();
                if (_form != null) _form.FormClosing -= Form_FormClosing;
            };
        }

        private void HomeControl_Load(object sender, EventArgs e)
        {
            if (DesignMode || _form == null || string.IsNullOrEmpty(_form.Apelido))
                return;

            _canal = new CanalArquivo(Conexao.PastaCaixas, _form.Apelido);
            _form.FormClosing += Form_FormClosing;

            Status("Conectado como " + _form.Apelido, false);
            _ = EnviarComandoAsync(AnalisadorDeProtocolo.LISTAR, AnalisadorDeProtocolo.LISTAR + "|" + _form.Apelido);
            tmrCaixa.Start();
        }

        //leitura da caixa

        private async void tmrCaixa_Tick(object sender, EventArgs e)
        {
            if (_lendo || _encerrando || _canal == null) return;
            _lendo = true;
            try
            {
                List<string> linhas = await Task.Run(() => _canal.Receber());
                if (_encerrando || IsDisposed) return;

                foreach (string linha in linhas)
                    TratarLinha(linha);

                VerificarTimeout();

                _ticks++;
                if (_ticks % TICKS_ENTRE_LISTAR == 0 &&
                    !_pendentes.Any(p => p.Comando == AnalisadorDeProtocolo.LISTAR))
                {
                    _ = EnviarComandoAsync(AnalisadorDeProtocolo.LISTAR,
                        AnalisadorDeProtocolo.LISTAR + "|" + _form.Apelido);
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed) Status("Falha ao ler a caixa: " + ex.Message, true);
            }
            finally
            {
                _lendo = false;
            }
        }

        private void TratarLinha(string linha)
        {
            string[] partes = linha.Split('|');

            switch (partes[0])
            {
                case AnalisadorDeProtocolo.ENVIAR:
                    TratarMensagem(linha);
                    break;

                case AnalisadorDeProtocolo.LISTA:
                    Concluir(AnalisadorDeProtocolo.LISTAR);
                    _online.Clear();
                    _online.AddRange(partes.Skip(1).Where(n => n.Length > 0 && n != _form.Apelido));
                    RenderizarLista();
                    break;

                case AnalisadorDeProtocolo.OK:
                    Concluir(partes.Length > 1 ? partes[1] : null);
                    break;

                case AnalisadorDeProtocolo.ERRO:
                    string detalhe = linha.Split(new[] { '|' }, 3).Length == 3
                        ? linha.Split(new[] { '|' }, 3)[2]
                        : linha;
                    ConcluirComErro(detalhe);
                    break;
            }
        }

        // Resposta de sucesso do servidor ao comando mais antigo da fila.
        private void Concluir(string comando)
        {
            if (_pendentes.Count == 0) return;
            Pendente p = _pendentes[0];
            _pendentes.RemoveAt(0);

            if (p.Comando == AnalisadorDeProtocolo.ENVIAR)
            {
                // O servidor aceitou: agora sim a mensagem aparece na minha conversa.
                TratarMensagem(p.Linha);
                Status("Conectado como " + _form.Apelido, false);
            }
        }

        private void ConcluirComErro(string detalhe)
        {
            Pendente p = _pendentes.Count > 0 ? _pendentes[0] : null;
            if (p != null) _pendentes.RemoveAt(0);

            Status(detalhe, true);

            // Mensagem recusada: devolve o texto à caixa para o usuário não perder o que digitou.
            if (p != null && p.Comando == AnalisadorDeProtocolo.ENVIAR)
                RestaurarTexto(p.Linha);
        }

        private void VerificarTimeout()
        {
            if (_pendentes.Count == 0) return;
            Pendente p = _pendentes[0];
            if ((DateTime.UtcNow - p.Quando).TotalSeconds < TIMEOUT_SEGUNDOS) return;

            _pendentes.RemoveAt(0);
            Status("O servidor não respondeu. Verifique se ele está rodando.", true);
            if (p.Comando == AnalisadorDeProtocolo.ENVIAR)
                RestaurarTexto(p.Linha);
        }

        private void RestaurarTexto(string linhaEnviar)
        {
            string[] partes = linhaEnviar.Split(new[] { '|' }, 5);
            if (partes.Length == 5 && txtMensagem.Text.Length == 0)
                txtMensagem.Text = partes[4];
        }

        //mensagens

        private void TratarMensagem(string linha)
        {
            MensagemTexto msg;
            try
            {
                msg = AnalisadorDeProtocolo.Analisar(linha);
            }
            catch (ProtocoloInvalidoException)
            {
                return;
            }

            string eu = _form.Apelido;
            string autor = msg.Autor.Apelido;
            string parceiro = autor == eu ? msg.Destinatario.Apelido : autor;

            // Enquanto um HISTORICO está pendente, a mensagem pode já ter sido exibida ao vivo.
            bool carregandoHistorico = _pendentes.Any(p => p.Comando == AnalisadorDeProtocolo.HISTORICO);
            if (carregandoHistorico && _linhasExibidas.Contains(linha))
                return;

            if (parceiro == _conversaCom)
            {
                _linhasExibidas.Add(linha);
                string quem = autor == eu ? "Você" : autor;
                txtConversa.AppendText("[" + msg.Data.ToString("dd/MM HH:mm", CultureInfo.InvariantCulture) + "] "
                    + quem + ": " + msg.Texto + Environment.NewLine);
            }
            else if (autor != eu && !carregandoHistorico)
            {
                // Mensagem de outra pessoa que não está aberta: só avisa na lista.
                if (_naoLidas.Add(autor))
                    RenderizarLista();
            }
        }

        private static int LimiteDoTexto(string eu, string destino)
        {
            string prefixo = AnalisadorDeProtocolo.ENVIAR + "|" + eu + "|" + destino + "|"
                + "dd/MM/yyyy HH:mm:ss" + "|";
            return Math.Max(1, LIMITE_LINHA - prefixo.Length);
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if (_conversaCom == null) return;

            string texto = txtMensagem.Text.Replace("\r", " ").Replace("\n", " ").Trim();
            if (texto.Length == 0) return;

            string data = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
            string linha = AnalisadorDeProtocolo.ENVIAR + "|" + _form.Apelido + "|" + _conversaCom + "|" + data + "|" + texto;

            if (linha.Length > LIMITE_LINHA)
            {
                Status("Mensagem grande demais (máximo " + LimiteDoTexto(_form.Apelido, _conversaCom) + " caracteres).", true);
                return;
            }

            txtMensagem.Clear();
            txtMensagem.Focus();
            await EnviarComandoAsync(AnalisadorDeProtocolo.ENVIAR, linha);
        }

        private void txtMensagem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnEnviar.PerformClick();
            }
        }

        // Coloca o comando na caixa do servidor. O lock garante que a ordem da fila de pendentes
        // seja a mesma ordem em que as linhas foram gravadas no arquivo.
        private async Task EnviarComandoAsync(string comando, string linha)
        {
            await _envioLock.WaitAsync();
            try
            {
                Pendente p = new Pendente(comando, linha);
                _pendentes.Add(p);
                try
                {
                    await Task.Run(() => _canal.Enviar("servidor", linha));
                }
                catch
                {
                    _pendentes.Remove(p);
                    throw;
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed) Status("Falha ao falar com o servidor: " + ex.Message, true);
            }
            finally
            {
                _envioLock.Release();
            }
        }

        //lista de usuários

        private void RenderizarLista()
        {
            _atualizandoLista = true;
            try
            {
                lstUsuarios.BeginUpdate();
                lstUsuarios.Items.Clear();
                foreach (string nome in _online)
                {
                    int idx = lstUsuarios.Items.Add(new ItemUsuario { Apelido = nome, Nova = _naoLidas.Contains(nome) });
                    if (nome == _conversaCom)
                        lstUsuarios.SelectedIndex = idx;
                }
                lstUsuarios.EndUpdate();
            }
            finally
            {
                _atualizandoLista = false;
            }
            AtualizarControlesEnvio();
        }

        private void lstUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_atualizandoLista) return;
            ItemUsuario item = lstUsuarios.SelectedItem as ItemUsuario;
            if (item == null || item.Apelido == _conversaCom) return;

            _conversaCom = item.Apelido;
            _naoLidas.Remove(item.Apelido);
            txtConversa.Clear();
            _linhasExibidas.Clear();
            txtMensagem.MaxLength = LimiteDoTexto(_form.Apelido, _conversaCom);

            // O servidor devolve as mensagens trocadas entre nós (lidas do historico.txt).
            _ = EnviarComandoAsync(AnalisadorDeProtocolo.HISTORICO,
                AnalisadorDeProtocolo.HISTORICO + "|" + _form.Apelido + "|" + _conversaCom);

            RenderizarLista();
            if (txtMensagem.Enabled) txtMensagem.Focus();
        }

        private void AtualizarControlesEnvio()
        {
            bool ativo = _conversaCom != null && _online.Contains(_conversaCom);
            txtMensagem.Enabled = ativo;
            btnEnviar.Enabled = ativo;
            lblConversa.Text = _conversaCom == null
                ? "Selecione um usuário para conversar"
                : "Conversa com " + _conversaCom + (ativo ? "" : " (offline)");
        }

        //sair

        private async void btnSair_Click(object sender, EventArgs e)
        {
            btnSair.Enabled = false;
            await EncerrarSessaoAsync();
            _form.Apelido = null;
            _form.ShowControl(new LoginControl(_form));
            Dispose();
        }

        // Avisa o servidor (SAIR) e espera a resposta, para o próximo login não receber um OK|SAIR antigo.
        private async Task EncerrarSessaoAsync()
        {
            _encerrando = true;
            tmrCaixa.Stop();
            _form.FormClosing -= Form_FormClosing;

            while (_lendo) await Task.Delay(50);

            try
            {
                await Task.Run(() => _canal.Enviar("servidor", AnalisadorDeProtocolo.SAIR + "|" + _form.Apelido));

                DateTime limite = DateTime.UtcNow.AddSeconds(3);
                while (DateTime.UtcNow < limite)
                {
                    await Task.Delay(200);
                    List<string> linhas = await Task.Run(() => _canal.Receber());
                    if (linhas.Any(l => l.StartsWith("OK|SAIR") || l.StartsWith("ERRO|")))
                        break;
                }
            }
            catch
            {
                // Se não deu para avisar, o login seguinte mostra o erro do servidor.
            }
        }

        // Fechou a janela estando logado: sai do servidor, senão o apelido fica "já conectado".
        private void Form_FormClosing(object sender, FormClosingEventArgs e)
        {
            _encerrando = true;
            tmrCaixa.Stop();
            try
            {
                _canal.Enviar("servidor", AnalisadorDeProtocolo.SAIR + "|" + _form.Apelido);
            }
            catch
            {
            }
        }

        private void Status(string texto, bool erro)
        {
            lblStatus.ForeColor = erro ? Color.Firebrick : Color.DimGray;
            lblStatus.Text = texto;
        }
    }
}
