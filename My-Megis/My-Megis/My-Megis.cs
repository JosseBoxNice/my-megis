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
    AssaultRifle pelaajan1Ase;
    public override void Begin()
    {
        
        
        Level.CreateBorders(0.5, true); 
        Level.Background.Color = Color.SkyBlue; 
        Gravity = new Vector(0.0, -981.0);
        
        pelaaja1 = new PlatformCharacter(40, 40);
        Add(pelaaja1);
        
        pelaajan1Ase = new AssaultRifle(30, 10);
        pelaajan1Ase.FireRate = 5;
        pelaajan1Ase.ProjectileCollision = AmmusOsui;
        pelaajan1Ase.Position = pelaaja1.Position;
        pelaaja1.Add(pelaajan1Ase);
         
        Keyboard.Listen(Key.T, ButtonState.Down, AmmuAseella, "Ammu", pelaaja1);
  
        Keyboard.Listen(Key.A, ButtonState.Down, LiikutaPelaajaa, null, new Vector(-30000, 0));
        Keyboard.Listen(Key.D, ButtonState.Down, LiikutaPelaajaa, null, new Vector(30000, 0));
        Keyboard.Listen(Key.Space, ButtonState.Pressed, () => Hyppy(300), "Pelaaja hyppää");
        
        Camera.Follow(pelaaja1); 
        Camera.Zoom(1.5); 
        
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
    
    void AmmusOsui (PhysicsObject ammus, PhysicsObject kohde)
    {
        //ammus.destroy();
    }
    
    void AmmuAseella(PlatformCharacter pelaaja)
    {
        PhysicsObject ammus = pelaaja.Weapon.Shoot();
    
        if(ammus != null)
        {
            //ammus.Size *= 3;
            //ammus.Image = ...
            //ammus.MaximumLifetime = TimeSpan.FromSeconds(2.0);
        }
    }
}
