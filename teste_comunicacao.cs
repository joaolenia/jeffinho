using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TesteComunicacao
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== TESTE DE COMUNICAÇÃO BIDIRECIONAL ===");
            
            // Inicia o servidor na porta 5001
            var servidor1 = new Servidor(5001);
            servidor1.Start();
            Console.WriteLine("Servidor 1 iniciado na porta 5001");
            
            // Inicia o servidor na porta 5002
            var servidor2 = new Servidor(5002);
            servidor2.Start();
            Console.WriteLine("Servidor 2 iniciado na porta 5002");
            
            // Aguarda um pouco para garantir que os servidores estejam prontos
            await Task.Delay(1000);
            
            // Envia mensagem do servidor 1 para o servidor 2
            Console.WriteLine("\nEnviando mensagem do Servidor 1 para o Servidor 2...");
            await EnviarMensagem("Olá do Servidor 1!", "127.0.0.1", 5002);
            
            // Aguarda um pouco
            await Task.Delay(2000);
            
            // Envia mensagem do servidor 2 para o servidor 1
            Console.WriteLine("\nEnviando mensagem do Servidor 2 para o Servidor 1...");
            await EnviarMensagem("Olá do Servidor 2!", "127.0.0.1", 5001);
            
            // Aguarda um pouco para garantir que as mensagens sejam processadas
            await Task.Delay(2000);
            
            // Para os servidores
            servidor1.Stop();
            servidor2.Stop();
            
            Console.WriteLine("\nTeste concluído com sucesso!");
            Console.WriteLine("Pressione ENTER para sair...");
            Console.ReadLine();
        }
        
        static async Task<bool> EnviarMensagem(string mensagem, string enderecoIP, int porta)
        {
            try
            {
                using (TcpClient cliente = new TcpClient())
                {
                    // Configura um timeout para a conexão
                    var connectTask = cliente.ConnectAsync(enderecoIP, porta);
                    var timeoutTask = Task.Delay(5000); // 5 segundos de timeout
                    
                    // Aguarda a conexão ou o timeout
                    var completedTask = await Task.WhenAny(connectTask, timeoutTask);
                    
                    if (completedTask == timeoutTask)
                    {
                        Console.WriteLine("Tempo de conexão esgotado. Verifique o endereço IP e se o destinatário está online.");
                        return false;
                    }
                    
                    // Aguarda a conclusão da tarefa de conexão para capturar exceções
                    await connectTask;

                    using (NetworkStream stream = cliente.GetStream())
                    {
                        byte[] dados = Encoding.UTF8.GetBytes(mensagem);
                        await stream.WriteAsync(dados, 0, dados.Length);
                        Console.WriteLine($"Mensagem enviada para {enderecoIP}:{porta}");
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao enviar mensagem: {ex.Message}");
                return false;
            }
        }
    }
    
    class Servidor
    {
        private TcpListener _listener;
        private CancellationTokenSource _cts;
        private int _porta;
        private bool _running;
        
        public Servidor(int porta)
        {
            _porta = porta;
            _listener = new TcpListener(IPAddress.Any, porta);
            _cts = new CancellationTokenSource();
            _running = false;
        }
        
        public void Start()
        {
            if (_running)
                return;
                
            _listener.Start();
            _running = true;
            
            Task.Run(() => ListenForClients(_cts.Token));
        }
        
        public void Stop()
        {
            if (!_running)
                return;
                
            _cts.Cancel();
            _listener.Stop();
            _running = false;
            Console.WriteLine($"Servidor na porta {_porta} parado.");
        }
        
        private async Task ListenForClients(CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    _ = Task.Run(() => HandleClient(client));
                }
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                    Console.WriteLine($"Erro ao aceitar conexões: {ex.Message}");
            }
        }
        
        private async Task HandleClient(TcpClient client)
        {
            try
            {
                using (client)
                {
                    var stream = client.GetStream();
                    var buffer = new byte[4096];
                    var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                    
                    if (bytesRead > 0)
                    {
                        var message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        var remoteEndPoint = (IPEndPoint)client.Client.RemoteEndPoint;
                        
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"[Servidor {_porta}] Mensagem recebida de {remoteEndPoint.Address}:{remoteEndPoint.Port}: \"{message}\"");
                        Console.ResetColor();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao processar cliente: {ex.Message}");
            }
        }
    }
}
