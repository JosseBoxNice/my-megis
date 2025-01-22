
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

    {
    public class Weapon : Jypel.GameObject
    {
        public int damage = 10; // Aseen vahinko
        public float range = 1.5f; // Lyöntialue

        public void Attack(Vector2 direction)
        {
            // Tämä tarkistaa, osuuko ase johonkin objektiin lyöntialueella.
            var hitObjects = Physics2D.OverlapCircleAll(transform.position, range);
            foreach (var hit in hitObjects)
            {
                if (hit.CompareTag("Enemy")) // Tarkista, osuiko viholliseen
                {
                     hit.GetComponent<Enemy>().TakeDamage(damage);
                     hit.GetComponent<Enemy>().TakeDamage(damage);
                }
            }
        }
    }

    public class Enemy : Jypel.GameObject
    {
        public int health = 100;

        public void TakeDamage(int damage)
        {
            health -= damage;
            if (health <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            // Vihollisen kuolema
            Destroy(gameObject);
        }
    }
}
