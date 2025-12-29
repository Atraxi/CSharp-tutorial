using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwaLearning.Modules
{


    internal partial class PuzzleModuleWire : BaseModule
    {

        // Step 1: Declare variables 
        int WiresTotal; // total number of wires between 3 to 6 
        List<Wire> Wires; // the list containing indexes of wires
        List<string> WireColorList; // list of available colors
        int Strikes;


        // Step 2: Write down constructor to instantiate the module and its implementation

        public PuzzleModuleWire(int position) : base(position, true, null) // pass position of Timer to base (performed by BaseModule) and provide value for remaining base parameters. 
                                                                           // public conatructor is accessible element in the code or library
        {
            Strikes = 0; // at the beginning zero

            WiresTotal = Random.Shared.Next(3, 7); // min is inclusive and max value is exclusive

            WireColorList = ["yellow", "black", "blue", "red", "white"];

            Wires = new List<Wire>();

            for (int i = 0; i <= WiresTotal; i++) // 'i++' means 'i+1'
            //for(variable to use in the loop, and it's starting value; while this condition is true; do this between each cycle )
            {
                string randomColor = WireColorList[
                Random.Shared.Next(WireColorList.Count)]; // Next is the function which uses number of list elements as input parameter and returns the random number from the range of 1 to Count
                Wires.Add(new Wire(i+1, randomColor)); // adds another item to the list with the index i
            }
        }

        // Step 3: Error Handling
        public override string GetStrikeMessage()
        {
            return $"Strike! Total mistakes: {Strikes+1}";
        }

        public override void ModuleStrikeHandler()
        {
           // empty by design - mistake of a user has no impact
        }
    }
    }































