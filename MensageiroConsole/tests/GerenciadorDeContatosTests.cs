using System;
using System.IO;
using System.Linq;
using Xunit;
using MensageiroConsole.Models;
using MensageiroConsole.Services;

namespace MensageiroConsole.Tests
{
    public class GerenciadorDeContatosTests : IDisposable
    {
        private readonly string _caminhoArquivoTeste;
        private GerenciadorDeContatos _gerenciador;

        public GerenciadorDeContatosTests()
        {
            // Cria um arquivo temporário para os testes
            _caminhoArquivoTeste = Path.Combine(Path.GetTempPath(), $"contatos_teste_{Guid.NewGuid()}.json");
            _gerenciador = new GerenciadorDeContatos(_caminhoArquivoTeste);
        }

        public void Dispose()
        {
            // Limpa o arquivo temporário após os testes
            if (File.Exists(_caminhoArquivoTeste))
            {
                File.Delete(_caminhoArquivoTeste);
            }
        }

        [Fact]
        public void AdicionarContato_DeveAumentarQuantidadeDeContatos()
        {
            // Arrange
            var contato = new Contato("Teste", "192.168.0.1");

            // Act
            bool resultado = _gerenciador.AdicionarContato(contato);
            var contatos = _gerenciador.Listar();

            // Assert
            Assert.True(resultado);
            Assert.Single(contatos);
            Assert.Equal("Teste", contatos[0].Nome);
            Assert.Equal("192.168.0.1", contatos[0].EnderecoIP);
        }

        [Fact]
        public void AdicionarContatoDuplicado_DeveRetornarFalso()
        {
            // Arrange
            var contato1 = new Contato("Teste", "192.168.0.1");
            var contato2 = new Contato("Teste", "192.168.0.2"); // Mesmo nome, IP diferente

            // Act
            _gerenciador.AdicionarContato(contato1);
            bool resultado = _gerenciador.AdicionarContato(contato2);

            // Assert
            Assert.False(resultado);
            Assert.Single(_gerenciador.Listar());
        }

        [Fact]
        public void RemoverContato_DeveReduzirQuantidadeDeContatos()
        {
            // Arrange
            var contato = new Contato("Teste", "192.168.0.1");
            _gerenciador.AdicionarContato(contato);

            // Act
            bool resultado = _gerenciador.RemoverContato("Teste");
            var contatos = _gerenciador.Listar();

            // Assert
            Assert.True(resultado);
            Assert.Empty(contatos);
        }

        [Fact]
        public void RemoverContatoInexistente_DeveRetornarFalso()
        {
            // Act
            bool resultado = _gerenciador.RemoverContato("NaoExiste");

            // Assert
            Assert.False(resultado);
        }

        [Fact]
        public void BuscarPorNome_DeveRetornarContatoCorreto()
        {
            // Arrange
            var contato1 = new Contato("Teste1", "192.168.0.1");
            var contato2 = new Contato("Teste2", "192.168.0.2");
            _gerenciador.AdicionarContato(contato1);
            _gerenciador.AdicionarContato(contato2);

            // Act
            var resultado = _gerenciador.BuscarPorNome("Teste1");

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Teste1", resultado.Nome);
            Assert.Equal("192.168.0.1", resultado.EnderecoIP);
        }

        [Fact]
        public void BuscarPorIp_DeveRetornarContatoCorreto()
        {
            // Arrange
            var contato1 = new Contato("Teste1", "192.168.0.1");
            var contato2 = new Contato("Teste2", "192.168.0.2");
            _gerenciador.AdicionarContato(contato1);
            _gerenciador.AdicionarContato(contato2);

            // Act
            var resultado = _gerenciador.BuscarPorIp("192.168.0.2");

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal("Teste2", resultado.Nome);
            Assert.Equal("192.168.0.2", resultado.EnderecoIP);
        }

        [Fact]
        public void SalvarECarregarContatos_DevePersistirDados()
        {
            // Arrange
            var contato1 = new Contato("Teste1", "192.168.0.1");
            var contato2 = new Contato("Teste2", "192.168.0.2");
            _gerenciador.AdicionarContato(contato1);
            _gerenciador.AdicionarContato(contato2);

            // Act - Cria uma nova instância para carregar os dados do arquivo
            var novoGerenciador = new GerenciadorDeContatos(_caminhoArquivoTeste);
            var contatos = novoGerenciador.Listar();

            // Assert
            Assert.Equal(2, contatos.Count);
            Assert.Contains(contatos, c => c.Nome == "Teste1" && c.EnderecoIP == "192.168.0.1");
            Assert.Contains(contatos, c => c.Nome == "Teste2" && c.EnderecoIP == "192.168.0.2");
        }

        [Fact]
        public void ValidarIP_DeveIdentificarIPsValidos()
        {
            // Arrange
            var contatoValido = new Contato("TesteValido", "192.168.0.1");
            var contatoInvalido1 = new Contato("TesteInvalido1", "192.168.0");
            var contatoInvalido2 = new Contato("TesteInvalido2", "192.168.0.256");
            var contatoInvalido3 = new Contato("TesteInvalido3", "");

            // Assert
            Assert.True(contatoValido.ValidarIP());
            Assert.False(contatoInvalido1.ValidarIP());
            Assert.False(contatoInvalido2.ValidarIP());
            Assert.False(contatoInvalido3.ValidarIP());
        }
    }
}
