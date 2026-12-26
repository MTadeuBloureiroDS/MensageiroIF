using MensageiroIF.biblioteca;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Servidor
{

    //essa classe serve pra controlar tudo sobre os usuarios, ela tem uma lista onde todos os usuarios online ficam nela
    //contendo 4 métodos:

    //adicionar: ele adiciona um usuario, verificando se ele ja n existe na lista
    //buscar: usa LINQ + expressão lambda pra verificar se existe algum valor com o mesmo apelido do que esta procurando
    //remover: ele usa outra expressão lambda pra procurar o primeiro valor que cumpre oque ele pede, que no caso é o apelido procurado
    //quando acha, ele remove se não for null
    //Listar: usa uma coleção que limita apenas para a leitura, decidi usar isso por ser o jeito mais seguro de não ser alterada depois
    public class GerenciadorDeUsuarios
    {
        private readonly List<Usuario> usuarios;

        public GerenciadorDeUsuarios()
        {
            usuarios = new List<Usuario>();
        }

        public bool Adicionar(Usuario usuario)
        {
            if (Buscar(usuario.Apelido))
                return false;

            usuarios.Add(usuario);
            return true;
        }

        public bool Buscar(string apelido)
        {
            return usuarios.Any(u => string.Equals(u.Apelido, apelido, StringComparison.Ordinal));
        }

        public bool Remover(string apelido)
        {
            Usuario? usuario = usuarios.FirstOrDefault(
                u => string.Equals(u.Apelido, apelido, StringComparison.Ordinal)
            );

            if (usuario == null)
                return false;

            usuarios.Remove(usuario);
            return true;
        }

        public IReadOnlyList<Usuario> Listar()
        {
            return usuarios.AsReadOnly();
        }
    }
}