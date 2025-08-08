namespace MazeGameProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, Maze Game!");
            Console.WriteLine("Use keyboard arrows to move the player");
            Maze maze = new Maze(40, 20);
            while (true)
            {
                maze.Draw(); // Draw the maze
                maze.MovePlayer(); // Move the player based on user input
            }
        }
    }
}
