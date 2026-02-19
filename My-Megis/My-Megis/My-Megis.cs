using System;
using System.Collections.Generic;
using Jypeli;
using Jypeli.Assets;
using Silk.NET.OpenGL;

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
    private int pelaajanElamat = 5;
    private PhysicsObject megis;
    private Vihu hemmo;
    private List<Vihu> vihut = new List<Vihu>();

    private List<Widget> elamat = new List<Widget>();

    public override void Begin()
    {
        ClearAll();
        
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
        AddCollisionHandler(pelaaja1, megis, pelaajaTormasi);
        
        foreach(Vihu hemmo in vihut)
        {
            AddCollisionHandler(hemmo, pelaaja1, VihuTormaa);
        }
        
        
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

        // Valo efektin luonti
        Image valo = LoadImage("transparent_light.png");
        GameObject valoefekti = new GameObject(Screen.Width / 3, Screen.Height / 3);
        valoefekti.Image = valo;
        Add(valoefekti, 1);
        Layers[1].RelativeTransition = new Vector(0, 0);

        LuoElamat();

        //Pelin lopetus napit
        PhoneBackButton.Listen(ConfirmExit, "Lopeta peli");
        Keyboard.Listen(Key.Escape, ButtonState.Pressed, ConfirmExit, "Lopeta peli");
    }

    // Luo pelaajan elämät
    private void LuoElamat()
    {
        Layers[2].RelativeTransition = new Vector(0, 0);
        Vector pos = new Vector(85, 120);

        for (int i = 0; i < 5; i++)
        {
            Widget elama = new(10, 10);
            elama.Image = LoadImage("health");
            elama.Position = pos += new Vector(15, 0);
            elamat.Add(elama);
            Add(elama, 2);
        }
    }

    // Aliohjelma jota kutsutaan kun pelaaja osuu megikseen
    private void pelaajaTormasi(PhysicsObject tormaaja, PhysicsObject kohde)
    {
        PeliPaattyi(); 
    }

    private void PeliPaattyi()
    {
        StopAll();
        ClearControls();

        GameObject background = new(Screen.Width / 3, Screen.Height / 3);
        if (elamat.Count > 0)
        {
            background.Image = LoadImage("voitit-pelin");
        }
        else
        {
            background.Image = LoadImage("havisit-pelin");
        }
        Add(background, 2);

        MultiSelectWindow havisitPelin = new MultiSelectWindow("Hävisit pelin", "Aloita alusta", "Lopeta peli");
        Add(havisitPelin, 2);

        havisitPelin.AddItemHandler(0, Begin);
        havisitPelin.AddItemHandler(1, Exit);
    }

    private void LuoKentta()
    {
        //1. Luetaan kuva uuteen ColorTileMappiin.
        ColorTileMap ruudut = ColorTileMap.FromLevelAsset("Mappi");
  
        //2. Kerrotaan mitä aliohjelmaa kutsutaan, kun tietyn värinen pikseli tulee vastaan kuvatiedostossa.
        Image horTiili = LoadImage("horisontal-brick");
        ruudut.SetTileMethod(Color.Black, HorTiilet, horTiili);
        Image ldTiili = LoadImage("left-down-brick");
        ruudut.SetTileMethod(Color.DarkGray,  LdTiilet, ldTiili);
        Image verTiili = LoadImage("vertical-brick");
        ruudut.SetTileMethod(Color.DarkGreen,  VerTiilet, verTiili);
        Image luTiili = LoadImage("up-left-brick");
        ruudut.SetTileMethod(Color.DarkJungleGreen,  LuTiilet, luTiili);
        Image ruTiili = LoadImage("rigth-up-brick");
        ruudut.SetTileMethod(Color.DarkRed,  RuTiilet, ruTiili);
        Image rdTiili = LoadImage("right-down-brick");
        ruudut.SetTileMethod(Color.DarkTurquoise,  RdTiilet, rdTiili);


        ruudut.SetTileMethod(Color.Gold, LuoMegis);
        Image vihu = LoadImage("goblininpoikanen");
        ruudut.SetTileMethod(Color.Red, LuoVihu, vihu);

        //3. Execute luo kentän
        //   Parametreina leveys ja korkeus
        ruudut.Execute(17, 15);
    }

    private void LuoVihu(Vector paikka, double leveys, double korkeus, Image vihu)
    {
        // Goblinin luonti
        hemmo = new Vihu(30, 35);
        hemmo.Position = paikka;
        hemmo.Color = Color.Red;
        hemmo.Tag = "hemmo";
        hemmo.Image = vihu;

        //Goblinin aivo toiminta (hyvin tyhmä gobolini)
        FollowerBrain aivot = new FollowerBrain("pelaaja");
        aivot.Speed = 80;                 // Millä nopeudella kohdetta seurataan
        aivot.DistanceFar = 10000;          // Etäisyys jolla aletaan seurata kohdetta
        aivot.DistanceClose = 10;        // Etäisyys jolloin ollaan lähellä kohdetta
        hemmo.Brain = aivot;
        aivot.Active = true;

        vihut.Add(hemmo);
        Add(hemmo);
    }

    // Tason palikoiden luonti
    private void HorTiilet(Vector paikka, double leveys, double korkeus, Image kuva)
    {
        PhysicsObject taso = PhysicsObject.CreateStaticObject(leveys, korkeus);
        taso.Position = paikka;
        taso.CollisionIgnoreGroup = 1;
        taso.Image = kuva;
        Add(taso);
    }
    private void VerTiilet(Vector paikka, double leveys, double korkeus, Image kuva)
    {
        PhysicsObject taso = PhysicsObject.CreateStaticObject(leveys, korkeus);
        taso.Position = paikka;
        taso.CollisionIgnoreGroup = 1;
        taso.Image = kuva;
        Add(taso);
    }
    private void LdTiilet(Vector paikka, double leveys, double korkeus, Image kuva)
    {
        PhysicsObject taso = PhysicsObject.CreateStaticObject(leveys, korkeus);
        taso.Position = paikka;
        taso.CollisionIgnoreGroup = 1;
        taso.Image = kuva;
        Add(taso);
    }
    private void LuTiilet(Vector paikka, double leveys, double korkeus, Image kuva)
    {
        PhysicsObject taso = PhysicsObject.CreateStaticObject(leveys, korkeus);
        taso.Position = paikka;
        taso.CollisionIgnoreGroup = 1;
        taso.Image = kuva;
        Add(taso);
    }
    private void RuTiilet(Vector paikka, double leveys, double korkeus, Image kuva)
    {
       PhysicsObject taso = PhysicsObject.CreateStaticObject(leveys, korkeus);
        taso.Position = paikka;
        taso.CollisionIgnoreGroup = 1;
        taso.Image = kuva;
        Add(taso);
    }
    private void RdTiilet(Vector paikka, double leveys, double korkeus, Image kuva)
    {
       PhysicsObject taso = PhysicsObject.CreateStaticObject(leveys, korkeus);
        taso.Position = paikka;
        taso.CollisionIgnoreGroup = 1;
        taso.Image = kuva;
        Add(taso);
    }

    // megiksen luonti
    private void LuoMegis(Vector paikka, double leveys, double korkeus)
    {
        megis = PhysicsObject.CreateStaticObject(leveys, korkeus);
        megis.Position = paikka;
        megis.Image = LoadImage("megis");
        megis.IgnoresCollisionResponse = true;
        Add(megis, -1);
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
        pelaajanElamat -= 1;
        MessageDisplay.Add("Menetit elämän :(");
        if (elamat.Count > 1)
        {
            elamat[0].Destroy();
            elamat.RemoveAt(0);
        }
        else
        {
            elamat[0].Destroy();
            elamat.RemoveAt(0);
            PeliPaattyi();
        }
    }
}