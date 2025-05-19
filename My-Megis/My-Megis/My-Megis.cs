using System;
using System.Collections.Generic;
using System.Data;
using Jypeli;
using Jypeli.Assets;
using Jypeli.Controls;
using Jypeli.Widgets;

namespace My_Megis;

/// @author gr301859
/// @version 13.2.2025
/// <summary>
/// 
/// </summary>

public class Vihu : PlatformCharacter
{
    public IntMeter elamalaskuri = new IntMeter(2, 0, 2);
    public IntMeter Elamalaskuri { get { return elamalaskuri; } }

    public Vihu(double leveys, double korkeus)
        : base(leveys, korkeus)
    {
        elamalaskuri.LowerLimit += delegate { this.Destroy(); };
    }
}
   
public class My_Megis : PhysicsGame
{
    private PlatformCharacter pelaaja1;
    public override void Begin()
    {
        
        //Tason luontia
        Level.Background.Color = Color.Black;
        Gravity = new Vector(0.0, -981.0);
        LuoKentta();
        
        //Pelaajan luonti
        pelaaja1 = new PlatformCharacter(40, 40);
        pelaaja1.X = -500;
        pelaaja1.Y = -500;
        pelaaja1.Image = LoadImage("tammone_vitun_kreisi_tyyppi");
        pelaaja1.Tag = "pelaaja";
        Add(pelaaja1);
        
        Vihu hemmo = new Vihu(30, 35);
        hemmo.X = -10;
        hemmo.Color = Color.Red;
        hemmo.Tag = "hemmo";
        hemmo.Image = LoadImage("goblininpoikanen");
        AddCollisionHandler(hemmo, VihuTormaa);
        
        //Goblinin aivo toiminta (hyvin tyhmä gobolini)
        FollowerBrain aivot = new FollowerBrain("pelaaja");
        aivot.Speed = 80;                 // Millä nopeudella kohdetta seurataan
        aivot.DistanceFar = 10000;          // Etäisyys jolla aletaan seurata kohdetta
        aivot.DistanceClose = 10;        // Etäisyys jolloin ollaan lähellä kohdetta
        hemmo.Brain = aivot;
        
        Add(hemmo);
        aivot.Active = true;
        
        //Aseen luotni ja sen sijainti
        pelaaja1.Weapon = new AssaultRifle(30, 10);
        pelaaja1.Weapon.FireRate = 2;
        pelaaja1.Weapon.ProjectileCollision = AmmusOsui;
        pelaaja1.Weapon.Ammo.Value = 100;
        pelaaja1.Weapon.Position = pelaaja1.Position;
        pelaaja1.Add(pelaaja1.Weapon);
        
        //Controllit
        Keyboard.Listen(Key.T, ButtonState.Down, AmmuAseella, "Ammu", pelaaja1);
  
        Keyboard.Listen(Key.A, ButtonState.Down, LiikutaPelaajaa, null, -100.0);
        Keyboard.Listen(Key.D, ButtonState.Down, LiikutaPelaajaa, null, 100.0);
        Keyboard.Listen(Key.Space, ButtonState.Pressed, () => Hyppy(300), "Pelaaja hyppää");
        
        //Kameran liike pelaajaan
        Camera.Follow(pelaaja1); 
        Camera.Zoom(3); 
        
        //Pelin lopetus napit
        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }
    
    void LuoKentta()
    {
        //1. Luetaan kuva uuteen ColorTileMappiin.
        ColorTileMap ruudut = ColorTileMap.FromLevelAsset("Mappi");
  
        //2. Kerrotaan mitä aliohjelmaa kutsutaan, kun tietyn värinen pikseli tulee vastaan kuvatiedostossa.
        ruudut.SetTileMethod(Color.Black,  LuoTaso);
  
        //3. Execute luo kentän
        //   Parametreina leveys ja korkeus
        ruudut.Execute(17, 15);
    }
    
    void LuoTaso(Vector paikka, double leveys, double korkeus)
    {
        PhysicsObject taso = PhysicsObject.CreateStaticObject(leveys, korkeus);
        taso.Position = paikka;
        taso.CollisionIgnoreGroup = 1;
        Add(taso);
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
        
        if (kohde.Tag == "hemmo" && kohde is Vihu vihu)
        {
            vihu.Elamalaskuri.Value--;
        } 
    }
    
    // Aseen ampuminen
    public void AmmuAseella(PlatformCharacter pelaaja)
    {
        // Tarkistetaan onko ase olemassa
        if (pelaaja.Weapon == null)
        {
            MessageDisplay.Add("Ei asetta käytettävissä!");
            return;
        }

        // Ammutaan aseella
        PhysicsObject ammus = pelaaja.Weapon.Shoot();
        if (ammus != null)
        {
            ammus.IgnoresCollisionResponse = true;
            ammus.IsUpdated = true;
            ammus.Tag = "Ammus";
            ammus.MaximumLifetime = TimeSpan.FromSeconds(2);  // Varmuuden vuoksi
            ammus.Size *= 1.5;
            ammus.CollisionIgnoreGroup = 0;
            ammus.Velocity = pelaaja.Weapon.AbsoluteAngle.GetVector() * 500;
        }
    }
    
    
    void VihuTormaa(PhysicsObject tormaaja, PhysicsObject kohde)
    {
           
    }
}