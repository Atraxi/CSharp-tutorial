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

/*
8.  DECLARATION INSTANTATION ASSIGMENT CALLING IMPLEMENTATION   
    
In TWINCAT

    - Declaring - Defines that a variable exists and its type
    - Instantiation - Creating an instance of a Function Block so it has its own internal state. 
    In TwinCAT, instantiation happens implicitly when the FB variable is declared. Calling it activates the instance’s logic. You do not explicitly allocate it like in C#.

NOTE: In TwinCAT Declaration of Variable becomes its instantiation at the same time!

    - Calling - Executing the Function Block’s code for the current PLC cycle.
    - Assigment - Setting values to variables or FB inputs/outputs. This copies a value into the FB instance’s variable. No execution happens by itself. It is just assigning value or another variable to the vairable.
    - Implementation - The implementation is the code body of a Function Block (FB), Function, or Program — the logic that runs when it is called.
         The FB declaration defines its interface (inputs, outputs, internals)
         The implementation is everything inside the FB body
         Every FB instance shares the same implementation but has its own state

In C#

    - Declaring - Defines a variable name and type, but no object yet. The variable exists, but it points to nothing (null) until instantiated.
    - Instantiation - Allocating a new object in memory. This creates a distinct object instance on the heap(area of memory).
   
NOTE: In C# and other langauges Declaration and Instantiation are two separated steps!

    - Calling - Invoking a method on an object. Executes code immediately. Unlike TwinCAT, this is not scan-based.
    - Assigment - Giving a variable a value or reference. For objects, assignment usually copies a reference, not the object itself.
    - Implementation - The implementation is the method bodies inside a class or struct.
        The class declaration defines the type and its members
        The implementation is the code inside methods and property bodies
        All objects of the class share the same implementation, but have separate data
  
Key Mental Model Difference

TwinCAT FBs:
Declaring an FB creates the instance. Calling it runs it each cycle.

C# classes:
Declaring does not equal instantiating. You must explicitly create objects with new.


NOTE: Declaration and Implementation don't have to be provided in the same place. 

NOTE: Class is not an object or thing by itself. You can instantiate class which is the action of creating an object of specific class. 


Recap:

Implementation - This is the step of code creation and it is only relevant at that stage. At that time you describe your class/type features, structure, behavior, functionalities. 

Declaring - I need the space in memory for later for the variable of specific type. Type is telling computer how much memory I need.

Assigment - Assigment affects state not existance. Put an object into a variable - the variable is now becomes this object. On memory level the value in the memory space is overriten.
Assigment happens in the constructor but not only. Assigment happens on various levels. Also : new Motor() - new in assigment actually means constructor and empty brackets runs the function.

Instantiation - I allocate memory for the instance of declared type. Instantiation is the act of creating a concrete instance at a specific memory location, and initializing it ther with specific values or paramters.
The core of the instantiation is to run the constructor function but for that you need memory allocation and memory zeroed. 
NOTE: If you don't provide declaration and assigment the program will actually do it for you behind your back!!!

Calling - Run the function. Brackets mean calling. CPU actually goes to the implementation of the function and reads the instruction translated to binary langauge. 


OBJECT VS FUNCTION
Object is a thing! It requires instantiation.
Function doesn't require instantiation.

Brackets, Parenthesis, Chevrons
*/


/* 
9. Brackets notation in programming 
  
  
Bracket = []   - for accessing arrays and lists elements, sometimes convenience for creating array or list
Parenthesis = () - function calls 
Braces = {} - implementation code, also used as container for loops/conditions 
Chevron = <> - used to define on hwhat type of data you are working - for instance list of strings or integers. 

*/


/*
10. Underscore '_' as not necessary input parameter
*/


/*
11. Function in csharp:

A function in c# works in a similar way to matlabe function but here it is a class that can be assigned to variable becoming an object that a developer writes implementation for. 
The definition of function is following: input parameter => implementation of the function.
The function has a set of fancy methods embeded to make using it nice and smoth.

 */

/*
var count = 5;
int index = count++; // index = count, and then count = count + 1
Console.WriteLine(index);//5
Console.WriteLine(count);//6

var count = 5;
int index2 = ++count; //  count = count + 1, and then index = count
Console.WriteLine(index);//6
Console.WriteLine(count);//6
 */