//This script will be commented to show where Python knowledge was explored in MSCI-306 Creative Coding.
//And also for general explanation purposes.

//Most minigame systems like Hangman can be cleanly organized in a singular script.
//Controller scripts such as HangmanController (this script), handle the main mechanics of the game and win loss states.
//This is common practice that I have worked with and seen amidst the flow of various Game Arts projects. 

//PYTHON CONNECTION HERE: Libraries
//This is less drawing from python, but making a connection between similarities between python and C#.
//Many of these libraries allow the engine to know/access specific tools within the system.
//Otherwise we would need to code them up from scratch.
//A lot of these "tools" are for example, unity's ui (images, buttons, textboxes) and less visual systems like coroutines (timers & countdowns).
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine.VFX;

//Each script needs to announce its class declaration (private or public).
//This afffects whether other scripts within the same project can access & interact with this script.
//HangmanController will be public by default.
public class HangmanController : MonoBehaviour
{   
    //DRAWING FROM PYTHON HERE + CONNECTION: Variable Declaration Syntax
    //In python, it is usually inferred what type of datatype the variable is from what it is being assigned.
    //But in Unit C#, declaring variables needs to have a couple more steps.
    //There are usually three parts: class declaration, specific datatype, variable name.
    //The class decalration can be public, private, or a [SerializeField] for example.
    //Before typing a variable name, Unity C# wants to know its specific datatype: float, int, bool, string, GameObject, etc.

    //These variables will each create a reference in Unity's Inspector.
    //Which will hold various ui elements so the engine knows what it is referencing.
    //[SerializeField] makes this variable visible in the inspector (area in Unity to drag in references).
    //[SerializeField] also makes this variable to be unaffected by other scripts.
    [SerializeField] GameObject wordContainer;
    [SerializeField] GameObject keyboardContainer;
    [SerializeField] GameObject letterContainer;
    [SerializeField] GameObject[] hangmanStages;
    [SerializeField] GameObject letterButton;
    [SerializeField] TextAsset possibleWord;

    //DRAWING FROM PYTHON HERE: String Variable
    //C# also has its own version of string variables.
    //This string variable called "word" will hold data for what word is the current active word.
    private string word;
    //DRAWING FROM PYTHON HERE: Integer Variable
    //C# also has its own version of an integer variable.
    //Two integer variables are created here, but are not assigned to a value.
    //These will store values later.
    private int incorrectGuesses, correctGuesses;

    //Function: Called on start of game.
    //In this case, HangmanController will call two other functions on game start.
    void Start()
    {
        InitialiseButtons();
        InitialiseGame();
    }

    //Function: Generates the keyboard. 
    //This function will be called on start of game in Start().

    //PYTHON CONNECTION HERE: Functions
    //Python usually opens a function with "def" and ends with "return"
    //Unity C# does not always need a return at the end of the function if there is no data to return.
    //Once again, the class declaration shows up again.
    //As Unity projects often work with several scripts at a time each with many functions, 
    //it is important to specificy which ones can be accessed by other scripts/functions and which ones can't.
    private void InitialiseButtons()
    {   
        //DRAWING FROM PYTHON HERE: For Loop
        //We are creating an integer "i" and setting it to 65.
        //After the semicolon is the condition, check if "i" is less than or equal to 90.
        //If false, stop the loop.
        //If true, increase "i" by 1.
        //Why use 65 to 90 vs just starting at 0 and counting up?
        //Apparentely 65 - 90 correspond to uppercase A - Z in ASCII character encoding.
        //So when generating all the uppercase letters in the alphabet, 65 - 90 is used instead. Interesting.

        //Function: Goes through the alphabet to generate a keyboard for us VS manually.
        for(int i = 65; i <= 90; i++)
        {
            CreateButton(i);
        }
    }

    //Function: Starts up the game again by resetting data back to original state.
    private void InitialiseGame()
    {   
        //Reset incorrect and correct guesses back to 0.
        incorrectGuesses = 0;
        correctGuesses = 0;

        //Resets each button to be interactable again.
        //Each button currently has a system to become greyed out/no longer interactable after 1 click.
        //This is set up in the inspector.
        foreach(Button child in keyboardContainer.GetComponentsInChildren<Button>())
        {
            child.interactable = true;
        }

        //Resets and clears each displayed word in the ui display that shows the word.
        foreach(Transform child in wordContainer.GetComponentInChildren<Transform>())
        {
            Destroy(child.gameObject);
        }

        //Resets the hangman to its original state (Just the hangman base, poll, and rope).
        //Each part of the hangman is made of 2D "objects"
        //Setting it to false makes it hidden from the scene.
        foreach(GameObject stage in hangmanStages)
        {
            stage.SetActive(false);
        }

        //Generate a new word.
        //DRAWING FROM PYTHON HERE: upper()
        //Calling a built in function similar to Python's upper() for clean capitalization.
        //Unity's version of this is ToUpper().
        word = generateWord().ToUpper();

        foreach(char lettter in word)
        {
            var temp = Instantiate(letterContainer, wordContainer.transform);
        }
    }

