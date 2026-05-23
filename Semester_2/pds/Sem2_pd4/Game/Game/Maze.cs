using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    internal class Maze
    {
        public char[,] mazeLayout;
        public int Mx;
        public int My;
        public int rowsize;
        public int columnsize;
        Program progObj = new Program();
        public Maze(int x,int y, char[,] layout,int row,int column)
        {
            Mx = x;
            My = y;
            mazeLayout = layout;
            rowsize = row;
            columnsize = column;
        }

        public void Print()
        {
            progObj.SetColor(ConsoleColor.Green);
            for (int i = 0; i < rowsize; i++)
            {
                Console.SetCursorPosition(Mx, My + i);
                for (int j = 0; j < columnsize; j++)
                {
                    Console.Write(mazeLayout[i, j]);
                }
                Console.WriteLine();
            }
        }

        public char GetCharAt(int x, int y)
        {
            return mazeLayout[y, x];
        }
    }
}
