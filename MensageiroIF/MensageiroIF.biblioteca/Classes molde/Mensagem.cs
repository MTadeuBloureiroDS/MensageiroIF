using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MensageiroIF.biblioteca
{
    public abstract class Mensagem
    {
        public DateTime Data { get; }
        public Usuario Destinatario { get; }
        public string Texto { get; }
        public Usuario Autor { get; }
        public string Prefixo { get; }

        protected Mensagem(string texto, Usuario autor, DateTime data, Usuario destinatario, string prefixo)
        {
            Texto = texto;
            Autor = autor;
            Destinatario = destinatario;
            Data = data;
            Prefixo = prefixo;
        }

        public override string ToString()
        {
            return Autor.Apelido + ": " + Texto;
        }
    }
}
