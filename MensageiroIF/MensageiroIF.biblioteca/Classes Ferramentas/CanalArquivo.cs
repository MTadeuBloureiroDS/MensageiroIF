using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace MensageiroIF.biblioteca
{
    public class CanalArquivo : ICanalDeComunicacao
    {
        private readonly string pasta;
        private readonly string dono;

        public CanalArquivo(string pasta, string dono)
        {
            if (string.IsNullOrWhiteSpace(pasta))
                throw new ArgumentException("A pasta das caixas não foi informada.", nameof(pasta));

            ValidarApelido(dono);
            this.pasta = Path.GetFullPath(pasta);
            this.dono = dono;
            Directory.CreateDirectory(this.pasta);
        }

        private static void ValidarApelido(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome) ||
                !Regex.IsMatch(nome, @"^[A-Za-z0-9_]{1,20}$"))
                throw new ApelidoInvalidoException("Apelido inválido para uma caixa de mensagens.");
        }

        private string CaminhoDaCaixa(string nome)
        {
            ValidarApelido(nome);
            return Path.Combine(pasta, $"caixa_{nome}.txt");
        }

        // FileShare.None coordena também processos diferentes: leitor e escritor
        // não conseguem acessar a mesma caixa simultaneamente.
        private static FileStream AbrirComBloqueio(string caminho)
        {
            for (int tentativa = 0; ; tentativa++)
            {
                try
                {
                    return new FileStream(caminho, FileMode.OpenOrCreate,
                        FileAccess.ReadWrite, FileShare.None);
                }
                catch (IOException) when (tentativa < 50)
                {
                    Thread.Sleep(20);
                }
            }
        }

        public void Enviar(string destino, string linha)
        {
            if (linha == null)
                throw new ArgumentNullException(nameof(linha));

            string caminho = CaminhoDaCaixa(destino);
            using (FileStream arquivo = AbrirComBloqueio(caminho))
            {
                arquivo.Seek(0, SeekOrigin.End);
                using (var escritor = new StreamWriter(arquivo, new UTF8Encoding(false), 1024, true))
                {
                    escritor.WriteLine(linha);
                    escritor.Flush();
                }
                arquivo.Flush(true);
            }
        }

        public List<string> Receber()
        {
            List<string> linhas = new List<string>();
            string caminho = CaminhoDaCaixa(dono);

            using (FileStream arquivo = AbrirComBloqueio(caminho))
            {
                arquivo.Position = 0;
                using (var leitor = new StreamReader(arquivo, Encoding.UTF8, true, 1024, true))
                {
                    string? linha;
                    while ((linha = leitor.ReadLine()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(linha))
                            linhas.Add(linha);
                    }
                }

                // O arquivo só é limpo enquanto o bloqueio exclusivo continua ativo.
                arquivo.SetLength(0);
                arquivo.Flush(true);
            }

            return linhas;
        }
    }
}
