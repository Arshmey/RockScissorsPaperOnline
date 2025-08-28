using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RockPaperScissorsOnline
{
    internal class SendAction
    {
        public ActionEnum Action { get; private set; }

        public SendAction(ActionEnum Action)
        {
            this.Action = Action;
        }
    }
}
