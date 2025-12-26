/*
Below I will provide various tips, tricks, rules and so on coming during learning sessions. They may be not related with each other but context and example for each should be provided. 

1. Types in csharp: 

In c sharp the class is actually creating a type which can be further used for defining variables, other classes and so on.
Another example is provided as list where list can be of type string or int for purpose of holding different type of data.
In the example below the class Timer is of type BaseModule -> Timer<BaseModule>. The capacity of an object to be of various type makes it generic (look for c# generic for more info)
*/

using System.Collections.Generic;
namespace documentation.examples {
    class Timer<BaseModule> : BaseModule
    {
        List<string> words;
        List<int> numbers;
    }
}

/*
2. Class visibility to other places: 
    A: Internal class is invisible for outside of the object, it hides it by default.
    B: Protected class ....
    C: Public class ....
    D: (Not written, empty space) class ....
    E: Private class ....

3. Getter and Setter
    
Getter and setter are actually functions! Getter and Setter shouldnt have side effects yet some operations on them are allowed like checks and conversions.
Below is presented how getters and setters can be defined: 
*/

private int _strikes; // it gives the variable strikes the getter and setter function so once the program will be initialized it will have those two functions
public void SetStrikes(int Value)
{
    _strikes = Value;  // this refers to the variable defined in the class to distinguish from strikes argument of the function 
    // the setter from perspective of this function allows an external source to give a value so it doesn't return anything by itself hence void
}

public int GetStrikes()
{
    return _strikes;
    // getter from perspective of this function is actually giving information to external elements so it returns the number of strikes
}

// Alternatively C# provides this short version for the same code above, everything that can be done above can be done here
public int _strikes { get; set; }

// EXAMPLE TO SHOW HOW IT IS USED
class ClassUsingStrikes
{

	public void DoStuff() // define public function
	{
		var strikableThing = (something with SetStrikes() defined on it); // variable inside function. This variable has functionality of SetStrikes. 
		int thing = 5; // define other variable
		...
        strikableThing.SetStrikes(thing); // call SetStrike where thing is the parameter and it will be assigned to _strikes variable internal to setter function
		...
        var recordedStrikes = strikableThing.GetStrikes();
		if (recordedStrikes == 5)
		{
			// this will be true
		}
	}
}

/*
4. Using extension in c#
  In Twincat I explicitely use the word super to refer to parent object:      
  super(position, true); // this means that it calls the constarctor of the parent class, with the arguments provided  in brackets
    C# uses just ": base()" for this purpose, see the example below:
*/

internal class Timer : BaseModule  //Timer class extends BaseModule
    {
    public Timer(int position, int remainingDuration) : base(position, true, null) 
	// public conatructor is accessible element in the code or library
    
	}
/* The way it works is following: the child object is passing its parameters to the parent: position of Timer is passed to position of base. But that refers only to parameters which exists in both objects!!!!
   Notice that the base has to provide arguments for its remaining parameters not defined in child object! 

/*
5. Parameter vs Argument in csharp
  They are synonyms. 
*/


/*
6. ABSTRACT 
 - The abstract class is defining functionality that is shared among anything that extends it. 
 - Abstract class needs an extension to be applied! You cannot directly create an object of abstract type. You always have to use it through creating a child. 
 - You can have an extra functionality that is not defined inside the class but you "force" children to provide implementation for it. (exactly like interface requests to implement functionalities. The interface however is mroe shallow as it doesn't have any functionality by itself)!) 
!!! There are exceptions on interfaces

*/

/*
7.  CONSTRUCTOR parameters
    - boolean variables are set to false if no value provided
    - question mark values means they can be skipped and it will default to null 
  See example below:
*/

internal abstract class BaseModule 
{
    // define variables for the class
    int Position = 0;
    bool IsFront;
    bool IsSolved;
    Timer? BombTimer; // variable type is Timer and we call it timer

	// constructor is a place for variables configuration and set up
	public BaseModule(int position, bool isFront, Timer? bombTimer) // defining constructor function in brackets provide parameters of it  

    {
        Position = position;
        IsFront = isFront;
        IsSolved = false;
        BombTimer = bombTimer;
    }
}