    //DRAWING FROM PYTHON HERE: Passing Arguments
    //
    private void CreateButton(int i)
    {
        //Instantiating/Spawning 
        GameObject temp = Instantiate(letterButton, keyboardContainer.transform);
        temp.GetComponentInChildren<TextMeshProUGUI>().text = ((char)i).ToString();
        //Adds a parameter to the button.
        //On click, button will call CheckLetter() function for specified character passed through as argument.
        temp.GetComponent<Button>().onClick.AddListener(delegate { CheckLetter(((char)i).ToString()); });
    }

    //Function: Generate a random word based on possible words from a list.
    private string generateWord()
    {   
        //DRAWING FROM PYTHON HERE: Line Skips/Formatting with "\n".
        //Apparentely this also works in Unity C# too. Neat.
        string[] wordList = possibleWord.text.Split("\n");
        string line = wordList[Random.Range(0, wordList.Length - 1)];
        return line.Substring(0, line.Length - 1);
    }

    //Function: Identify if the letter selected is letter in word.
    private void CheckLetter(string inputLetter)
    {
        //DRAWING FROM PYTHON HERE: Booleans
        //I can declre this boolean in the beginning of the script.
        //But declaring it here makes it a private local variable only able to be accesse by this function.
        //Safer if I do not want any other functions in my script to accidentally access this variable and change it.
        bool letterInWord = false;

        //DRAWING FROM PYTHON HERE: For Loop
        //Declaring an int "i" and setting it to 0.
        //If "i" is less than the length of the word, add 1 until false.
        //Just goes through each letter in current active word.
        for(int i = 0; i < word.Length; i++)
        {
            //DRWING FROM PYTHON HERE: "if" Statements and Conditional Logic.
            //Checking for a condition before executing some logic.
            //Compares it to the letter player inputs.
            //If input letter is in current active word, call this if "statement"
            if(inputLetter == word[i].ToString())
            {   
                //Change boolean letterInWord to true
                letterInWord = true;
                //Add 1 to variable "correctGuesses"
                correctGuesses ++;
                //Reference the word container made in unity, and make it display the same letter as the player inputted.
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = inputLetter;
            }
        }
        //If letter selected is not in word,
        if(letterInWord == false)
        {   
            //Add 1 to variable "incorrectGuesses".
            incorrectGuesses++;

            //DRAWING FROM PYTHON: Arrays start at 0 hence incorrectGuesses - 1.
            hangmanStages[incorrectGuesses - 1].SetActive(true);
        }

        //Call CheckOutcome() function to see if a win or loss condition has been reached.
        CheckOutcome();
    }

    //Function: Define win loss condition and check if it has been met.
    private void CheckOutcome()
    {
        //Defining the Win Condition.
        if(correctGuesses == word.Length)
        {
            //Implementing visual feedback here.
            //DRAWING FROM PYTHON HERE: For Loop
            //Declaring a int "i", if "i" is less than the length of the word, then add 1 to "i".
            for(int i = 0; i < word.Length; i++)
            {   
                //Visual Feedback: Make the word text green.
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].color = Color.green;
            }

            //Calls the function "InitialiseGame", to restart the game after a 3 second time delay.
            Invoke("InitialiseGame", 3f);
        }

        //Defining the Lose Condition.
        //If incorrectGuesses reaches 6, then the game is a loss.
        //6 because I drew 6 parts of the hangman to be shown before it is completed.
        if(incorrectGuesses == 6)
        {
            //Implementing visual feedback here.
            //Python using for loop here.
            for(int i = 0; i < word.Length; i++)
            {   
                //Visual Feedback: Make the word text red.
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].color = Color.red;
                //Visual Feedback: Makes all the missing letters shown.
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = word[i].ToString();
            }

            //Calls the function "InitialiseGame", to restart the game after a 3 second time delay.
            Invoke("InitialiseGame", 3f);
        }
    }
}
