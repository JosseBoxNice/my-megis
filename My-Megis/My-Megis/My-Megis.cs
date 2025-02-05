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
    private PlatformCharacter pelaaja1;
    private AssaultRifle pelaajan1Ase;
    public override void Begin()
    {
        
        ///Tason luontia
        Level.CreateBorders(0, true); 
        Level.Background.Color = Color.SkyBlue; 
        Gravity = new Vector(0.0, -981.0);
        
        ///Pelaajan luonti
        pelaaja1 = new PlatformCharacter(40, 40);
        Add(pelaaja1);
        
        ///Aseen luotni ja sen sijainti
        pelaajan1Ase = new AssaultRifle(30, 10);
        pelaajan1Ase.FireRate = 5;
        pelaajan1Ase.ProjectileCollision = AmmusOsui;
        pelaajan1Ase.Position = new(50, 0);
        pelaaja1.Add(pelaajan1Ase);
        
        ///Zombi vihun luonti
        PhysicsObject zombi = new PhysicsObject(40, 40);
        zombi.Shape = Shape.Rectangle;
        zombi.Mass = 15.0;
        Add(zombi);
        
        ///Controllit
        Mouse.Listen(MouseButton.Left, ButtonState.Down, AmmuAseella, "Ammu", pelaajan1Ase);
  
        Keyboard.Listen(Key.A, ButtonState.Down, LiikutaPelaajaa, null, new Vector(-30000, 0));
        Keyboard.Listen(Key.D, ButtonState.Down, LiikutaPelaajaa, null, new Vector(30000, 0));
        Keyboard.Listen(Key.Space, ButtonState.Pressed, () => Hyppy(300), "Pelaaja hyppää");
        
        ///Kameran liike pelaajaan
        Camera.Follow(pelaaja1); 
        Camera.Zoom(1.5); 
        
        ///Pelin lopetus napit
        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }

    ///Pelaajan liike
    public void LiikutaPelaajaa(Vector vector)
    {
        pelaaja1.Push(vector);
    }

    ///Pelaajan hyppy
    public void Hyppy(double voima)
    { 
        pelaaja1.Jump(voima);
    }
    
    void AmmusOsui (PhysicsObject ammus, PhysicsObject kohde)
    {
        //ammus.destroy();
    }
    
    ///Aseen ampuminen
    void AmmuAseella(AssaultRifle pelaajan1Ase)
    {
        PhysicsObject ammus = pelaajan1Ase.Shoot();
    
        if(ammus != null)
        {
            //ammus.Size *= 3;
            //ammus.Image = ...
            //ammus.MaximumLifetime = TimeSpan.FromSeconds(2.0);
        }
    }
}
