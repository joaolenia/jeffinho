using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using MensageiroConsole.Models;

namespace MensageiroConsole.Services
{
    /// <summary>
    /// Gerencia a lista de contatos e a persistência em arquivo JSON
    /// </summary>
    public class GerenciadorDeContatos
    {
        private List<Contato> _contatos;
        private readonly string _caminhoArquivo;
        private readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// Construtor que inicializa o gerenciador de contatos
        /// </summary>
        /// <param name="caminhoArquivo">Caminho do arquivo JSON para armazenar os contatos</param>
        public GerenciadorDeContatos(string caminhoArquivo)
        {
            _caminhoArquivo = caminhoArquivo;
            _contatos = new List<Contato>();
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true // Para melhor legibilidade do arquivo JSON
            };
            
            CarregarContatos();
        }

        /// <summary>
        /// Carrega os contatos do arquivo JSON
        /// </summary>
        public void CarregarContatos()
        {
            try
            {
                if (File.Exists(_caminhoArquivo))
                {
                    string json = File.ReadAllText(_caminhoArquivo);
                    _contatos = JsonSerializer.Deserialize<List<Contato>>(json, _jsonOptions) ?? new List<Contato>();
                    Console.WriteLine($"Contatos carregados com sucesso. Total: {_contatos.Count}");
                }
                else
                {
                    _contatos = new List<Contato>();
                    Console.WriteLine("Arquivo de contatos não encontrado. Uma nova lista será criada.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar contatos: {ex.Message}");
                _contatos = new List<Contato>();
            }
        }

        /// <summary>
        /// Salva os contatos no arquivo JSON
        /// </summary>
        public void SalvarContatos()
        {
            try
            {
                string diretorio = Path.GetDirectoryName(_caminhoArquivo);
                if (!string.IsNullOrEmpty(diretorio) && !Directory.Exists(diretorio))
                {
                    Directory.CreateDirectory(diretorio);
                }

                string json = JsonSerializer.Serialize(_contatos, _jsonOptions);
                File.WriteAllText(_caminhoArquivo, json);
                Console.WriteLine("Contatos salvos com sucesso.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar contatos: {ex.Message}");
            }
        }

        /// <summary>
        /// Adiciona um novo contato à lista
        /// </summary>
        /// <param name="contato">Contato a ser adicionado</param>
        /// <returns>True se o contato foi adicionado com sucesso, False caso contrário</returns>
        public bool AdicionarContato(Contato contato)
        {
            if (contato == null || string.IsNullOrWhiteSpace(contato.Nome) || !contato.ValidarIP())
            {
                Console.WriteLine("Contato inválido. Verifique o nome e o IP.");
                return false;
            }

            // Verifica se já existe um contato com o mesmo nome
            if (_contatos.Exists(c => c.Nome.Equals(contato.Nome, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine($"Já existe um contato com o nome '{contato.Nome}'.");
                return false;
            }

            _contatos.Add(contato);
            SalvarContatos();
            return true;
        }

        /// <summary>
        /// Remove um contato da lista pelo nome
        /// </summary>
        /// <param name="nome">Nome do contato a ser removido</param>
        /// <returns>True se o contato foi removido com sucesso, False caso contrário</returns>
        public bool RemoverContato(string nome)
        {
            int indice = _contatos.FindIndex(c => c.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));
            if (indice >= 0)
            {
                _contatos.RemoveAt(indice);
                SalvarContatos();
                return true;
            }
            
            Console.WriteLine($"Contato '{nome}' não encontrado.");
            return false;
        }

        /// <summary>
        /// Busca um contato pelo nome
        /// </summary>
        /// <param name="nome">Nome do contato a ser buscado</param>
        /// <returns>O contato encontrado ou null se não existir</returns>
        public Contato BuscarPorNome(string nome)
        {
            return _contatos.Find(c => c.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase));
        }
        
        /// <summary>
        /// Busca um contato pelo endereço IP
        /// </summary>
        /// <param name="ip">Endereço IP do contato a ser buscado</param>
        /// <returns>O contato encontrado ou null se não existir</returns>
        public Contato BuscarPorIp(string ip)
        {
            return _contatos.Find(c => c.EnderecoIP.Equals(ip, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Lista todos os contatos
        /// </summary>
        /// <returns>Lista de contatos</returns>
        public List<Contato> Listar()
        {
            return new List<Contato>(_contatos);
        }
    }
}
