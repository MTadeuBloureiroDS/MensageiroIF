using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MensageiroIF.biblioteca
{
    public class Usuario
    {
        public string Apelido { get; }

        public Usuario(string apelido)
        {
            Apelido = apelido;
        }

        public override string ToString()
        {
            return Apelido;
        }
    }
}