using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwaLearning
{
    internal interface IStrikeHandler
    {
        public void StrikeHandler();

        public string GetStrikeMessage();
    }
}
