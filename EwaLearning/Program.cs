// See https://aka.ms/new-console-template for more information
using EwaLearning;
using EwaLearning.Modules;

Console.WriteLine("Hello, World!");

// 1. Use Console WriteLine to introduce user to the game and give them choice of the level
// 2. Read what user says
// 3. If user input correct level then instantitate Bomb with user defined and level constrained parameters. 
// 4. As soon as the bomb is instantiated - StartBomb immediately and StartTimer immediately. - It will show the Bobm to the user and ask user to react - playing mode.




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
var returnedThingy = bomb.BombStart();
//TODO use this to clear & replace previous text
//Console.SetCursorPosition(0, Console.CursorTop - 1);
Console.WriteLine(
    bomb.BombStart()
    );
Console.ReadLine();