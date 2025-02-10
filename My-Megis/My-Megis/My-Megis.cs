
using Jypeli;
using Jypeli.Assets;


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
        
        //Tason luontia
        Level.CreateBorders(0, true);
        Level.Background.Color = Color.SkyBlue;
        Gravity = new Vector(0.0, -981.0);
        
        //Pelaajan luonti
        pelaaja1 = new PlatformCharacter(40, 40);
        Add(pelaaja1);

        LuoZombi(1, 10, 100);
        LuoZombi(3, 300, 10);
        
        //Aseen luotni ja sen sijainti
        pelaajan1Ase = new AssaultRifle(30, 10);
        pelaajan1Ase.FireRate = 1.5;
        pelaajan1Ase.ProjectileCollision = AmmusOsui;
        pelaajan1Ase.Position = new(20, 0);
        pelaaja1.Add(pelaajan1Ase);
        
        
        //Controllit
        Keyboard.Listen(Key.T, ButtonState.Down, AmmuAseella, "Ammu", pelaajan1Ase);
  
        Keyboard.Listen(Key.A, ButtonState.Down, LiikutaPelaajaa, null, new Vector(-30000, 0));
        Keyboard.Listen(Key.D, ButtonState.Down, LiikutaPelaajaa, null, new Vector(30000, 0));
        Keyboard.Listen(Key.Space, ButtonState.Pressed, () => Hyppy(300), "Pelaaja hyppää");
        
        //Kameran liike pelaajaan
        Camera.Follow(pelaaja1); 
        Camera.Zoom(2.5); 
        
        //Pelin lopetus napit
        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }

    //Pelaajan liike
    public void LiikutaPelaajaa(Vector vector)
    {
        pelaaja1.Push(vector);
    }

    //Pelaajan hyppy
    public void Hyppy(double voima)
    { 
        pelaaja1.Jump(voima);
    }
    
    public void AmmusOsui (PhysicsObject ammus, PhysicsObject kohde)
    {
        ammus.Destroy();
        if (kohde.Tag == "Vihu")
        {
            kohde.Destroy();
        }
    }
    
    //Aseen ampuminen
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

    //Zombin luoti (määrällä ja koordinaateilla)
    void LuoZombi(int määrä, double XArvo, double YArvo)
    {
        for (int i = 0; i < määrä; i++)
        {
            PhysicsObject zombi = new PhysicsObject(40, 40);
            zombi.Shape = Shape.Rectangle;
            zombi.X = XArvo;
            zombi.Y = YArvo;
            zombi.Mass = 15.0;
            zombi.Tag = "Vihu";
            Add(zombi);
        }
    }
}