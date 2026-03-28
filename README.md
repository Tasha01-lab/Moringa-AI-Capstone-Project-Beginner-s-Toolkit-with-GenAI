
# Moringa-AI-Capstone-Project-Beginner-s-Toolkit-with-GenAI
# Godot 4 + C# Beginner's Toolkit

This repository contains a beginner-friendly toolkit for learning **C# development** within the **Godot 4 Engine**. It includes a functional Player Controller script and a guide on setting up a modern, lightweight development environment using **VS Code** and **.NET 10.0**.

---

# How to Run This Project
If you want to test the movement script on your own machine:

1. **Install the Prerequisites:**
   Install the [.NET SDK](https://dotnet.microsoft.com/download) (I used version 10.0).
   Download **Godot Engine - .NET Edition** (C# support is only in this version).
   Install **VS Code** with the **C# Dev Kit** extension.

2. **Setup:**
   Clone this repository or download the ZIP.
   Open Godot, click **Import**, and select the `project.godot` file in this folder.
   Go to `Project > Tools > C# > Create C# Solution` to sync the code.

3. **Play:**
   Press **F5** in Godot. 
   Use the **Arrow Keys** or **WASD** to move the Godot icon around the screen!

---

# Project Structure 
**`Player.cs`**: The main C# script that handles keyboard input and movement.
**`Player.tscn`**: The Godot scene file containing the Player node and its icon.
**`project.godot`**: The main configuration file for the engine.
**`MyFirstGame.pdf`**: My full report including installation steps and AI reflections.

---

# What I Learned (AI Reflection)
Building this project taught me that the environment setup is often harder than the coding itself! 
**The .NET Trap:** I learned that C# only works in the **.NET Edition** of Godot, not the standard one.
**Delta Time:** I learned how to use `delta` to ensure the player moves at the same speed on every computer, regardless of frame rate.
**AI Collaboration:** Using AI helped me find hidden menus (like the Editor Settings) that aren't visible in the Project Manager.

---

# Troubleshooting
**No Autocomplete?** Make sure you opened the project first before checking Editor Settings.
**Build Errors?** Check if you have the .NET SDK installed. You can check this by typing `dotnet --version` in your terminal.