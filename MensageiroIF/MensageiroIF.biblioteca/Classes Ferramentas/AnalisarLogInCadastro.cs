using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace MensageiroIF.biblioteca
{
    public class AnalisadorLogInESignIn
    {
        /*
            Essa cara que ira cuidar do login e do signin
            

            Oque ele vai fazer realmente?

            no cadastro: vai receber o apelido e a senha, verificar na lista de cadastrados se ja existe alguem com esse nome.
            se ja existir, pede pra tentar dnv, caso não de erro, ele escreve no arquivo em padrão de 'NOME//SENHA', ele vai usar o CanalArquivo
            pra ler os arquivos e verificar, e vai retornar true se o cadastro for um sucesso, e ai integra o apelido desejado no usuario atual.

            no login: vai receber também o nome e senha, e vai verificar se bate com algum que existe dentro do arquivo de cadastros, se bater, ele entra.
            Vai usar o Repositorio em arquivo pra abrir o arquivo de cadastros e verificar, se der true, ele vai integrar o nome do usuario atual
            e puxar do arquivo de historico, todas as conversas relacionadas a aquele usuario e mostrar

        */
        public bool Cadastrar(string nome, int senha, string CAMINHO)
        {
            //verificando se o nome
             if (nome == null
                || !Regex.IsMatch(nome, @"^[A-Za-z0-9_]{1,20}$")
                || nome.Equals("servidor", StringComparison.Ordinal))
            {
                throw new ApelidoInvalidoException("Apelido inválido.");
            }
            //se exitir o arquivo de cadastros
            if (File.Exists(CAMINHO))
            {
                //lê todas as linhas já separadas (sem \r e sem linha vazia no final)
                string[] contas = File.ReadAllLines(CAMINHO);
                foreach (string conta in contas)
                {
                    //pega só a parte antes do "//", que é o nome
                    string nomeSalvo = conta.Split(new[] { "//" }, StringSplitOptions.None)[0];
                    
                    //compara o apelido exatamente como foi cadastrado (Ana e ana são diferentes)
                    if (string.Equals(nomeSalvo, nome, StringComparison.Ordinal))
                    {
                        return false;
                    }
                }
            }
            //adiciona no final do arquivo (se ele não existir, é criado)// esse environment é pra pegar o metodo de separação de linha padrão do sistema de quem ta usando
            File.AppendAllText(CAMINHO, $"{nome}//{senha}" + Environment.NewLine);
            return true;
        }

        public bool Login(string nome, int senha, string CAMINHO)
        {
            //se exitir o arquivo de cadastros
            if (File.Exists(CAMINHO))
            {
                //lê todas as linhas já separadas (sem \r e sem linha vazia no final)
                string[] contas = File.ReadAllLines(CAMINHO);
                foreach (string conta in contas)
                {
                    string[] partes = conta.Split(new[] { "//" }, StringSplitOptions.None);
                    if (partes.Length == 2 &&
                        string.Equals(partes[0], nome, StringComparison.Ordinal) &&
                        int.TryParse(partes[1], out int senhaSalva) && senhaSalva == senha)
                    {
                        return true; //nome já existe, cadastro recusado
                    }
                }
            }
            throw new LogInInexistenteException("Esse login não existe.");
        }
    }
}

