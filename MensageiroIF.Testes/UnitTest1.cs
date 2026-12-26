using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using MensageiroIF.biblioteca;
using Servidor;

namespace MensageiroIF.Testes
{
    [TestClass]
    public class UnitTest1
    {
        [TestClass]
        public class AnalisadorDeProtocoloTests
        {
            [TestMethod]
            public void Comando_LoginValido_RetornaLOGIN()
            {
                Assert.AreEqual("LOGIN", AnalisadorDeProtocolo.Comando("LOGIN|ana|123"));
            }

            [TestMethod]
            public void MontarLista_SemUsuarios_RetornaApenasLISTA()
            {
                var resultado = AnalisadorDeProtocolo.MontarLista(new List<string>());
                Assert.AreEqual("LISTA", resultado);
            }

            [TestMethod]
            public void MontarLista_ComUsuarios_SeparaPorPipe()
            {
                var resultado = AnalisadorDeProtocolo.MontarLista(new List<string> { "ana", "bia" });
                Assert.AreEqual("LISTA|ana|bia", resultado);
            }

            [TestMethod]
            public void Analisar_EnviarValido_RetornaMensagemComDadosCorretos()
            {
                var msg = AnalisadorDeProtocolo.Analisar("ENVIAR|ana|bia|06/12/2026 10:30:00|oi tudo bem?");

                Assert.AreEqual("ana", msg.Autor.Apelido);
                Assert.AreEqual("bia", msg.Destinatario.Apelido);
                Assert.AreEqual("oi tudo bem?", msg.Texto);
                Assert.AreEqual(new DateTime(2026, 12, 6, 10, 30, 0), msg.Data);
            }

            [TestMethod]
            public void Analisar_FormatoInvalido_LancaProtocoloInvalidoException()
            {
                Assert.ThrowsException<ProtocoloInvalidoException>(
                    () => AnalisadorDeProtocolo.Analisar("ENVIAR|ana|bia|data-errada|oi"));
            }

            [TestMethod]
            public void Analisar_Nulo_LancaProtocoloInvalidoException()
            {
                Assert.ThrowsException<ProtocoloInvalidoException>(
                    () => AnalisadorDeProtocolo.Analisar(null!));
            }

            // Vários cenários no mesmo teste
            [DataTestMethod]
            [DataRow("LOGIN|ana|123", true)]
            [DataRow("LOGIN|ana", false)]
            [DataRow("LOGIN|ana|abc", false)]
            [DataRow("LOGIN|nome_com_mais_de_vinte_caracteres|1", false)]
            public void PadraoLogin_ValidaFormato(string entrada, bool esperado)
            {
                var padrao = AnalisadorDeProtocolo.ObterPadrao(AnalisadorDeProtocolo.LOGIN);
                Assert.AreEqual(esperado,
                    System.Text.RegularExpressions.Regex.IsMatch(entrada, padrao));
            }
        }

        [TestClass]
        public class GerenciadorDeUsuariosTests
        {
            [TestMethod]
            public void Adicionar_UsuarioRepetido_RetornaFalse()
            {
                var g = new GerenciadorDeUsuarios();
                g.Adicionar(new Usuario("ana"));

                Assert.IsFalse(g.Adicionar(new Usuario("ana")));
                Assert.AreEqual(1, g.Listar().Count);
            }

            [TestMethod]
            public void Remover_UsuarioInexistente_RetornaFalse()
            {
                Assert.IsFalse(new GerenciadorDeUsuarios().Remover("ninguem"));
            }
        }

        [TestClass]
        public class ServicoDeHistoricoTests
        {
            [TestMethod]
            public void Registrar_TextoVazio_LancaMensagemInvalidaException()
            {
                var servico = new ServicoDeHistorico(new RepositorioEmMemoria());
                Assert.ThrowsException<MensagemInvalidaException>(() => servico.Registrar("  "));
            }

            [TestMethod]
            public void Registrar_MensagemValida_FicaNoHistorico()
            {
                var servico = new ServicoDeHistorico(new RepositorioEmMemoria());
                servico.Registrar("ENVIAR|ana|bia|06/12/2026 10:30:00|oi");

                Assert.AreEqual(1, servico.ObterHistorico().Count);
            }
        }

        [TestClass]
        public class AnalisadorLogInESignInTests
        {
            private string caminho = "";

            [TestInitialize]
            public void Preparar() => caminho = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");

            [TestCleanup]
            public void Limpar() { if (File.Exists(caminho)) File.Delete(caminho); }

