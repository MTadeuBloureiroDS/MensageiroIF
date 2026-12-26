
using MensageiroIF.biblioteca;

namespace Servidor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Definindo onde os dados serão armazenados.
            string pastaDados = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Dados"
            );

            string pastaCaixas = Path.Combine(pastaDados, "Caixas");

            Directory.CreateDirectory(pastaDados);

            string caminhoContas = Path.Combine(pastaDados, "contas.txt");
            string caminhoHistorico = Path.Combine(pastaDados, "historico.txt");


            //Cria os objetos necessários da biblioteca.
            CanalArquivo canal = new CanalArquivo(
                pastaCaixas,
                "servidor"
            );

            RepositorioEmArquivo repositorio =
                new RepositorioEmArquivo(caminhoHistorico);

            ServicoDeHistorico historico =
                new ServicoDeHistorico(repositorio);

            AnalisadorLogInESignIn analisadorLogin =
                new AnalisadorLogInESignIn();


            // Cria o gerenciador de usuários.
            GerenciadorDeUsuarios usuarios =
                new GerenciadorDeUsuarios();


            //Cria o processador de comandos.
            ProcessadorDeComandos processador =
                new ProcessadorDeComandos(
                    usuarios,
                    analisadorLogin,
                    historico,
                    caminhoContas
                );


            //Cria o servidor.
            Servidor servidor = new Servidor(
                canal,
                processador
            );


            //Iniciando o servidor.
            Console.WriteLine("Servidor iniciado!");
            Console.WriteLine("Aguardando comandos...");

            while (true)
            {
                try
                {
                    servidor.ProcessarComandos();
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Erro ao acessar a caixa do servidor: {ex.Message}");
                }

                Thread.Sleep(1000);
            }
        }
    }
}
