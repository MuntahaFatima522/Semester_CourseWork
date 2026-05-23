using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_3_pd.BL
{
    internal class Hand
    {
        protected List<Card> cards = new List<Card>();

        public void AddCard(Card c)
        {
            if (c != null)
            {
                cards.Add(c);
            }
        }

        public void Clear()
        {
            cards.Clear();
        }

        public int GetCardCount()
        {
            return cards.Count;
        }

        public Card GetCard(int position)
        {
            if (position >= 0 && position < cards.Count)
            {
                return cards[position];
            }
            return null;
        }

        public void RemoveCard(Card c)
        {
            cards.Remove(c);
        }

        public void RemoveCard(int position)
        {
            if (position >= 0 && position < cards.Count)
            {
                cards.RemoveAt(position);
            }
        }

        public void SortBySuit()
        {
            cards = cards.OrderBy(c => c.GetSuit()).ThenBy(c => c.GetValue()).ToList();
        }

        public void SortByValue()
        {
            cards = cards.OrderBy(c => c.GetValue()).ThenBy(c => c.GetSuit()).ToList();
        }
    }
}
