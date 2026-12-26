using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MensageiroIF.biblioteca
{
    public interface IRepositorioDeMensagem
    {
        void Guardar(Mensagem mensagem);
        List<Mensagem> Listar();
    }
}