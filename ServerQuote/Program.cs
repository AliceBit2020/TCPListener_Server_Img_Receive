using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using System.Drawing;

namespace ServerQuote
{
    public struct Message
    {
        public string mes; // текст сообщения
        public string host; // имя хоста
        public string user; // имя пользователя
    }
    public class Program
    {
        
        static async Task Main(string[] args)
        {
            
            TcpListener tcpListener = new TcpListener(IPAddress.Any,49200);

            tcpListener.Start(); // Запускаем ожидание входящих запросов на подключение
            while (true)
            {
                
                TcpClient client = tcpListener.AcceptTcpClient();
                NetworkStream stream = client.GetStream();

              
                byte[] buffer = new byte[0x0001013f];
                int size=stream.Read(buffer,0,buffer.Length);//// блок
                
               
                using (FileStream fs = new FileStream("copy.jpg", FileMode.Create, FileAccess.Write))
                {
                    fs.Write(buffer, 0, size); // записываем только считанные байты
                }


                stream.Close();
                client.Close();

            }
            
        }

    }
}



//BinaryWriter writer = new BinaryWriter(fs);
//writer.Write(buffer);
//writer.Close();