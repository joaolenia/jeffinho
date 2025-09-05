using System;
using System.IO;
using System.Threading.Tasks;
using MensageiroConsole.Models;
using MensageiroConsole.Services;
using MensageiroConsole.Communication;

namespace MensageiroConsole
{
    /// <summary>
    /// Classe principal do programa que implementa o menu de console
    /// </summary>
    public class Program
    {
        private static GerenciadorDeContatos _gerenciadorContatos;
        private static Comunicador _comunicador;
        private static bool _executando = true;
        private static int _portaServidor = 8888;

        /// <summary>
        /// Método principal que inicia o programa
        /// </summary>
        public static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Title = "Mensageiro Console";
            
            // Verifica se foi passada uma porta personalizada como argumento
            if (args.Length > 0 && int.TryParse(args[0], out int porta))
            {
                _portaServidor = porta;
            }
            
            // Inicializa o gerenciador de contatos
            string caminhoArquivo = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "MensageiroConsole", "contatos.json");
            
            // Garante que o diretório existe
            Directory.CreateDirectory(Path.GetDirectoryName(caminhoArquivo));
            
            _gerenciadorContatos = new GerenciadorDeContatos(caminhoArquivo);
            
            // Inicializa o comunicador
            _comunicador = new Comunicador();
            _comunicador.MensagemRecebida += OnMensagemRecebida;
            
            // Inicia o servidor para receber mensagens
            if (!_comunicador.IniciarServidor(_portaServidor))
            {
                Console.WriteLine("Não foi possível iniciar o servidor. O programa será encerrado.");
                return;
            }

            // Exibe mensagem de boas-vindas
            ExibirMensagemBoasVindas();
            
            // Loop principal do programa
            while (_executando)
            {
                ExibirMenu();
                await ProcessarOpcaoMenuAsync();
                
                // Pequena pausa para melhor visualização
                await Task.Delay(500);
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
                Console.Clear();
            }
            
