using System;
using System.Text.Json.Serialization;

namespace MensageiroConsole.Models
{
    /// <summary>
    /// Representa um contato no sistema de mensagens
    /// </summary>
    public class Contato
    {
        /// <summary>
        /// Nome do contato
        /// </summary>
        [JsonPropertyName("nome")]
        public string Nome { get; set; }

        /// <summary>
        /// Endereço IP do contato
        /// </summary>
        [JsonPropertyName("ip")]
        public string EnderecoIP { get; set; }

        /// <summary>
        /// Construtor padrão necessário para deserialização JSON
        /// </summary>
        public Contato()
        {
        }

        /// <summary>
        /// Construtor com parâmetros para criar um novo contato
        /// </summary>
        /// <param name="nome">Nome do contato</param>
        /// <param name="enderecoIP">Endereço IP do contato</param>
        public Contato(string nome, string enderecoIP)
        {
            Nome = nome;
            EnderecoIP = enderecoIP;
        }

        /// <summary>
        /// Sobrescreve o método ToString para exibir informações do contato
        /// </summary>
        /// <returns>String formatada com nome e IP do contato</returns>
        public override string ToString()
        {
            return $"Nome: {Nome}, IP: {EnderecoIP}";
        }

        /// <summary>
        /// Verifica se o endereço IP é válido
        /// </summary>
        /// <returns>True se o IP for válido, False caso contrário</returns>
        public bool ValidarIP()
        {
            // Verifica se o IP está no formato correto (simplificado)
            if (string.IsNullOrWhiteSpace(EnderecoIP))
                return false;

            string[] octetos = EnderecoIP.Split('.');
            if (octetos.Length != 4)
                return false;

            foreach (string octeto in octetos)
            {
                if (!int.TryParse(octeto, out int valor) || valor < 0 || valor > 255)
                    return false;
            }

            return true;
        }
    }
}
