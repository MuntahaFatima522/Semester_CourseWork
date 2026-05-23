using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameWithClass
{
    internal class Enemy
    {
        public int Ex;
        public int Ey;
        public char[,] enemyLayout;

        public Enemy()
        {
            Ex = 100;
            Ey = 4;
            enemyLayout = new char[4, 11] {
            {' ', ' ', ' ', '_', '_', '_',' ',' ',' ',' ',' '},
        {' ', ' ', '/', '.', ' ', '.', '\\',' ',' ',' ',' '},
        {' ', '/', '_', '_', '_', '_', '_', '\\',' ',' ',' '},
        {' ', '|', '|', ' ', ' ', ' ', '|', '|',' ',' ',' '}
        };
        }

        public void Print()
        {
            for (int i = 0; i < 4; i++)
            {
                Console.SetCursorPosition(Ex, Ey + i);
                for (int j = 0; j < 11; j++)
                {
                    Console.Write(enemyLayout[i, j]);
                }
                Console.WriteLine();
            }
        }

        public void Erase()
        {
            for (int i = 0; i < 4; i++)
            {
                Console.SetCursorPosition(Ex, Ey + i);
                for (int j = 0; j < 11; j++)
                {
                    Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        public void Move()
        {
            Erase();
            Ey++;
            if (Ey >= 37)
            {
                Ey = 2;
            }
            Print();
        }
    }
}
