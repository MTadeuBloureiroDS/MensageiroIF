
using MensageiroIF.biblioteca;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Servidor
{
    public class ProcessadorDeComandos
    {
        private readonly GerenciadorDeUsuarios usuarios;
        private readonly AnalisadorLogInESignIn analisadorLogin;
        private readonly ServicoDeHistorico historico;
        private readonly string caminhoContas;

        public ProcessadorDeComandos(
            GerenciadorDeUsuarios usuarios,
            AnalisadorLogInESignIn analisadorLogin,
            ServicoDeHistorico historico,
            string caminhoContas)
        {
            this.usuarios = usuarios;
            this.analisadorLogin = analisadorLogin;
            this.historico = historico;
            this.caminhoContas = caminhoContas;
        }

        // Cada item representa: destinatário e linha a enviar.
        public List<(string Destino, string Linha)> Processar(string mensagem)
        {
            var saidas = new List<(string Destino, string Linha)>();

            // Será preenchido depois que o protocolo for validado.
            string? destinoResposta = null;

            try
            {
                string comando = AnalisadorDeProtocolo.Comando(mensagem);

                // Valida o formato geral do comando.
                string padrao = AnalisadorDeProtocolo.ObterPadrao(comando);

                if (!Regex.IsMatch(mensagem, padrao, RegexOptions.CultureInvariant))
                {
                    throw new ProtocoloInvalidoException(
                        "Formato do comando inválido."
                    );
                }

                // Todos os comandos possuem o apelido do solicitante
                // na segunda posição do protocolo.
                destinoResposta = mensagem.Split('|')[1];

                switch (comando)
                {
                    case AnalisadorDeProtocolo.LOGIN:
                        ProcessarLogin(mensagem, saidas);
                        break;

                    case AnalisadorDeProtocolo.SIGNIN:
                        ProcessarSignin(mensagem, saidas);
                        break;

                    case AnalisadorDeProtocolo.LISTAR:
                        ProcessarListar(mensagem, saidas);
                        break;

                    case AnalisadorDeProtocolo.ENVIAR:
                        ProcessarEnviar(mensagem, saidas);
                        break;

                    case AnalisadorDeProtocolo.HISTORICO:
                        ProcessarHistorico(mensagem, saidas);
                        break;

                    case AnalisadorDeProtocolo.SAIR:
                        ProcessarSair(mensagem, saidas);
                        break;
                }
            }
            catch (ProtocoloInvalidoException ex)
            {
                AdicionarErro(
                    saidas,
                    destinoResposta,
                    "PROTOCOLO_INVALIDO",
                    ex.Message
                );
            }
            catch (ApelidoInvalidoException ex)
            {
                AdicionarErro(
                    saidas,
                    destinoResposta,
                    "APELIDO_INVALIDO",
                    ex.Message
                );
            }
            catch (LogInInexistenteException ex)
            {
                AdicionarErro(
                    saidas,
                    destinoResposta,
                    "LOGIN_INVALIDO",
                    ex.Message
                );
            }
            catch (MensagemInvalidaException ex)
            {
                AdicionarErro(
                    saidas,
                    destinoResposta,
                    "MENSAGEM_INVALIDA",
                    ex.Message
                );
            }
            catch (Exception)
            {
                AdicionarErro(
                    saidas,
                    destinoResposta,
                    "ERRO_INTERNO",
                    "Não foi possível processar o comando."
                );
            }

            return saidas;
        }
        private void AdicionarErro(
            List<(string Destino, string Linha)> saidas,
            string? destino,
            string codigo,
            string mensagem)
        {
            // Se não conseguimos identificar o cliente com segurança,
            // não enviamos uma resposta para um destino desconhecido.
            if (string.IsNullOrWhiteSpace(destino))
                return;

            saidas.Add((
                destino,
                AnalisadorDeProtocolo.MontarErro(codigo, mensagem)
            ));
        }

        private void ProcessarLogin(
            string mensagem,
            List<(string Destino, string Linha)> saidas)
        {
            string[] partes = mensagem.Split('|');

            string apelido = partes[1];

            if (usuarios.Buscar(apelido))
            {
                saidas.Add((
                    apelido,
                    AnalisadorDeProtocolo.MontarErro(
                        "JA_ONLINE", "Esse usuário já está conectado."
                    )
                ));

                return;
            }

            int senha = int.Parse(partes[2]);

            bool valido = analisadorLogin.Login(
                apelido, senha, caminhoContas
            );

            if (!valido)
                return;

            usuarios.Adicionar(new Usuario(apelido));

            saidas.Add((
                apelido,
                AnalisadorDeProtocolo.MontarOK("LOGIN")
            ));
        }

        private void ProcessarSignin(
            string mensagem,
            List<(string Destino, string Linha)> saidas)
        {
            string[] partes = mensagem.Split('|');

            string apelido = partes[1];
            int senha = int.Parse(partes[2]);

            bool cadastrado = analisadorLogin.Cadastrar(
                apelido, senha, caminhoContas
            );

            if (!cadastrado)
            {
                saidas.Add((
                    apelido,
                    AnalisadorDeProtocolo.MontarErro(
                        "APELIDO_EXISTENTE", "Esse apelido já está cadastrado."
                    )
                ));

                return;
            }

            saidas.Add((
                apelido,
                AnalisadorDeProtocolo.MontarOK("SIGNIN")
            ));
        }

        private void ProcessarListar(
            string mensagem,
            List<(string Destino, string Linha)> saidas)
        {
            string[] partes = mensagem.Split('|');
            string solicitante = partes[1];

            if (!usuarios.Buscar(solicitante))
            {
                saidas.Add((
                    solicitante,
                    AnalisadorDeProtocolo.MontarErro(
                        "NAO_LOGADO", "Você precisa estar conectado."
                    )
                ));

                return;
            }

            List<string> apelidos = usuarios.Listar()
                .Select(u => u.Apelido)
                .ToList();

            saidas.Add((
                solicitante,
                AnalisadorDeProtocolo.MontarLista(apelidos)
            ));
        }

        private void ProcessarEnviar(
            string mensagem,
            List<(string Destino, string Linha)> saidas)
        {
            string[] partes = mensagem.Split('|', 5);

            string remetente = partes[1];
            string destinatario = partes[2];

            if (!usuarios.Buscar(remetente))
            {
                saidas.Add((
                    remetente,
                    AnalisadorDeProtocolo.MontarErro(
                        "NAO_LOGADO", "Você precisa estar conectado."
                    )
                ));

                return;
            }

            if (!usuarios.Buscar(destinatario))
            {
                saidas.Add((
                    remetente,
                    AnalisadorDeProtocolo.MontarErro(
                        "DESTINATARIO_OFFLINE",
                        "O destinatário não está conectado."
                    )
                ));

                return;
            }

            // O protocolo usa uma mensagem por linha de arquivo. Quebras de linha
            // no corpo dividiriam uma única mensagem em vários comandos.
            if (partes[4].Contains('\r') || partes[4].Contains('\n'))
            {
                saidas.Add((remetente, AnalisadorDeProtocolo.MontarErro(
                    "MENSAGEM_INVALIDA", "A mensagem não pode conter quebras de linha.")));
                return;
            }

            // Registra antes de encaminhar.
            historico.Registrar(mensagem);

            saidas.Add((
                destinatario,
                mensagem
            ));

            saidas.Add((
                remetente,
                AnalisadorDeProtocolo.MontarOK("ENVIAR")
            ));
        }

        private void ProcessarHistorico(
            string mensagem,
            List<(string Destino, string Linha)> saidas)
        {
            string[] partes = mensagem.Split('|');

            string solicitante = partes[1];
            string outroUsuario = partes[2];

            if (!usuarios.Buscar(solicitante))
            {
                saidas.Add((
                    solicitante,
                    AnalisadorDeProtocolo.MontarErro(
                        "NAO_LOGADO", "Você precisa estar conectado."
                    )
                ));

                return;
            }

            var mensagens = historico.ObterHistorico(m =>
                (string.Equals(m.Autor.Apelido, solicitante, StringComparison.Ordinal) &&
                 string.Equals(m.Destinatario.Apelido, outroUsuario, StringComparison.Ordinal))
                ||
                (string.Equals(m.Autor.Apelido, outroUsuario, StringComparison.Ordinal) &&
                 string.Equals(m.Destinatario.Apelido, solicitante, StringComparison.Ordinal))
            );

            foreach (Mensagem msg in mensagens)
            {
                string linha =
                    $"ENVIAR|{msg.Autor.Apelido}|{msg.Destinatario.Apelido}|" +
                    $"{msg.Data.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)}|" +
                    $"{msg.Texto}";

                saidas.Add((
                    solicitante,
                    linha
                ));
            }

            saidas.Add((
                solicitante,
                AnalisadorDeProtocolo.MontarOK("HISTORICO")
            ));
        }

        private void ProcessarSair(
            string mensagem,
            List<(string Destino, string Linha)> saidas)
        {
            string[] partes = mensagem.Split('|');
            string apelido = partes[1];

            bool removido = usuarios.Remover(apelido);

            if (!removido)
            {
                saidas.Add((
                    apelido,
                    AnalisadorDeProtocolo.MontarErro(
                        "NAO_ONLINE", "Esse usuário não está conectado."
                    )
                ));

                return;
            }

            saidas.Add((
                apelido,
                AnalisadorDeProtocolo.MontarOK("SAIR")
            ));
        }
    }
}
