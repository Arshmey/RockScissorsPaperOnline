using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RockPaperScissorsOnline.ServerLogic
{
    internal class ServerSend
    {

        public EnumServerSend EnumServerSend { get; private set; }
        public string ServerMessage { get; private set; }

        public ServerSend(EnumServerSend EnumServerSend, string ServerMessage)
        {
            this.EnumServerSend = EnumServerSend;
            this.ServerMessage = ServerMessage;
        }
    }
}
