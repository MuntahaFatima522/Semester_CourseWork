using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2_pd
{
    internal class Card
    {
        private int value; 
        private int suit;  

        public Card(int theValue, int theSuit)
        {
            value = theValue;
            suit = theSuit;
        }

        public int GetSuit()
        {
            return suit;    
        }
        public int GetValue()
        {
            return value;
        }

        public string GetSuitAsString()
        {
            switch (suit)
            {
                case 1: return "Clubs";
                case 2: return "Diamonds";
                case 3: return "Spades";
                default: return "Hearts";
            }
        }

        public string GetValueAsString()
        {
            switch (value)
            {
                case 1: return "Ace";
                case 11: return "Jack";
                case 12: return "Queen";
                case 13: return "King";
                default: return value.ToString();
            }
        }

        public string toString()
        {
            return $"{GetValueAsString()} of {GetSuitAsString()}";
        }
    }
}
