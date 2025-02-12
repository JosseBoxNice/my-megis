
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
        pelaaja1.Image = LoadImage("tammone_vitun_kreisi_tyyppi");
        Add(pelaaja1);

        LuoZombi(1, 10, 100);
        LuoZombi(3, 300, 10);
        
        //Aseen luotni ja sen sijainti
        pelaaja1.Weapon = new AssaultRifle(30, 10);
        pelaaja1.Weapon.FireRate = 2;
        pelaaja1.Weapon.ProjectileCollision = AmmusOsui;
        pelaaja1.Weapon.Ammo.Value = 10;
        pelaaja1.Weapon.Position = pelaaja1.Position;
        pelaaja1.Add(pelaaja1.Weapon);
        
        //Controllit
        Keyboard.Listen(Key.T, ButtonState.Down, AmmuAseella, "Ammu", pelaaja1.Weapon);
  
        Keyboard.Listen(Key.A, ButtonState.Down, LiikutaPelaajaa, null, -100.0);
        Keyboard.Listen(Key.D, ButtonState.Down, LiikutaPelaajaa, null, 100.0);
        Keyboard.Listen(Key.Space, ButtonState.Pressed, () => Hyppy(300), "Pelaaja hyppää");
        
        //Kameran liike pelaajaan
        Camera.Follow(pelaaja1); 
        Camera.Zoom(2.5); 
        
        //Pelin lopetus napit
        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }

    //Pelaajan liike
    public void LiikutaPelaajaa(double vector)
    {
        pelaaja1.Walk(vector);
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
    void AmmuAseella(AssaultRifle pelaaja1.Weapon)
    {
        PhysicsObject ammus = pelaaja1.Weapon.Shoot();
    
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