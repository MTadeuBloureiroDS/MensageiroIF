using MensageiroIF.biblioteca;

namespace Servidor
{
    public class Servidor
    {
        private readonly CanalArquivo canal;
        private readonly ProcessadorDeComandos processador;

        public Servidor(CanalArquivo canal, ProcessadorDeComandos processador)
        {
            this.canal = canal;
            this.processador = processador;
        }

        public void ProcessarComandos()
        {
            List<string> comandos = canal.Receber();

            foreach (string comando in comandos)
            {
                List<(string Destino, string Linha)> saidas = processador.Processar(comando);

                foreach (var saida in saidas)
                {
                    try
                    {
                        canal.Enviar(saida.Destino, saida.Linha);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Falha ao responder para '{saida.Destino}': {ex.Message}");
                    }
                }
            }
        }
    }
}