            // Para o servidor antes de encerrar
            _comunicador.PararServidor();
            _comunicador.Dispose();
        }

        /// <summary>
        /// Exibe a mensagem de boas-vindas
        /// </summary>
        private static void ExibirMensagemBoasVindas()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================");
            Console.WriteLine("          MENSAGEIRO CONSOLE - v1.0              ");
            Console.WriteLine("=================================================");
            Console.ResetColor();
            Console.WriteLine($"\nBem-vindo ao sistema de troca de mensagens!");
            Console.WriteLine($"Este programa permite enviar e receber mensagens via rede.");
            Console.WriteLine($"Servidor iniciado na porta: {_portaServidor}");
            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
            Console.Clear();
        }

        /// <summary>
        /// Exibe o menu principal
        /// </summary>
        private static void ExibirMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================");
            Console.WriteLine("                 MENU PRINCIPAL                  ");
            Console.WriteLine("=================================================");
            Console.ResetColor();
            Console.WriteLine($"\nServidor ativo na porta: {_portaServidor}");
            Console.WriteLine("\n1 - Listar contatos");
            Console.WriteLine("2 - Adicionar contato");
            Console.WriteLine("3 - Remover contato");
            Console.WriteLine("4 - Enviar mensagem para contato");
            Console.WriteLine("5 - Enviar mensagem para IP");
            Console.WriteLine("0 - Sair");
            Console.Write("\nEscolha uma opção: ");
        }

        /// <summary>
        /// Processa a opção escolhida no menu
        /// </summary>
        private static async Task ProcessarOpcaoMenuAsync()
        {
            string opcao = Console.ReadLine();
            Console.Clear();

            switch (opcao)
            {
                case "1":
                    ListarContatos();
                    break;
                case "2":
                    AdicionarContato();
                    break;
                case "3":
                    RemoverContato();
                    break;
                case "4":
                    await EnviarMensagemParaContatoAsync();
                    break;
                case "5":
                    await EnviarMensagemParaIPAsync();
                    break;
                case "0":
                    _executando = false;
                    Console.WriteLine("Encerrando o programa...");
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opção inválida! Tente novamente.");
                    Console.ResetColor();
                    break;
            }
        }

        /// <summary>
        /// Implementa a funcionalidade de enviar mensagem para um contato
        /// </summary>
        private static async Task EnviarMensagemParaContatoAsync()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== ENVIAR MENSAGEM PARA CONTATO ===");
            Console.ResetColor();

            // Verifica se há contatos cadastrados
            var contatos = _gerenciadorContatos.Listar();
            if (contatos.Count > 0)
            {
                Console.WriteLine("\nEscolha um contato:");
                
                for (int i = 0; i < contatos.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {contatos[i].Nome} ({contatos[i].EnderecoIP})");
                }
                
                Console.Write("\nOpção (ou 0 para cancelar): ");
                if (int.TryParse(Console.ReadLine(), out int opcaoContato))
                {
                    if (opcaoContato == 0)
                    {
                        Console.WriteLine("\nOperação cancelada.");
                        return;
                    }
                    
                    if (opcaoContato > 0 && opcaoContato <= contatos.Count)
                    {
                        string enderecoIP = contatos[opcaoContato - 1].EnderecoIP;
                        string nomeContato = contatos[opcaoContato - 1].Nome;
                        Console.WriteLine($"\nEnviando para: {nomeContato} ({enderecoIP})");
                        
                        Console.Write("\nDigite a mensagem: ");
                        string mensagem = Console.ReadLine();
                        
                        if (!string.IsNullOrWhiteSpace(mensagem))
                        {
                            Console.Write("\nDigite a porta (ou pressione ENTER para usar a porta padrão 8888): ");
                            string portaStr = Console.ReadLine();
                            int porta = 8888;
                            
                            if (!string.IsNullOrWhiteSpace(portaStr) && int.TryParse(portaStr, out int portaCustom))
                            {
                                porta = portaCustom;
                            }
                            
                            Console.WriteLine("\nEnviando mensagem...");
                            if (await _comunicador.EnviarMensagemAsync(mensagem, enderecoIP, porta))
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("\nMensagem enviada com sucesso!");
                                Console.ResetColor();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("\nFalha ao enviar mensagem. Verifique o endereço IP e tente novamente.");
                                Console.ResetColor();
                            }
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("A mensagem não pode estar vazia!");
                            Console.ResetColor();
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opção inválida!");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opção inválida!");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.WriteLine("\nNenhum contato cadastrado. Adicione um contato primeiro ou use a opção 'Enviar mensagem para IP'.");
            }
        }

        /// <summary>
        /// Implementa a funcionalidade de enviar mensagem diretamente para um IP
        /// </summary>
        private static async Task EnviarMensagemParaIPAsync()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== ENVIAR MENSAGEM PARA IP ===");
            Console.ResetColor();
            
            Console.Write("\nDigite o endereço IP: ");
            string enderecoIP = Console.ReadLine();
            
            if (!string.IsNullOrWhiteSpace(enderecoIP))
            {
                Console.Write("\nDigite a porta (ou pressione ENTER para usar a porta padrão 8888): ");
                string portaStr = Console.ReadLine();
                int porta = 8888;
                
                if (!string.IsNullOrWhiteSpace(portaStr) && int.TryParse(portaStr, out int portaCustom))
                {
                    porta = portaCustom;
                }
                
                Console.Write("\nDigite a mensagem: ");
                string mensagem = Console.ReadLine();
                
                if (!string.IsNullOrWhiteSpace(mensagem))
                {
                    Console.WriteLine("\nEnviando mensagem...");
                    if (await _comunicador.EnviarMensagemAsync(mensagem, enderecoIP, porta))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\nMensagem enviada com sucesso!");
                        
                        // Verifica se o IP pertence a um contato conhecido
                        var contato = _gerenciadorContatos.BuscarPorIp(enderecoIP);
                        if (contato == null)
                        {
                            Console.WriteLine("\nDeseja adicionar este IP como um contato? (S/N): ");
                            string resposta = Console.ReadLine().Trim().ToUpper();
                            
                            if (resposta == "S")
                            {
                                Console.Write("\nDigite um nome para o contato: ");
                                string nome = Console.ReadLine();
                                
                                if (!string.IsNullOrWhiteSpace(nome))
                                {
                                    Contato novoContato = new Contato(nome, enderecoIP);
                                    if (_gerenciadorContatos.AdicionarContato(novoContato))
                                    {
                                        Console.WriteLine($"\nContato '{nome}' adicionado com sucesso!");
                                    }
                                    else
                                    {
                                        Console.WriteLine("\nNão foi possível adicionar o contato.");
                                    }
                                }
                            }
                        }
                        
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("\nFalha ao enviar mensagem. Verifique o endereço IP e tente novamente.");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("A mensagem não pode estar vazia!");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("O endereço IP não pode estar vazio!");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Implementa a funcionalidade de adicionar contato
        /// </summary>
        private static void AdicionarContato()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== ADICIONAR CONTATO ===");
            Console.ResetColor();
            
            Console.Write("\nDigite o nome do contato: ");
            string nome = Console.ReadLine();
            
            Console.Write("Digite o endereço IP: ");
            string enderecoIP = Console.ReadLine();
            
            if (!string.IsNullOrWhiteSpace(nome) && !string.IsNullOrWhiteSpace(enderecoIP))
            {
                Contato novoContato = new Contato(nome, enderecoIP);
                
                if (!novoContato.ValidarIP())
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nEndereço IP inválido! O formato deve ser xxx.xxx.xxx.xxx");
                    Console.ResetColor();
                    return;
                }
                
                if (_gerenciadorContatos.AdicionarContato(novoContato))
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\nContato '{nome}' adicionado com sucesso!");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nNão foi possível adicionar o contato. Verifique se já existe um contato com este nome.");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nNome e endereço IP são obrigatórios!");
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Implementa a funcionalidade de listar contatos
        /// </summary>
        private static void ListarContatos()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== LISTA DE CONTATOS ===");
            Console.ResetColor();
            
            var contatos = _gerenciadorContatos.Listar();
            
            if (contatos.Count > 0)
            {
                Console.WriteLine("\n{0,-20} {1,-15}", "Nome", "Endereço IP");
                Console.WriteLine(new string('-', 36));
                
                foreach (var contato in contatos)
                {
                    Console.WriteLine("{0,-20} {1,-15}", contato.Nome, contato.EnderecoIP);
                }
                
                Console.WriteLine($"\nTotal de contatos: {contatos.Count}");
            }
            else
            {
                Console.WriteLine("\nNenhum contato cadastrado.");
            }
        }

        /// <summary>
        /// Implementa a funcionalidade de remover contato
        /// </summary>
        private static void RemoverContato()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== REMOVER CONTATO ===");
            Console.ResetColor();
            
            var contatos = _gerenciadorContatos.Listar();
            
            if (contatos.Count > 0)
            {
                Console.WriteLine("\nEscolha o contato a ser removido:");
                
                for (int i = 0; i < contatos.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {contatos[i].Nome} ({contatos[i].EnderecoIP})");
                }
                
                Console.Write("\nOpção (ou 0 para cancelar): ");
                if (int.TryParse(Console.ReadLine(), out int opcao))
                {
                    if (opcao == 0)
                    {
                        Console.WriteLine("\nOperação cancelada.");
                        return;
                    }
                    
                    if (opcao > 0 && opcao <= contatos.Count)
                    {
                        string nome = contatos[opcao - 1].Nome;
                        
                        Console.Write($"\nTem certeza que deseja remover o contato '{nome}'? (S/N): ");
                        string confirmacao = Console.ReadLine().Trim().ToUpper();
                        
                        if (confirmacao == "S")
                        {
                            if (_gerenciadorContatos.RemoverContato(nome))
                            {
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine($"\nContato '{nome}' removido com sucesso!");
                                Console.ResetColor();
                            }
                            else
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("\nNão foi possível remover o contato.");
                                Console.ResetColor();
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nOperação cancelada.");
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Opção inválida!");
                        Console.ResetColor();
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Opção inválida!");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.WriteLine("\nNenhum contato cadastrado para remover.");
            }
        }

        /// <summary>
        /// Manipulador de evento para quando uma mensagem é recebida
        /// </summary>
        private static void OnMensagemRecebida(object sender, MensagemRecebidaEventArgs e)
        {
            // Salva a posição atual do cursor
            int cursorLeft = Console.CursorLeft;
            int cursorTop = Console.CursorTop;
            
            // Limpa a linha atual
            Console.SetCursorPosition(0, Console.CursorTop);
            Console.Write(new string(' ', Console.WindowWidth - 1));
            
            // Verifica se o remetente é um contato conhecido
            var contato = _gerenciadorContatos.BuscarPorIp(e.EnderecoIPRemetente);
            string nomeRemetente = contato != null ? contato.Nome : e.EnderecoIPRemetente;
            
            // Exibe a notificação de mensagem recebida
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n[{e.DataHora:HH:mm:ss}] Mensagem recebida de {nomeRemetente}:");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"\"{e.Mensagem}\"");
            Console.ResetColor();
            
            // Restaura o prompt do menu
            Console.WriteLine("\nPressione ENTER para continuar...");
            
            // Restaura a posição do cursor
            Console.SetCursorPosition(cursorLeft, cursorTop);
        }
    }
}
