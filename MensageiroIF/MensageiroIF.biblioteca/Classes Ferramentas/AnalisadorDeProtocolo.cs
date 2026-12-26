using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Globalization;

namespace MensageiroIF.biblioteca
{
    public class AnalisadorDeProtocolo
    {
        
        #region COMANDOS:
            /*
                Coloquei tudo como constante, pra evitar qualquer mudança
            */
            public const string LOGIN = "LOGIN";
            public const string SIGNIN = "SIGNIN";
            public const string LISTAR = "LISTAR";
            public const string ENVIAR = "ENVIAR";
            public const string HISTORICO = "HISTORICO";
            public const string SAIR = "SAIR";
            public const string OK = "OK";
            public const string LISTA = "LISTA";
            public const string ERRO = "ERRO";
            
        #endregion
        static public string MontarOK(string comando)
        {
            return $"{OK}|{comando}";
        }

        static public string MontarErro(string codigo, string detalhe)
        {
            return $"{ERRO}|{codigo}|{detalhe}";
        }
        static public string MontarLista(List<string> apelidos)
        {
            if (apelidos.Count == 0)
            {
                return LISTA; // ninguém on-line: só "LISTA"
            }
            return $"{LISTA}|{string.Join("|", apelidos)}";
        }
        static public string Comando(string mensagem)
        {
            
            string comando = mensagem.Split(new[] { '|' }, 5)[0];
            return comando;
        }
        static public string ObterPadrao(string comando)
        {
            switch (comando)
            {
                case LOGIN:
                    return @"^LOGIN\|[A-Za-z0-9_]{1,20}\|\d{1,9}$";
                case SIGNIN:
                    return @"^SIGNIN\|[A-Za-z0-9_]{1,20}\|\d{1,9}$";
                case LISTAR:
                    return @"^LISTAR\|[A-Za-z0-9_]{1,20}$";
                case ENVIAR:
                    return @"^ENVIAR\|[A-Za-z0-9_]{1,20}\|[A-Za-z0-9_]{1,20}\|\d{2}/\d{2}/\d{4} \d{2}:\d{2}:\d{2}\|[^\r\n]*$";
                case HISTORICO:
                    return @"^HISTORICO\|[A-Za-z0-9_]{1,20}\|[A-Za-z0-9_]{1,20}$";
                case SAIR:
                    return @"^SAIR\|[A-Za-z0-9_]{1,20}$";
                case OK:
                    return @"^OK\|[A-Z]+$";
                case LISTA:
                    return @"^LISTA(\|[^\|]+)*$";
                case ERRO:
                    return @"^ERRO\|[A-Z_]+\|.*$";
                default:
                    throw new ProtocoloInvalidoException("Comando desconhecido.");
            }
        }
        static public MensagemTexto Analisar(string mensagem)
        {
            if (mensagem == null)
                throw new ProtocoloInvalidoException("Mensagem não informada.");

            DateTime data;
            if (!Regex.IsMatch(mensagem, ObterPadrao(ENVIAR), RegexOptions.CultureInvariant))
            {
                throw new ProtocoloInvalidoException("Mensagem não esta no modelo esperado");
            }

            string[] mensagem_cortada = mensagem.Split(new[] { '|' }, 5);
            if (!DateTime.TryParseExact(mensagem_cortada[3], "dd/MM/yyyy HH:mm:ss",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out data))
                throw new ProtocoloInvalidoException("Data da mensagem inválida.");
            Usuario autor = new Usuario(mensagem_cortada[1]);
            Usuario destinatario = new Usuario(mensagem_cortada[2]);
            return new MensagemTexto(mensagem_cortada[4], autor, data, destinatario, mensagem_cortada[0]);

        }
    }
}
