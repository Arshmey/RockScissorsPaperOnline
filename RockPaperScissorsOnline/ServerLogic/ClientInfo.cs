using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace RockPaperScissorsOnline.ServerLogic
{
    internal class ClientInfo
    {

        public string Nickname { get; private set; }
        public TcpClient Client { get; private set; }
        public NetworkStream ClientData { get; private set; }

        public ClientInfo(TcpClient Client, string Nickname)
        {
            this.Client = Client;
            this.ClientData = Client.GetStream();
            this.Nickname = Nickname;
        }

    }
}
