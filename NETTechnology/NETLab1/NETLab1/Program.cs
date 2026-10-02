using System.Drawing;

namespace NETLab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }

    public struct Vector2
    {
        public int X;
        public int Y;
    }

    public abstract class GameObject
    {
        public Guid ID { get; private set; }
        public Vector2 Position { get; set; }
        public char Simbol { get; set; }
        public Color Color { get; set; }

        // Base constructor
        public GameObject(Vector2 position, char symbol, Color color)
        {
            ID = Guid.NewGuid();
            Position = position;
            Color = color;
            Simbol = symbol;
        }

        public static void Destroy(GameObject obj)
        {
            throw new NotImplementedException();
        }
    }

    public class Player : GameObject
    {
        public int Health { get; set; }
        
    }

    public class Coin : GameObject
    {

    }

    public class Input
    {
        
    }

    public enum KeyCode
    {
        W,
        A,
        S,
        D,
        Space,
        LeftArrow,
        RightArrow,
        UpArrow,
        DownArrow
    }

    public class GameStatistic
    {

    }
}
