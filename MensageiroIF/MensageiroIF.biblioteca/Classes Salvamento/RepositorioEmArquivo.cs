using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;


namespace MensageiroIF.biblioteca
{

    /*
        mudei a estrutura desse repositorio, ele era o Salvamento antes, mudei o jeito de salvamento e coloquei ele como o
        repositório em arquivo, antes ele ja usava o servico histórico dentro, agora eu generalizei tudo usando apenas mensagens
        pra se adequar ao oque a interface pedia, então quando precisar usar o repositório em arquivo, terá que fazer um laço
        de repetição pra cada mensagem dentro do histórico.

    */

    public class RepositorioEmArquivo : IRepositorioDeMensagem
    {
        private readonly string caminho;

        public RepositorioEmArquivo(string caminho)
        {
            this.caminho = caminho;
        }

        //adiciona UMA mensagem no final do arquivo (sem apagar as que já estão lá)
        public void Guardar(Mensagem mensagem)
        {
            string linha = $"ENVIAR|{mensagem.Autor}|{mensagem.Destinatario}|{mensagem.Data.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)}|{mensagem.Texto}";
            File.AppendAllText(caminho, linha + Environment.NewLine);
        }

        //lê o arquivo e devolve todas as mensagens numa lista
        public List<Mensagem> Listar()
        {
            List<Mensagem> mensagens = new List<Mensagem>();
            if (File.Exists(caminho))
            {
                //ReadAllLines já separa por linha, sem \r e sem linha vazia no final
                foreach (string linha in File.ReadAllLines(caminho))
                {
                    if (!string.IsNullOrWhiteSpace(linha))
                    {
                        mensagens.Add(AnalisadorDeProtocolo.Analisar(linha));
                    }
                }
            }
            return mensagens;
        }
    }
}
