using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RockPaperScissorsOnline.ServerLogic
{
    internal class Compare
    {

        string retResult = string.Empty;

        public string CompareWinner(List<UserWithAction> userWithActions)
        {
            if (userWithActions[0].Action == userWithActions[1].Action)
            {
                retResult = "Ничья";
            }
            else if (userWithActions[0].Action == ActionEnum.Rock && userWithActions[1].Action == ActionEnum.Paper)
            {
                retResult = $"Победил {userWithActions[1].Nickname}, а {userWithActions[0].Nickname} проиграл";
            }
            else if (userWithActions[1].Action == ActionEnum.Rock && userWithActions[0].Action == ActionEnum.Paper)
            {
                retResult = $"Победил {userWithActions[0].Nickname}, а {userWithActions[1].Nickname} проиграл";
            }
            else if (userWithActions[0].Action == ActionEnum.Rock && userWithActions[1].Action == ActionEnum.Scissors)
            {
                retResult = $"Победил {userWithActions[1].Nickname}, а {userWithActions[0].Nickname} проиграл";
            }
            else if (userWithActions[1].Action == ActionEnum.Rock && userWithActions[0].Action == ActionEnum.Scissors)
            {
                retResult = $"Победил {userWithActions[0].Nickname}, а {userWithActions[1].Nickname} проиграл";
            }
            else if (userWithActions[0].Action == ActionEnum.Paper && userWithActions[1].Action == ActionEnum.Scissors)
            {
                retResult = $"Победил {userWithActions[1].Nickname}, а {userWithActions[0].Nickname} проиграл";
            }
            else if (userWithActions[1].Action == ActionEnum.Paper && userWithActions[0].Action == ActionEnum.Scissors)
            {
                retResult = $"Победил {userWithActions[0].Nickname}, а {userWithActions[1].Nickname} проиграл";
            }

            return retResult;
        }

    }
}
