using System;
using System.Collections.Generic;
using Jypeli;
using Jypeli.Assets;
using Jypeli.Controls;
using Jypeli.Widgets;

namespace My_Megis;

/// @author gr301859
/// @version 21.01.2025
/// <summary>
/// 
/// </summary>
public class My_Megis : PhysicsGame
{
    public override void Begin()
    {
        
        // luodaan maa
        Level.CreateBorders(1.0); // Create borders around the game world
        Level.Background.Color = Color.SkyBlue; // Set background color

        // Create the player character
        player = new PhysicsObject(50, 100); // Width: 50, Height: 100
        player.Shape = Shape.Rectangle; // Define the shape
        player.Color = Color.Red; // Set the color
        player.X = 0; // Set initial X position
        player.Y = 0; // Set initial Y position
        Add(player); // Add the character to the game world

        // Add controls for the player
        Keyboard.Listen(Key.Left, ButtonState.Down, Move, "Move left", new Vector(-200, 0));
        Keyboard.Listen(Key.Right, ButtonState.Down, Move, "Move right", new Vector(200, 0));
        Keyboard.Listen(Key.Up, ButtonState.Down, Jump, "Jump", 500.0);
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, Exit, "Exit the game");

        Camera.Follow(player); // Make the camera follow the player
        Camera.ZoomToLevel(); // Adjust the camera to fit the level
        
    
        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }
}
    /// läski
