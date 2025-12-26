using EwaLearning.Modules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwaLearning
{
    internal class Bomb
    {

        EwaLearning.Modules.Timer Timer;  // that means that we call the element of type Timer and we give it name Timer
        List<BaseModule>  // That creates the object of List type composed of BaseModule elements. You can create list of various type objects elements such as strings or integers and so on
            BombModulesList; // normally people dont specify that it has to be a list, they know from the context
            
        public Bomb()
        {
            //var theFirstThing = BombModulesList.First();
            
            //theFirstThing.HandleErrorActions();
        }
    }
}
