//Python explanation here about libraries.
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine.VFX;


public class HangmanController : MonoBehaviour
{   
    //Python explanation here about variable syntax.

    //These variables will each create a reference in Unity's Inspector.
    //Which will hold various ui elements so the engine knows what it is referencing.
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

    void Start()
    {
        InitialiseButtons();
        InitialiseGame();
    }

    //Python explanation here about functions
    private void InitialiseButtons()
    {   
        //DRAWING FROM PYTHON HERE: For Loop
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
        //DRAWING FROM PYTHON HERE: ToUpper()
        //Calling a built in function ToUpper() for cleaner capitalisation.
        word = generateWord().ToUpper();

        foreach(char lettter in word)
        {
            var temp = Instantiate(letterContainer, wordContainer.transform);
        }
    }

    //Python explanation here about passing arguments.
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
        //Drawing From Python Here: Line Skips/Formatting with "\n".
        string[] wordList = possibleWord.text.Split("\n");
        string line = wordList[Random.Range(0, wordList.Length - 1)];
        return line.Substring(0, line.Length - 1);
    }

    //Function: Identified if the letter selected is in the word.
    private void CheckLetter(string inputLetter)
    {
        //Python explanation about booleans here.
        bool letterInWord = false;

        //Python explanation about for loop here.
        //Goes through each letter in current active word.
        for(int i = 0; i < word.Length; i++)
        {
            //Python explanation about if statements and conditional logic.
            //Compares it to the letter player inputs.
            //If input letter is in current active word, call this if "statement"
            if(inputLetter == word[i].ToString())
            {
                letterInWord = true;
                correctGuesses ++;
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].text = inputLetter;
            }
        }
        if(letterInWord == false)
        {
            incorrectGuesses++;

            //From Python: Arrays start at 0 hence incorrectGuesses - 1.
            hangmanStages[incorrectGuesses - 1].SetActive(true);
        }

        CheckOutcome();
    }

    private void CheckOutcome()
    {
        //Check if there is a win or lose.

        //Defining the Win Condition.
        if(correctGuesses == word.Length)
        {
            //Implementing visual feedback here.
            //Python using for loop here.
            for(int i = 0; i < word.Length; i++)
            {   
                //Visual Feedback: Make the word text green.
                wordContainer.GetComponentsInChildren<TextMeshProUGUI>()[i].color = Color.green;
            }

            //Calls the function "InitialiseGame", to restart the game after a 3 second time delay.
            Invoke("InitialiseGame", 3f);
        }

        //Defining the Lose Condition.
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
