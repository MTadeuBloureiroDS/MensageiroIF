using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MensageiroIF.biblioteca
{
    public class LogInInexistenteException : Exception
    {
        public LogInInexistenteException(string mensagem) : base(mensagem)
        {

        }
    }
}
