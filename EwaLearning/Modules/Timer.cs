using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace EwaLearning.Modules
{
    /// <summary>
    /// Timer is a class defined to create "Timer Module" from the game. It inherites all rules(features) that base module (BombModule) because it extends it. \
    /// A class is defining a new type that can be used as type of variable, or even type of another class, so seems like type is usable as an arbitrary element.  
    /// </summary> 


    internal class Timer: BaseModule  //Timer class extends BaseModule
    {

        int RemainingDuration;
        public int Strikes { get; set; } // Strikes is a variable being a function with getter and setter function enabling management of strikes from external elements. 

        public Timer(int position, int remainingDuration) : base(position, true, null) // pass position of Timer to base (performed by BaseModule) and provide value for remaining base parameters. 
        // public conatructor is accessible element in the code or library
        {
            Strikes = 0;



            RemainingDuration = remainingDuration;
        }

        public override string GetStrikeMessage()
        {
            throw new NotImplementedException();
        }

        public override void ModuleStrikeHandler()
        {
            throw new NotImplementedException();
        }
    }
}
