using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EZInput;

namespace GameWithClass
{
    internal class Game
    {
        public Maze maze;
        public Player player;
        public Enemy enemy;

        public Game()
        {
            maze = new Maze();
            player = new Player(maze);
            enemy = new Enemy();
        }

        public void Start()
        {
            maze.Print();
            enemy.Print();
            player.Print();

            while (true)
            {
                Thread.Sleep(150);

                if (Keyboard.IsKeyPressed(Key.UpArrow))
                {
                    player.MoveUp();
                }

                if (Keyboard.IsKeyPressed(Key.DownArrow))
                {
                    player.MoveDown();
                }

                if (Keyboard.IsKeyPressed(Key.LeftArrow))
                {
                    player.MoveLeft();
                }

                if (Keyboard.IsKeyPressed(Key.RightArrow))
                {
                    player.MoveRight();
                }

                enemy.Move();
                Thread.Sleep(50);
            }
        }
    }
}
