using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3_pd.BL
{
    internal class BlackJackHand:Hand
    {
        public int GetBlackjackValue()
        {
            int total = 0;
            int aces = 0;

            foreach (Card card in cards)
            {
                int value = card.GetValue();
                if (value == 1) 
                {
                    aces++;
                    total += 11;
                }
                else if (value > 10) 
                {
                    total += 10;
                }
                else
                {
                    total += value;
                }
            }


            while (total > 21 && aces > 0)
            {
                total -= 10;
                aces--;
            }

            return total;
        }

        public void ShowHand(bool showAllCards = true)
        {
            foreach (Card card in cards)
            {
                if (showAllCards || card == cards[0]) // Show first card always
                {
                    Console.WriteLine(card.toString());
                }
                else
                {
                    Console.WriteLine("[Hidden Card]");
                }
            }
            if (showAllCards)
            {
                Console.WriteLine($"Total value: {GetBlackjackValue()}");
            }
        }
    }
}
