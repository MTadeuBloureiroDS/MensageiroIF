using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using MensageiroIF.biblioteca;

namespace Cliente
{
    // Ponte entre as telas e o servidor: escreve o comando na caixa do servidor
    // e espera a resposta na caixa do próprio usuário (usa o CanalArquivo da biblioteca).
    public static class Conexao
    {
        // Precisa ser a MESMA pasta que o servidor usa (<pasta onde o servidor roda>/Dados/Caixas).
        // Por padrão assume Cliente\bin\Debug -> raiz da solução\Dados\Caixas.
        // Para outro lugar, defina a variável de ambiente MENSAGEIRO_CAIXAS ou troque aqui.
        public static string PastaCaixas =
            Environment.GetEnvironmentVariable("MENSAGEIRO_CAIXAS")
            ?? Path.GetFullPath(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Dados", "Caixas"));

        // Envia o comando ao servidor e devolve a primeira resposta (OK|... ou ERRO|...).
        // Devolve null se o servidor não responder dentro do tempo limite.
        public static async Task<string> EnviarComando(string apelido, string comando, int timeoutMs = 6000)
        {
            CanalArquivo canal = new CanalArquivo(PastaCaixas, apelido);

            // Descarta respostas antigas que sobraram na caixa.
            await Task.Run(() => canal.Receber());
            await Task.Run(() => canal.Enviar("servidor", comando));

            DateTime limite = DateTime.UtcNow.AddMilliseconds(timeoutMs);
            while (DateTime.UtcNow < limite)
            {
                await Task.Delay(200);
                List<string> linhas = await Task.Run(() => canal.Receber());
                foreach (string linha in linhas)
                {
                    if (linha.StartsWith("OK|") || linha.StartsWith("ERRO|"))
                        return linha;
                }
            }
            return null;
        }

        public static bool EhOK(string resposta, string comando)
        {
            return resposta == AnalisadorDeProtocolo.MontarOK(comando);
        }

        // "ERRO|CODIGO|detalhe" -> "detalhe"
        public static string TextoDoErro(string resposta)
        {
            string[] partes = resposta.Split(new[] { '|' }, 3);
            return partes.Length == 3 ? partes[2] : resposta;
        }
    }
}
