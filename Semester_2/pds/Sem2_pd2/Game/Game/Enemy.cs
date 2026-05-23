using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game
{
    internal class Enemy
    {
        public int Ex;
        public int Ey;
        public char[,] enemyLayout;
        public int rowsize;
        public int columnsize;
        Program progObj = new Program();
        public Enemy(int x, int y, char[,] layout, int row, int column)
        {
            Ex = x;
            Ey = y;
            enemyLayout = layout;
            rowsize = row;
            columnsize = column;
        }
        public void Print()
        {
            progObj.SetColor(ConsoleColor.Magenta);
            for (int i = 0; i < rowsize; i++)
            {
                Console.SetCursorPosition(Ex, Ey + i);
                for (int j = 0; j < columnsize; j++)
                {
                    Console.Write(enemyLayout[i, j]);
                }
                Console.WriteLine();
            }
        }

        public void Erase()
        {
            for (int i = 0; i < rowsize; i++)
            {
                Console.SetCursorPosition(Ex, Ey + i);
                for (int j = 0; j < columnsize; j++)
                {
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        public void Move3()
        {
            Erase();
            Ey++;
            if (Ey >= 37)
            {
                Ey = 2;
            }
            Print();
        }
        public void Move1()
        {
            Erase();
            Ex--;
            if (Ex < 2)
            {
                Ex = 150;
            }
            Print();
        }
        public void Move2()
        {
            Erase();
            Ey--;
            if (Ey < 2)
            {
                Ey = 38;
            }
            Print();
        }
    }
}
