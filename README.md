# SPTS Calculator

A C# console application designed to calculate exact stat gains over a chosen period of time in **Super Power Training Simulator (SPTS)**.

## Features
- **Stat & Tickrate Support:** Automatically applies the exact tickrate for Fist Strength (`0.72s`), Body Toughness (`1.25s`), Movement Speed (`2.0s`), Jump Force (`1.5s`), and Psychic Power (`1.5s`).
- **Flexible Timeframes:** Accepts input in **seconds**, **minutes**, or **hours**, automatically converting them to calculate completed ticks.
- **Accurate Tick Calculation:** Uses `Math.Floor` to ensure only fully completed game ticks are counted, formatting large outputs for easy readability.
- **Input Validation:** Handles case sensitivity, extra whitespace, and invalid selections gracefully.

## How It Works
1. Choose the stat you want to train (`FS`, `BT`, `MS`, `JF`, or `PP`).
2. Enter your current gain per tick on that stat.
3. Choose the time unit (`seconds`, `minutes`, or `hours`) and enter the duration.
4. View the total seconds, completed ticks, and total stat gained.

## Technologies Used
- C# (.NET Console Application)
- `System.Globalization` for culture-invariant number parsing

## Upcoming Changes
- More verifications and validations.
- Add Icons for more quality.
- Smart Calculator.
- Animated text in the Info Panel.


## ChangeLog v2.0.0
- **Introduction Message:** A simple message that says "SPTS Calculator" so you know that you have chosen the right APP.
- **Menu System:** Menu that allows you to select 4 different options, each one of them providing different funcionalities.
- **Informative Panel:** Panel that informs you how the application works.