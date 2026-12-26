using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MensageiroIF.biblioteca
{
    public class ApelidoInvalidoException : Exception
    {
        public ApelidoInvalidoException(string mensagem) : base(mensagem)
        {

        }
    }
}