            [TestMethod]
            public void Cadastrar_NovoApelido_RetornaTrue()
            {
                Assert.IsTrue(new AnalisadorLogInESignIn().Cadastrar("ana", 123, caminho));
            }

            [TestMethod]
            public void Cadastrar_ApelidoRepetido_RetornaFalse()
            {
                var a = new AnalisadorLogInESignIn();
                a.Cadastrar("ana", 123, caminho);
                Assert.IsFalse(a.Cadastrar("ana", 999, caminho));
            }

            [TestMethod]
            public void Cadastrar_ApelidoServidor_LancaApelidoInvalidoException()
            {
                Assert.ThrowsException<ApelidoInvalidoException>(
                    () => new AnalisadorLogInESignIn().Cadastrar("servidor", 1, caminho));
            }

            [TestMethod]
            public void Login_SenhaErrada_LancaLogInInexistenteException()
            {
                var a = new AnalisadorLogInESignIn();
                a.Cadastrar("ana", 123, caminho);
                Assert.ThrowsException<LogInInexistenteException>(() => a.Login("ana", 000, caminho));
            }

            [TestMethod]
            public void Login_DadosCorretos_RetornaTrue()
            {
                var a = new AnalisadorLogInESignIn();
                a.Cadastrar("ana", 123, caminho);
                Assert.IsTrue(a.Login("ana", 123, caminho));
            }
        }

        [TestClass]
        public class ProcessadorDeComandosTests
        {
            private string caminho = "";
            private ProcessadorDeComandos processador = null!;

            [TestInitialize]
            public void Preparar()
            {
                caminho = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
                processador = new ProcessadorDeComandos(
                    new GerenciadorDeUsuarios(),
                    new AnalisadorLogInESignIn(),
                    new ServicoDeHistorico(new RepositorioEmMemoria()),
                    caminho);
            }

            [TestCleanup]
            public void Limpar() { if (File.Exists(caminho)) File.Delete(caminho); }

            [TestMethod]
            public void Signin_NovoUsuario_RetornaOK()
            {
                var saidas = processador.Processar("SIGNIN|ana|123");

                Assert.AreEqual(1, saidas.Count);
                Assert.AreEqual("ana", saidas[0].Destino);
                Assert.AreEqual("OK|SIGNIN", saidas[0].Linha);
            }

            [TestMethod]
            public void Login_UsuarioCadastrado_RetornaOK()
            {
                processador.Processar("SIGNIN|ana|123");
                var saidas = processador.Processar("LOGIN|ana|123");

                Assert.AreEqual("OK|LOGIN", saidas[0].Linha);
            }

            [TestMethod]
            public void Login_DuasVezes_RetornaJA_ONLINE()
            {
                processador.Processar("SIGNIN|ana|123");
                processador.Processar("LOGIN|ana|123");
                var saidas = processador.Processar("LOGIN|ana|123");

                StringAssert.StartsWith(saidas[0].Linha, "ERRO|JA_ONLINE");
            }

            [TestMethod]
            public void Enviar_DestinatarioOffline_RetornaErro()
            {
                processador.Processar("SIGNIN|ana|123");
                processador.Processar("LOGIN|ana|123");

                var saidas = processador.Processar("ENVIAR|ana|bia|06/12/2026 10:30:00|oi");

                StringAssert.StartsWith(saidas[0].Linha, "ERRO|DESTINATARIO_OFFLINE");
            }

            [TestMethod]
            public void Enviar_DoisOnline_EncaminhaEConfirma()
            {
                foreach (var u in new[] { "ana", "bia" })
                {
                    processador.Processar($"SIGNIN|{u}|1");
                    processador.Processar($"LOGIN|{u}|1");
                }

                var saidas = processador.Processar("ENVIAR|ana|bia|06/12/2026 10:30:00|oi");

                Assert.AreEqual(2, saidas.Count);
                Assert.AreEqual("bia", saidas[0].Destino);   // mensagem encaminhada
                Assert.AreEqual("ana", saidas[1].Destino);   // confirmação ao remetente
                Assert.AreEqual("OK|ENVIAR", saidas[1].Linha);
            }

            [TestMethod]
            public void Processar_ComandoInvalido_RetornaProtocoloInvalido()
            {
                var saidas = processador.Processar("LOGIN|ana");
                StringAssert.StartsWith(saidas[0].Linha, "ERRO|PROTOCOLO_INVALIDO");
            }
        }
    }
}
