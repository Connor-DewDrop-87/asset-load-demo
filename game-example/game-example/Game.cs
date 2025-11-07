// Include the namespaces (code libraries) you need below.
using System;
using System.IO;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        // Place your variables here:


        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public void Setup()
        {
            Window.SetTitle("Cool Game");
            Window.SetSize(400, 400);
            // Where are we?
            string cwd = Directory.GetCurrentDirectory();
            Console.WriteLine(cwd);
            // Load Graphics
            //face = Graphics.LoadTexture("../../../../assets/graphics/male_face.jpg");
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(Color.OffWhite);
            // Show graphics
            //Graphics.Draw(face, 200, 200);
        }
    }

}
