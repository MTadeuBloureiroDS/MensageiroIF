using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MensageiroIF.biblioteca
{
    public class ServicoDeHistorico
    {
        private readonly IRepositorioDeMensagem repo;

        public ServicoDeHistorico(IRepositorioDeMensagem repo)
        {
            this.repo = repo;
        }

        public void Registrar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new MensagemInvalidaException("A mensagem está vazia.");

            if (texto.Length > 250)
                throw new MensagemInvalidaException("A mensagem possui mais de 250 caracteres.");

            repo.Guardar(AnalisadorDeProtocolo.Analisar(texto));
        }

        // todas as mensagens
        public List<Mensagem> ObterHistorico()
        {
            return repo.Listar();
        }

        // só as que passam no filtro
        public List<Mensagem> ObterHistorico(Func<Mensagem, bool> filtro)
        {
            return repo.Listar().Where(filtro).ToList();
        }
    }
}
