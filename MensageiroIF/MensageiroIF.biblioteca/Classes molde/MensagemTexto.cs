using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MensageiroIF.biblioteca
{
    public class MensagemTexto : Mensagem
    {
        
        public MensagemTexto(string texto, Usuario autor, DateTime data, Usuario destinatario, string prefixo) : base(texto, autor, data, destinatario, prefixo)
        {
            
        }

        public override string ToString()
        {
            return $"{Prefixo}; De {Autor}, para {Destinatario}; Data: {Data}\n Texto: {Texto}";
        }
    }
}
