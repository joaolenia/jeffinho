using System;
using Xunit;
using MensageiroConsole.Models;

namespace MensageiroConsole.Tests
{
    public class ContatoTests
    {
        [Fact]
        public void Contato_DeveCriarInstanciaCorretamente()
        {
            // Arrange & Act
            var contato = new Contato("Teste", "192.168.0.1");

            // Assert
            Assert.Equal("Teste", contato.Nome);
            Assert.Equal("192.168.0.1", contato.EnderecoIP);
        }

        [Fact]
        public void ToString_DeveRetornarFormatoCorreto()
        {
            // Arrange
            var contato = new Contato("Teste", "192.168.0.1");

            // Act
            string resultado = contato.ToString();

            // Assert
            Assert.Equal("Nome: Teste, IP: 192.168.0.1", resultado);
        }

        [Theory]
        [InlineData("192.168.0.1", true)]
        [InlineData("10.0.0.1", true)]
        [InlineData("255.255.255.255", true)]
        [InlineData("0.0.0.0", true)]
        [InlineData("192.168.0", false)]
        [InlineData("192.168.0.256", false)]
        [InlineData("192.168.0.-1", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        [InlineData("texto", false)]
        public void ValidarIP_DeveIdentificarCorretamente(string ip, bool esperado)
        {
            // Arrange
            var contato = new Contato("Teste", ip);

            // Act
            bool resultado = contato.ValidarIP();

            // Assert
            Assert.Equal(esperado, resultado);
        }

        [Fact]
        public void Contato_ConstrutorVazio_DeveCriarInstancia()
        {
            // Act
            var contato = new Contato();

            // Assert
            Assert.Null(contato.Nome);
            Assert.Null(contato.EnderecoIP);
        }

        [Fact]
        public void Contato_PropriedadesDevemSerModificaveis()
        {
            // Arrange
            var contato = new Contato("Nome Original", "192.168.0.1");

            // Act
            contato.Nome = "Nome Modificado";
            contato.EnderecoIP = "10.0.0.1";

            // Assert
            Assert.Equal("Nome Modificado", contato.Nome);
            Assert.Equal("10.0.0.1", contato.EnderecoIP);
        }
    }
}
