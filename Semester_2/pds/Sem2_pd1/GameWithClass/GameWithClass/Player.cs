using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameWithClass
{
    internal class Player
    {
        public int Px;
        public int Py;
        public char[,] playerLayout;
        Maze maze;

        public Player(Maze gameMaze)
        {
            maze = gameMaze;
            Px = 4;
            Py = 32;
            playerLayout = new char[10, 14] {
            {' ', ' ', ' ', ' ', ' ', ' ', '_', '_', '_',' ',' ',' ',' ',' '},
        {' ', ' ', ' ', ' ', '_', '|', ' ', ' ', ' ', '|', '_', '_',' ',' '},
        {' ', ' ', ' ', '|', '_', '_', '_', '_', '_', '_', '_', '_', '|',' '},
        {' ', ' ', ' ', '|', '_', ' ', ' ', ' ', ' ', '.', '_', '|',' ',' '},
        {' ', ' ', ' ', '|', ' ', ' ', ' ', ' ', ' ', '|', '_',' ',' ',' '},
        {' ', ' ', ' ', '(', '_', '_', '_', '_', '_', '_', '_', '|',' ',' '},
        {' ', ' ', '/', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '\\',' '},
        {' ', '/', ' ', '|', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '|', ' ', '\\'},
        {' ', ' ', '|', '|', '_', '_', '_', '_', '_', '_', '_', '|', '|',' '},
        {' ', ' ', '|', ')', ' ', ' ', ' ', ' ', ' ', ' ', ' ', '|', ')',' '}
        };
        }

        public void Print()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.SetCursorPosition(Px, Py + i);
                for (int j = 0; j < 14; j++)
                {
                    Console.Write(playerLayout[i, j]);
                }
                Console.WriteLine();
            }
        }

        public void Erase()
        {
            for (int i = 0; i < 10; i++)
            {
                Console.SetCursorPosition(Px, Py + i);
                for (int j = 0; j < 14; j++)
                {
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        public void MoveRight()
        {
            if (maze.GetCharAt(Px + 16, Py) == ' ')
            {
                Erase();
                Px++;
                Print();
            }
        }

        public void MoveLeft()
        {
            if (maze.GetCharAt(Px - 1, Py) == ' ')
            {
                Erase();
                Px--;
                Print();
            }
        }

        public void MoveUp()
        {
            if (maze.GetCharAt(Px, Py - 1) == ' ')
            {
                Erase();
                Py--;
                Print();
            }
        }

        public void MoveDown()
        {
            if (maze.GetCharAt(Px, Py + 10) == ' ')
            {
                Erase();
                Py++;
                Print();
            }
        }
    }
}
