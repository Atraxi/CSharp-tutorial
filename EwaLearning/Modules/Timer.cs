using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace EwaLearning.Modules
{
    /// <summary>
    /// Timer is a class defined to create "Timer Module" from the game. It inherites all rules(features) that base module (BombModule) because it extends it. \
    /// A class is defining a new type that can be used as type of variable, or even type of another class, so seems like type is usable as an arbitrary element.  
    /// </summary> 


    internal class Timer: BaseModule  //Timer class extends BaseModule
    {

        private static int RemainingDuration;
        public int Strikes { get; set; } // Strikes is a variable being a function with getter and setter function enabling management of strikes from external elements. 

        public Timer(int position, int remainingDuration) : base(position, true, null) // pass position of Timer to base (performed by BaseModule) and provide value for remaining base parameters. 
        // public conatructor is accessible element in the code or library
        {
            Strikes = 0;
            RemainingDuration = remainingDuration;
        }


        public void StartTimer()
        {   
            // timer variable has assigned function (csharp type of function which is object of the function class). The definition of function is following: input parameter => implementation of the function.

            // my current cs file is requesting the exclusive use of the system timer until release 
            var timer = new System.Timers.Timer(TimeSpan.FromSeconds(1));
            timer.Elapsed += OnTimedEvent; // time elapsed triggers method. '+=' adds the capacity to trigger multiple methods once timer elapsed
            
            timer.Start();

        }

        private static void OnTimedEvent(Object? source, ElapsedEventArgs e)
        {
            RemainingDuration--;  // this is mathematical "minus" used double to decrease value by one unit. 

            //Console.WriteLine(RemainingDuration); // write the remaining time to the console
            
            if (RemainingDuration <= 0) // if value 0 (or lower)
            {
                ((System.Timers.Timer?)source)?.Dispose();
                //TODO time has run out, the user has lost! End the game
            }
            Console.WriteLine("The Elapsed event was raised at {0:HH:mm:ss.fff}", e.SignalTime);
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


