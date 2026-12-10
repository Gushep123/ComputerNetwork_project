using System.Net;
using System.Net.Sockets;
using System.Text;

Console.WriteLine("HEMS server starting...");
Socket SocketFD = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp); //return file handle for socket\
byte[] receive_buffer = new byte[1024];
try
{
    IPEndPoint stSockAddr = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 8023); //解析已知的ip 127.0.0.1 转化为IPAddress，端口号为8023
    SocketFD.Bind(stSockAddr);//绑定套接字到指定的IP地址和端口号
    SocketFD.Listen(10);//开始监听传入的连接请求，最大连接数为10
    while (true)
    {
        Console.WriteLine("Start accept.");
        Socket ConnectFD = SocketFD.Accept();//阻塞式 接受传入的连接请求，并返回一个新的套接字用于与客户端通信
        string Pending_data = "";
        while(true)
        {
            int bytes_received = ConnectFD.Receive(receive_buffer);//阻塞式 接收客户端发送的数据
            if(bytes_received == 0)
            {
                Console.WriteLine("Client disconnected.");
                break;
            }
            else 
            {
                string received_data = Encoding.ASCII.GetString(receive_buffer, 0, bytes_received);//将接收到的字节数据转换为字符串
                //Console.WriteLine(received_data);
                Pending_data += received_data;
                if (Pending_data.Contains("\r\n"))
                {
                    byte[] reply = Encoding.ASCII.GetBytes(Pending_data);
                    ConnectFD.Send(reply);
                    Console.WriteLine(Pending_data);
                    Pending_data = ""; //清空待处理数据
                }
            }
        }
        ConnectFD.Close();//关闭与客户端的连接
    }
}
catch (Exception e)
{
    Console.WriteLine(e.ToString());
}
finally
{
    SocketFD.Close();
}
return 0;



