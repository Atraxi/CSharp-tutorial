using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwaLearning.Modules // namespace is organized like a folder
{
    internal abstract class BaseModule : IStrikeHandler // colon notation is equivalent of twincat "IMPLEMENTS" for interface and it is also an equivalent of twincat "EXTENDS" for non interface elements 
    {
        // define variables for the class
        int Position = 0;
        bool IsFront;
        bool IsSolved;
        Timer? BombTimer; // variable type is Timer and we call it timer
        // type with the question mark says that it should be Timer type but doesnt have to be. So Timer or leave empty - otherwise it will be an error.

        // constructore for class
        public BaseModule(int position, bool isFront, Timer? bombTimer) // defining constructor function in brackets provide parameters of it  
        {
            // constructor is a place for variables configuration and set up
            Position = position;
            IsFront = isFront;
            IsSolved = false;
            BombTimer = bombTimer;
        }

        public abstract string GetStrikeMessage();
      

        // Error handling

        public void StrikeHandler()
        {
            if (BombTimer != null)//in C# the ! symbol means not, so it means if the given module has no a null timer = puzzle module
            {
                //Increase the count of how many strikes
                BombTimer.Strikes = BombTimer.Strikes + 1; // this can done by:BombTimer.strikes++;
            }
            ModuleStrikeHandler();
        }

        public abstract void ModuleStrikeHandler();
        


    }
}
