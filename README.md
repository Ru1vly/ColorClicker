# ColorClicker

ColorClicker is a simple Windows desktop application built with WPF that allows a user to find a specific color on the screen and have the computer automatically double-click it. Enter a hex color code, and the bot will scan the entire screen for a matching pixel.

## How to Use

1.  **Launch the application**: Run the `ColorBot.exe`.
2.  **Enter Hex Code**: In the text box, type the hex color code of the pixel you want to find (e.g., `#FFFFFF` for white, `#FF3333` for red).
3.  **Click Search**: Press the "Search Pixel" button.
4.  **Action**: The application will scan the screen from top to bottom, left to right. If it finds a pixel matching the hex code, it will:
    *   Display a confirmation message with the pixel's coordinates.
    *   Move the mouse cursor to that location.
    *   Perform a double-click.

## Features

-   **Pixel Scanning**: Scans the entire virtual screen space for a target color.
-   **Automated Mouse Control**: Automatically moves the cursor and simulates a double-click.
-   **Simple UI**: A straightforward interface for entering the color code and initiating the scan.

## Technology Stack

-   **Language**: C#
-   **Framework**: WPF (Windows Presentation Foundation)
-   **Libraries**:
    -   `System.Drawing`: Used for handling `Bitmap`, `Graphics`, and `Color` objects.
    -   `System.Windows.Forms`: Used to get screen dimensions.
    -   `user32.dll`: A Windows library imported via P/Invoke to control the mouse cursor (`SetCursorPos`) and simulate clicks (`mouse_event`).

## What I Learned

This project was a great exercise for learning the following concepts:

-   **WPF**: Building a user interface with XAML and handling UI events.
-   **P/Invoke**: Importing and using native Windows DLL functions (`user32.dll`) in a C# application.
-   **Screen Manipulation**: Capturing the screen content into a `Bitmap` and analyzing pixel data.
-   **System Events**: Simulating low-level mouse inputs like clicks and movement.