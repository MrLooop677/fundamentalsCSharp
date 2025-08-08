using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MazeGameProject
{
    internal class Maze
    {
        public Maze(int width, int height)
        {
            this.width = width;
            this.height = height;
            // Initialize the MazeObjectsArray with the given width and height.

             
            this.MazeObjectsArray = new IMazeObject[width, height];// this as make this to declare array private IMazeObject[,] MazeObjectsArray = new IMazeObject[width, height];
            this.player = new Player() { 
                X = 1,
                Y = 1,
            }; // Initialize the player object
            
        }
        //MazeObjectsArray is 2d array contain on clasess just inherit from IMazeObject interface
        private IMazeObject[,] MazeObjectsArray;
        private int width { get; set; }
        private int height { get; set; }
        private Player player { get; set; }
        public void Draw() {
            Console.Clear(); // Clear the console before drawing the maze
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++) 
                {
                    // in this im accrdion polymorphism concept
                    MazeObjectsArray[x, y] = new Wall();
                    // exception for the exit point
                    if (x==39&&y==19) {
                        MazeObjectsArray[x, y] = new EmptySpace();
                        Console.Write(MazeObjectsArray[x, y].Icon);
                    }
                    // outer walls
                    if (x == 0 || y == 0 || x == width - 1 || y == height - 1) {
                        Console.Write(MazeObjectsArray[x, y].Icon);
                    }
                    // player
                    else if (x == player.X && y == player.Y) {
                        MazeObjectsArray[x, y] = new Player();
                        Console.Write(MazeObjectsArray[x, y].Icon);

                    }
                    // make maze rondome shape walls
                    else if (x%3==0&& y%3==0) {
                        MazeObjectsArray[x, y] = new Wall();

                        Console.Write(MazeObjectsArray[x, y].Icon);

                    }  else if (x%5==0&& y%5==0) {
                        MazeObjectsArray[x, y] = new Wall();

                        Console.Write(MazeObjectsArray[x, y].Icon);

                    }
                    // empty space
                    else
                    {
                        MazeObjectsArray[x, y] = new EmptySpace();
                        Console.Write(MazeObjectsArray[x, y].Icon);

                    }

                }
                Console.WriteLine();
            }

        }
        public void MovePlayer() {
           ConsoleKeyInfo userInput= Console.ReadKey();
            ConsoleKey key = userInput.Key;
            switch (key) {
                case ConsoleKey.UpArrow:
                    updatePlayer(0,-1);
                    break;
               case ConsoleKey.DownArrow:
                    updatePlayer(0, 1);
                    break;
                case ConsoleKey.LeftArrow:
                    updatePlayer(-1, 0);
                    break;
                case ConsoleKey.RightArrow:
                    updatePlayer(1, 0);
                    break;
                default:
                    Console.WriteLine("Invalid Key Pressed");
                    break;
            }
        }
        private void updatePlayer(int dx,int dy) {
            int newX=player.X + dx;
            int newY=player.Y + dy;
            if (newX<width&&newX>=0&&newY<height&&newY>=0 && MazeObjectsArray[newX,newY].IsSolid==false)
            {
            player.X = newX;
            player.Y = newY;
                Draw(); // Redraw the maze after moving the player
            }
        }
    }
}
