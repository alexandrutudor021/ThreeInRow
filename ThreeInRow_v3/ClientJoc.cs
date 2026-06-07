using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;        
using System.Net.Sockets; 
using System.IO;

namespace ThreeInRow_v3
{
   internal class ClientJoc:IComunicator
    {


        private TcpClient _client;
        private NetworkStream _stream;
        private StreamWriter _writer;

        public event Action<string> MesajPrimit;

        public void Porneste()
        {
            _client = new TcpClient();

            Task.Run(() =>
            {
                try
                {
                    _client.Connect(SetariJoc.IP, SetariJoc.Port);
                    _stream = _client.GetStream();


                    _writer = new StreamWriter(_stream, Encoding.UTF8) { AutoFlush = true };

                    AscultaMesaje();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Eroare Client: " + ex.Message);
                }
            });
        }

        private void AscultaMesaje()
        {
            if (_stream == null) return;


            using (StreamReader reader = new StreamReader(_stream, Encoding.UTF8))
            {
                while (_client != null && _client.Connected)
                {
                    try
                    {
                        string mesaj = reader.ReadLine();
                        if (mesaj != null)
                        {

                            MesajPrimit?.Invoke(mesaj);
                        }
                    }
                    catch
                    {

                        break;
                    }
                }
            }
        }

        public void TrimiteMesaj(string mesaj)
        {
            try
            {
                if (_writer != null && _client != null && _client.Connected)
                {

                    _writer.WriteLine(mesaj);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Eroare la trimitere client: " + ex.Message);
            }
        }

        public void Opreste()
        {
            _writer?.Dispose();
            _stream?.Close();
            _client?.Close();
        }

    }
}
