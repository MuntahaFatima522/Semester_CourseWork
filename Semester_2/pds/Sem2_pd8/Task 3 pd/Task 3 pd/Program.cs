using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_3_pd.BL;

namespace Task_3_pd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int option = 0;
            do
            {
                Console.WriteLine("Enter 1 to play Blackjack.");
                Console.WriteLine("Enter 2 to exit game.");
                option = int.Parse(Console.ReadLine());
                Console.Clear();

                if (option == 1)
                {
                    Deck deck = new Deck();
                    deck.Shuffle();

                    BlackJackHand playerHand = new BlackJackHand();
                    BlackJackHand dealerHand = new BlackJackHand();

                    playerHand.AddCard(deck.DealCard());
                    dealerHand.AddCard(deck.DealCard());
                    playerHand.AddCard(deck.DealCard());
                    dealerHand.AddCard(deck.DealCard());

                    Console.WriteLine("Dealer's Hand:");
                    Console.WriteLine(dealerHand.GetCard(0).toString());
                    Console.WriteLine("[Hidden Card]");
                    Console.WriteLine();

                    Console.WriteLine("Your Hand:");
                    Console.WriteLine(playerHand.GetCard(0).toString());
                    Console.WriteLine(playerHand.GetCard(1).toString());
                    Console.WriteLine("Total: " + playerHand.GetBlackjackValue());
                    Console.WriteLine();

                    bool playerBusted = false;
                    while (true)
                    {
                        Console.WriteLine("Enter 1 to Hit.");
                        Console.WriteLine("Enter 2 to Stand.");
                        int choice = int.Parse(Console.ReadLine());
                        Console.Clear();

                        if (choice == 1)
                        {
                            Card newCard = deck.DealCard();
                            playerHand.AddCard(newCard);
                            Console.WriteLine("You drew: " + newCard.toString());
                            Console.WriteLine("Your Hand:");
                            for (int i = 0; i < playerHand.GetCardCount(); i++)
                            {
                                Console.WriteLine(playerHand.GetCard(i).toString());
                            }
                            Console.WriteLine("Total: " + playerHand.GetBlackjackValue());

                            if (playerHand.GetBlackjackValue() > 21)
                            {
                                Console.WriteLine("\nBusted! You lose.");
                                playerBusted = true;
                                break;
                            }
                        }
                        else if (choice == 2)
                        {
                            break;
                        }
                    }

                    if (!playerBusted)
                    {
                        Console.WriteLine("\nDealer's turn:");
                        Console.WriteLine("Dealer's Hand:");
                        for (int i = 0; i < dealerHand.GetCardCount(); i++)
                        {
                            Console.WriteLine(dealerHand.GetCard(i).toString());
                        }
                        Console.WriteLine("Total: " + dealerHand.GetBlackjackValue());

                        while (dealerHand.GetBlackjackValue() < 17)
                        {
                            Card newCard = deck.DealCard();
                            dealerHand.AddCard(newCard);
                            Console.WriteLine("\nDealer draws: " + newCard.toString());
                            Console.WriteLine("Dealer's Total: " + dealerHand.GetBlackjackValue());
                        }

                        Console.WriteLine("\nFinal Results:");
                        Console.WriteLine("Your Total: " + playerHand.GetBlackjackValue());
                        Console.WriteLine("Dealer's Total: " + dealerHand.GetBlackjackValue());

                        if (dealerHand.GetBlackjackValue() > 21)
                        {
                            Console.WriteLine("Dealer busted! You win!");
                        }
                        else if (playerHand.GetBlackjackValue() > dealerHand.GetBlackjackValue())
                        {
                            Console.WriteLine("You win!");
                        }
                        else if (playerHand.GetBlackjackValue() < dealerHand.GetBlackjackValue())
                        {
                            Console.WriteLine("Dealer wins!");
                        }
                        else
                        {
                            Console.WriteLine("It's a tie!");
                        }
                    }

                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            while (option != 2);
        }
    }
    }

