using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_pd
{
    internal class Deck
    {
        private Card[] deck=new Card[52];
        private int count;

        public Deck()
        {
            count=0;
            for (int x = 1; x <= 4; x++)
            {
                for (int y = 1; y <= 13; y++)
                {
                    deck[count]=new Card(y,x);
                    count++;
                }
            }
        }

        public void Shuffle()
        {
            Random rand = new Random();
            Card temp;
            for (int i = 0; i <52; i++)
            {
                int num = rand.Next(0,52);
                temp=deck[num];
                deck[num]=deck[i];
                deck[i]=temp;
            }
            count = 52;
        }

        public int CardsLeft()
        {
            return count;
        }

        public Card DealCard()
        {
            if (count>0)
            {
               count--;
                return deck[count];
            }
            else
            {
                return null;
            }
        }

    }
}
