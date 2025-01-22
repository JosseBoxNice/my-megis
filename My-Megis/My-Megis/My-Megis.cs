
using Jypeli;


namespace My_Megis;

/// @author gr301859
/// @version 21.01.2025
/// <summary>
/// 
/// </summary>
public class My_Megis : PhysicsGame
{
    private PlatformCharacter pelaaja1;
    public override void Begin()
    {
        
<<<<<<< HEAD
        
        Level.CreateBorders(0.0,true); 
        Level.Background.Color = Color.SkyBlue; 
        Gravity = new Vector(0.0, -981.0);
        
        pelaaja1 = new PlatformCharacter(40, 40);
        Add(pelaaja1);
  
        Keyboard.Listen(Key.A, ButtonState.Down, LiikutaPelaajaa, null, new Vector(-1000, 0));
        Keyboard.Listen(Key.D, ButtonState.Down, LiikutaPelaajaa, null, new Vector(1000, 0));
        Keyboard.Listen(Key.Space, ButtonState.Down, () => Hyppy(100), "Pelaaja hyppää");

        
        

        Camera.Follow(pelaaja1); 
        Camera.ZoomToLevel(); 
=======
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
>>>>>>> c5f6a9bb09f04a066076514f55002156df759edd
        
    
        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }

    public void LiikutaPelaajaa(Vector vector)
    {
        pelaaja1.Push(vector);
    }

    public void Hyppy(double voima)
    { 
        pelaaja1.Jump(voima);
    }
}
