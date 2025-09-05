using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MensageiroConsole.Communication
{
    /// <summary>
    /// Classe responsável pela comunicação entre os clientes
    /// Implementa comunicação bidirecional usando sockets TCP
    /// </summary>
    public class Comunicador : IDisposable
    {
        private const int PORTA_PADRAO = 8888;
        private TcpListener _servidor;
        private CancellationTokenSource _cancellationTokenSource;
        private bool _estaEscutando;
        private bool _disposed = false;
        private int _portaAtual;

        /// <summary>
        /// Evento disparado quando uma nova mensagem é recebida
        /// </summary>
        public event EventHandler<MensagemRecebidaEventArgs> MensagemRecebida;

        /// <summary>
        /// Construtor da classe Comunicador
        /// </summary>
        public Comunicador()
        {
            _estaEscutando = false;
            _portaAtual = PORTA_PADRAO;
        }

        /// <summary>
        /// Inicia o servidor para escutar mensagens recebidas
        /// </summary>
        /// <param name="porta">Porta para escutar (opcional, padrão 8888)</param>
        /// <returns>True se o servidor foi iniciado com sucesso, False caso contrário</returns>
        public bool IniciarServidor(int porta = PORTA_PADRAO)
        {
            try
            {
                if (_estaEscutando)
                {
                    Console.WriteLine($"O servidor já está em execução na porta {_portaAtual}.");
                    return true;
                }

                _servidor = new TcpListener(IPAddress.Any, porta);
                _servidor.Start();
                _estaEscutando = true;
                _portaAtual = porta;
                
                _cancellationTokenSource = new CancellationTokenSource();
                Task.Run(() => EscutarConexoes(_cancellationTokenSource.Token), _cancellationTokenSource.Token);
                
                Console.WriteLine($"Servidor iniciado na porta {porta}. Aguardando mensagens...");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao iniciar o servidor: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Para o servidor de escuta
        /// </summary>
        public void PararServidor()
        {
            if (!_estaEscutando)
                return;

            try
            {
                _cancellationTokenSource?.Cancel();
                _servidor?.Stop();
                _estaEscutando = false;
                Console.WriteLine("Servidor parado.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao parar o servidor: {ex.Message}");
            }
        }

        /// <summary>
        /// Método assíncrono para escutar conexões de entrada
        /// </summary>
        private async Task EscutarConexoes(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        // Aceita conexões de forma assíncrona
                        TcpClient cliente = await _servidor.AcceptTcpClientAsync().ConfigureAwait(false);
                        
                        // Processa cada cliente em uma task separada
                        _ = Task.Run(() => ProcessarCliente(cliente), cancellationToken);
                    }
                    catch (SocketException se)
                    {
                        if (!cancellationToken.IsCancellationRequested)
                        {
                            Console.WriteLine($"Erro de socket ao aceitar conexão: {se.Message}");
                            // Pequena pausa para evitar consumo excessivo de CPU em caso de erro
                            await Task.Delay(1000, cancellationToken).ConfigureAwait(false);
                        }
                    }
                    catch (ObjectDisposedException)
                    {
                        // Isso pode acontecer quando o servidor é parado, é esperado
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!cancellationToken.IsCancellationRequested)
                {
                    Console.WriteLine($"Erro ao escutar conexões: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Processa um cliente conectado
        /// </summary>
        /// <param name="cliente">Cliente TCP conectado</param>
        private async Task ProcessarCliente(TcpClient cliente)
        {
            try
            {
                using (cliente)
                {
                    NetworkStream stream = cliente.GetStream();
                    byte[] buffer = new byte[4096];
                    int bytesLidos = await stream.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
                    
                    if (bytesLidos > 0)
                    {
                        string mensagem = Encoding.UTF8.GetString(buffer, 0, bytesLidos);
                        string enderecoRemoto = ((IPEndPoint)cliente.Client.RemoteEndPoint).Address.ToString();
                        
                        // Dispara o evento de mensagem recebida
                        OnMensagemRecebida(new MensagemRecebidaEventArgs(mensagem, enderecoRemoto));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao processar cliente: {ex.Message}");
            }
        }

        /// <summary>
        /// Envia uma mensagem para um endereço IP específico de forma assíncrona
        /// </summary>
        /// <param name="mensagem">Mensagem a ser enviada</param>
        /// <param name="enderecoIP">Endereço IP do destinatário</param>
        /// <param name="porta">Porta do destinatário (opcional, padrão 8888)</param>
        /// <returns>Task que representa a operação assíncrona, com resultado True se a mensagem foi enviada com sucesso, False caso contrário</returns>
        public async Task<bool> EnviarMensagemAsync(string mensagem, string enderecoIP, int porta = PORTA_PADRAO)
        {
            if (string.IsNullOrWhiteSpace(mensagem) || string.IsNullOrWhiteSpace(enderecoIP))
            {
                Console.WriteLine("Mensagem ou endereço IP inválido.");
                return false;
            }

            try
            {
                using (TcpClient cliente = new TcpClient())
                {
                    // Configura um timeout para a conexão
                    var connectTask = cliente.ConnectAsync(enderecoIP, porta);
                    var timeoutTask = Task.Delay(5000); // 5 segundos de timeout
                    
                    // Aguarda a conexão ou o timeout
                    var completedTask = await Task.WhenAny(connectTask, timeoutTask).ConfigureAwait(false);
                    
                    if (completedTask == timeoutTask)
                    {
                        Console.WriteLine("Tempo de conexão esgotado. Verifique o endereço IP e se o destinatário está online.");
                        return false;
                    }
                    
                    // Aguarda a conclusão da tarefa de conexão para capturar exceções
                    await connectTask.ConfigureAwait(false);

                    using (NetworkStream stream = cliente.GetStream())
                    {
                        byte[] dados = Encoding.UTF8.GetBytes(mensagem);
                        await stream.WriteAsync(dados, 0, dados.Length).ConfigureAwait(false);
                        Console.WriteLine($"Mensagem enviada para {enderecoIP}:{porta}");
                        return true;
                    }
                }
            }
            catch (SocketException se)
            {
                Console.WriteLine($"Erro de socket ao enviar mensagem: {se.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao enviar mensagem: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Envia uma mensagem para um endereço IP específico (versão síncrona para compatibilidade)
        /// </summary>
        /// <param name="mensagem">Mensagem a ser enviada</param>
        /// <param name="enderecoIP">Endereço IP do destinatário</param>
        /// <param name="porta">Porta do destinatário (opcional, padrão 8888)</param>
        /// <returns>True se a mensagem foi enviada com sucesso, False caso contrário</returns>
        public bool EnviarMensagem(string mensagem, string enderecoIP, int porta = PORTA_PADRAO)
        {
            // Chama a versão assíncrona e aguarda o resultado
            return EnviarMensagemAsync(mensagem, enderecoIP, porta).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Método para disparar o evento de mensagem recebida
        /// </summary>
        /// <param name="e">Argumentos do evento</param>
        protected virtual void OnMensagemRecebida(MensagemRecebidaEventArgs e)
        {
            // Invoca o evento em uma thread separada para evitar bloqueios
            Task.Run(() => MensagemRecebida?.Invoke(this, e));
        }

        /// <summary>
        /// Libera os recursos utilizados pelo comunicador
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Libera os recursos utilizados pelo comunicador
        /// </summary>
        /// <param name="disposing">True se chamado pelo método Dispose, False se chamado pelo finalizador</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    PararServidor();
                    _cancellationTokenSource?.Dispose();
                }

                _disposed = true;
            }
        }

        /// <summary>
        /// Destrutor da classe
        /// </summary>
        ~Comunicador()
        {
            Dispose(false);
        }
    }

    /// <summary>
    /// Classe de argumentos para o evento de mensagem recebida
    /// </summary>
    public class MensagemRecebidaEventArgs : EventArgs
    {
        /// <summary>
        /// Conteúdo da mensagem recebida
        /// </summary>
        public string Mensagem { get; }
        
        /// <summary>
        /// Endereço IP do remetente
        /// </summary>
        public string EnderecoIPRemetente { get; }
        
        /// <summary>
        /// Data e hora de recebimento da mensagem
        /// </summary>
        public DateTime DataHora { get; }

        /// <summary>
        /// Construtor da classe de argumentos
        /// </summary>
        /// <param name="mensagem">Conteúdo da mensagem</param>
        /// <param name="enderecoIPRemetente">Endereço IP do remetente</param>
        public MensagemRecebidaEventArgs(string mensagem, string enderecoIPRemetente)
        {
            Mensagem = mensagem;
            EnderecoIPRemetente = enderecoIPRemetente;
            DataHora = DateTime.Now;
        }
    }
}
