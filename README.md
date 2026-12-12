# CreativeCodingFinal_Hangman

https://github.com/user-attachments/assets/bb75a5f9-4e93-4156-a70d-26610d7bb667

## About This Project

This project is a reconstruction of the popular game Hangman, made in Unity.

The ultimate goal of this project proposal is to recall techniques explored within Python and try to bridge them with Unity C#, exploring how the two coding languages crisscross, overlap, and differ.

## The Interface

This version of Hangman is constructed within a 9:16 aspect ratio. A 26-letter keyboard allows for player input, while a pole displaying the hangman sits near the top of the screen. In the middle of the screen is the word container, where the to-be-guessed word sits. 

## How Does it Work?

HangmanController works as a singular script that mananges all the functions for the game. It defines the variables that needs to be referenced in the Unity inspector. The script contains functions for on start, game initialization, keyboard initialization, word generation, letter checker, and win and loss state conditional checks.
