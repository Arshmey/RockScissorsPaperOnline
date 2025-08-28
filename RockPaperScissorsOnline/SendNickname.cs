using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RockPaperScissorsOnline
{
    internal class SendNickname
    {

        public string Nickname { get; private set; }

        public SendNickname(string Nickname)
        {
            this.Nickname = Nickname;
        }

    }
}
