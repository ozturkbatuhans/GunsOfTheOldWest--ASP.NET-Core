# GunsOfTheOldWest--ASP.NET-Core

## Overview
This project is a simple ASP.NET Core web application created as part of a programming assignment.  
It simulates a Wild West shooting game where players fire bullets at an enemy with random outcomes.  

The app includes screens for starting the game, winning, viewing a summary of player details, and reloading bullets.  
Data is managed in-memory, so restarting the app resets everything to the initial state.

---

## Features

- **Start Screen**  
  - Displays a circular shooting button with a dark gray border and silver fill.  
  - Shows the remaining bullet count (starts at 12).  
  - Clicking the button fires a bullet and generates a random number (0–10) to determine if the enemy is hit (0–3 = win).  
  - If bullets reach zero, redirects to the reload screen.  

- **Win Screen**  
  - Congratulates the player.  
  - Provides a form to enter **first name, last name, email, and phone number**.  
  - Includes validation for required fields and email format.  
  - Submit button leads to the summary screen.  
  - A back button returns to the start screen without resetting bullets.  

- **Summary Screen**  
  - Displays submitted player details along with the submission date.  
  - Includes an **"About the Author"** section.  
  - Back button returns to the start screen.  

- **Reload Screen**  
  - Offers three options to buy bullets:  
    - 2 for €1  
    - 7 for €4  
    - 12 for €7  
  - Buttons are rectangular with consistent styling and responsive layout.  
  - Clicking one adds the bullets and returns to the start screen.  

- **Visuals**  
  - Light gradient background on the start screen for visual appeal.  

---

## Technologies Used
- **ASP.NET Core (.NET 8)**  
- **C#** for backend logic  
- **Razor Pages** for views  
- **In-memory state management** via a singleton service  
- **HTML/CSS** for styling  
- **Model validation** with Data Annotations  

---

## Setup and Installation

1. Clone the repository:
   ```bash
   git clone "your github link"
   
2. Open the project in Visual Studio

3. Ensure .NET 8 SDK is installed.

4. Build and run the project (F5 or via IIS Express).

## Usage

Navigate to the root URL to start the game.
Click the shooting button to fire.
If you win, fill out the form and submit.
If bullets run out, buy more from the reload screen.
The app uses session-like in-memory storage, so bullets persist across pages until the app restarts.

## Author
Batuhan Ozturk
This project was developed for educational purposes to practice ASP.NET Core fundamentals, including controllers, views, models, and basic state management.
