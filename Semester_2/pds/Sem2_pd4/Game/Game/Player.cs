using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    internal class Player
    {
        public int Px;
        public int Py;
        public char[,] playerLayout;
        public int rowsize;
        public int columnsize;
        Maze maze;
        Program progObj = new Program();

        public Player(int x,int y, char[,]layout, int row,int column,Maze gameMaze)
        {
            maze = gameMaze;
            Px = x;
            Py = y;
            playerLayout = layout;
            rowsize = row;
            columnsize = column;
        }

        public void Print()
        {
            progObj.SetColor(ConsoleColor.Red);
            for (int i = 0; i < rowsize; i++)
            {
                Console.SetCursorPosition(Px, Py + i);
                if (i == 3)
                {
                    progObj.SetColor(ConsoleColor.Blue);
                }
                for (int j = 0; j < columnsize; j++)
                {
                    Console.Write(playerLayout[i, j]);
                }
                Console.WriteLine();
            }
        }

        public void Erase()
        {
            for (int i = 0; i < rowsize; i++)
            {
                Console.SetCursorPosition(Px, Py + i);
                for (int j = 0; j < columnsize; j++)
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
