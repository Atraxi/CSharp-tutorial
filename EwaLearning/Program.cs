// See https://aka.ms/new-console-template for more information
using EwaLearning;
using EwaLearning.Modules;

Console.WriteLine("Hello, World!");




// Running Bomb with timer and one Puzzle modeul


//Step 1: Declaration of variables

var list = new List<BaseModule>(); // declare the list of base modules, leave it an empty list
// { new EwaLearning.Modules.PuzzleModuleWire(1) } - you can pass the line above and the curly brackets together as the argument to the constructor instead of the variable "list"

// example:
//var bomb = new Bomb(
// new EwaLearning.Modules.Timer(0, 300), var list = new List<BaseModule>() { new EwaLearning.Modules.PuzzleModuleWire(1) } ); 


list.Add(new PuzzleModuleWire(1)); //Add elements to the list - so the one module I want. 


//Step 2: Instantiation with Bomb constructor
var bomb = new Bomb(
    
    timer: new EwaLearning.Modules.Timer(0, 300), puzzleModulesList: list 

    ); // we call here constractor by "new" and call it by parenthesis and the end. So vairbale named "bomb" has assigned instance of Bomb class.

                       
