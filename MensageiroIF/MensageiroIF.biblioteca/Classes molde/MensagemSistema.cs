using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MensageiroIF.biblioteca
{
    public class MensagemSistema : Mensagem
    {
        public MensagemSistema(string texto, Usuario autor, DateTime data, Usuario destinatario, string prefixo)
            : base(texto, autor, data, destinatario, prefixo)
        {
        }
    }
}
