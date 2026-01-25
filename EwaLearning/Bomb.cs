using EwaLearning.Modules;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwaLearning
{
    internal class Bomb
    {

        EwaLearning.Modules.Timer Timer;  //  We are declaring variable called "Timer" of a type Timer defined in Modules in EwaLearning namespace.

        List<BaseModule> PuzzleModulesList; // That declares the object of List type composed of BaseModule elements. You can have list of various type objects elements such as strings or integers and so on
                                          // normally people dont specify that it has to be a list, they know from the context

        public Bomb(EwaLearning.Modules.Timer timer, List<BaseModule> puzzleModulesList)
        {

            Timer = timer;
            PuzzleModulesList = puzzleModulesList;
        }
        public string BombStart()
        {
            Timer.StartTimer();

            return $"Your Timer Started! Disarm the bomb";
                
            // The target functionality: user will se the bomb and the text to display
        }



    }
}
