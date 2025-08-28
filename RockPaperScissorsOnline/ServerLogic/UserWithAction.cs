using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RockPaperScissorsOnline.ServerLogic
{
    internal class UserWithAction
    {

        public string Nickname { get; private set; }
        public ActionEnum Action { get; private set; }

        public UserWithAction(string Nickname, ActionEnum Action)
        {
            this.Nickname = Nickname;
            this.Action = Action;
        }

    }
}
