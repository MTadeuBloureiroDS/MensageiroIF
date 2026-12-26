using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace MensageiroIF.biblioteca
{
    public class RepositorioEmMemoria : IRepositorioDeMensagem
    {
        private readonly List<Mensagem> mensagens = new List<Mensagem>();

        public void Guardar(Mensagem mensagem)
        {
            mensagens.Add(mensagem);
        }

        public List<Mensagem> Listar()
        {
            return new List<Mensagem>(mensagens);
        }
    }
}
