using System.Net.Sockets;
using System.Text;

namespace SistemaEscolarCS
{
    public class SocketClientService
    {
        private TcpClient? _client;
        private StreamWriter? _writer;
        private StreamReader? _reader;
        private Thread? _hiloEscucha;
        private bool _activo;

        private readonly object _syncLock = new(); 
        private readonly List<string> _historial = new();

        public event Action<string>? MensajeRecibido;

        public void Conectar(string host = "127.0.0.1", int port = 6000)
        {
            _client = new TcpClient(host, port);
            var stream = _client.GetStream();
            _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
            _reader = new StreamReader(stream, Encoding.UTF8);
            _activo = true;

            _hiloEscucha = new Thread(EscucharServidor) { IsBackground = true };
            _hiloEscucha.Start();
        }

        private void EscucharServidor()
        {
            try
            {
                while (_activo && _reader != null)
                {
                    string? linea = _reader.ReadLine();
                    if (linea == null) break;

                    lock (_syncLock)
                    {
                        _historial.Add(linea);
                    }
                    MensajeRecibido?.Invoke(linea);
                }
            }
            catch
            {
                MensajeRecibido?.Invoke("[Sistema] Conexión con servidor de sockets finalizada.");
            }
        }

        public void EnviarEvento(string mensaje)
        {
            try
            {
                lock (_syncLock)
                {
                    _writer?.WriteLine(mensaje);
                }
            }
            catch { }
        }

        public void Desconectar()
        {
            _activo = false;
            _client?.Close();
        }
    }
}