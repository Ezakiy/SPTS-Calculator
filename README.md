# SPTS Calculator

A C# console application designed to calculate stat gains over a chosen period of time in **Super Power Training Simulator (SPTS)**.

## Features
- **Two Calculation Modes:** Switch between the **Smart Calculator** (supports abbreviated stat gains like `B`, `T`, `QA`, `QI`, `SX`, `SP` and combined time inputs) and the **Default Calculator**.
- **Stat & Tickrate Support:** Automatically applies the tickrate for Fist Strength (`0.72s`), Body Toughness (`1.25s`), Movement Speed (`2.0s`), Jump Force (`1.5s`), and Psychic Power (`1.5s`).
- **Flexible Timeframes:** Supports **seconds**, **minutes**, and **hours**, converting durations into total seconds and completed ticks via `Math.Floor`.
- **Interactive Menu & Info Panel:** Includes a loop menu and an animated Info Panel with usage instructions.

## How It Works
1. Choose an option from the main menu (**Smart Calculator**, **Default Calculator**, **Info Panel**, or **Exit**).
2. Select the stat you want to train (`FS`, `BT`, `MS`, `JF`, or `PP`).
3. Enter your gain per tick (e.g., `2.879QA` in Smart Calculator) and your training duration (e.g., `3 hours`).
4. View the calculated result and total time in seconds.

## Technologies Used
- C# (.NET Console Application)
- `System.Globalization` for culture-invariant number parsing
- `System.Threading` for console text animation

## Upcoming Changes
- Deeper input validation and error handling to prevent crashes on unexpected inputs.
- Code cleanup and refactoring for better readability and maintainability.
- Optional UI icons/polish for a cleaner console experience.

## Changelog

### v3.0.0
- **Smart Calculator:** Added support for abbreviated stat inputs (`B`, `T`, `QA`, `QI`, `SX`, `SP`), time expressions, and automatic scale adjustment on larger totals.

### v2.0.0
- **Introduction Message:** A simple message that says "SPTS Calculator" so you know that you have chosen the right APP.
- **Menu System:** Menu that allows you to select 4 different options, each one of them providing different funcionalities.
- **Informative Panel:** Panel that informs you how the application works.