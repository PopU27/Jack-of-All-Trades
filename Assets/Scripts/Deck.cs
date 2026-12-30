using UnityEngine;
using System.Collections.Generic;

public class Deck : MonoBehaviour
{
    private Card drawnCard;

    public List<Card> deck = new List<Card>
    {
        new Card(0, "Spades"), new Card(0, "Hearts"), new Card(0, "Clubs"), new Card(0, "Diamonds"), // All aces
        new Card(2, "Spades"), new Card(2, "Hearts"), new Card(2, "Clubs"), new Card(2, "Diamonds"), // All 2s
        new Card(3, "Spades"), new Card(3, "Hearts"), new Card(3, "Clubs"), new Card(3, "Diamonds"), // All 3s
        new Card(4, "Spades"), new Card(4, "Hearts"), new Card(4, "Clubs"), new Card(4, "Diamonds"), // All 4s
        new Card(5, "Spades"), new Card(5, "Hearts"), new Card(5, "Clubs"), new Card(5, "Diamonds"), // All 5s
        new Card(6, "Spades"), new Card(6, "Hearts"), new Card(6, "Clubs"), new Card(6, "Diamonds"), // All 6s
        new Card(7, "Spades"), new Card(7, "Hearts"), new Card(7, "Clubs"), new Card(7, "Diamonds"), // All 7s
        new Card(8, "Spades"), new Card(8, "Hearts"), new Card(8, "Clubs"), new Card(8, "Diamonds"), // All 8s
        new Card(9, "Spades"), new Card(9, "Hearts"), new Card(9, "Clubs"), new Card(9, "Diamonds"), // All 9s
        new Card(10, "Spades"), new Card(10, "Hearts"), new Card(10, "Clubs"), new Card(10, "Diamonds"), // All 10s
        new Card(11, "Spades"), new Card(11, "Hearts"), new Card(11, "Clubs"), new Card(11, "Diamonds"), // All jacks
        new Card(12, "Spades"), new Card(12, "Hearts"), new Card(12, "Clubs"), new Card(12, "Diamonds"), // All queens
        new Card(13, "Spades"), new Card(13, "Hearts"), new Card(13, "Clubs"), new Card(13, "Diamonds") // All kings
    };

    public Card DrawCard()
    {
        if (deck.Count > 0)
        {
            drawnCard = deck[Random.Range(0, deck.Count)];
            deck.Remove(drawnCard);
            return drawnCard;
        }
        else
        {
            deck = new List<Card>{
                new Card(0, "Spades"), new Card(0, "Hearts"), new Card(0, "Clubs"), new Card(0, "Diamonds"), // All aces
                new Card(2, "Spades"), new Card(2, "Hearts"), new Card(2, "Clubs"), new Card(2, "Diamonds"), // All 2s
                new Card(3, "Spades"), new Card(3, "Hearts"), new Card(3, "Clubs"), new Card(3, "Diamonds"), // All 3s
                new Card(4, "Spades"), new Card(4, "Hearts"), new Card(4, "Clubs"), new Card(4, "Diamonds"), // All 4s
                new Card(5, "Spades"), new Card(5, "Hearts"), new Card(5, "Clubs"), new Card(5, "Diamonds"), // All 5s
                new Card(6, "Spades"), new Card(6, "Hearts"), new Card(6, "Clubs"), new Card(6, "Diamonds"), // All 6s
                new Card(7, "Spades"), new Card(7, "Hearts"), new Card(7, "Clubs"), new Card(7, "Diamonds"), // All 7s
                new Card(8, "Spades"), new Card(8, "Hearts"), new Card(8, "Clubs"), new Card(8, "Diamonds"), // All 8s
                new Card(9, "Spades"), new Card(9, "Hearts"), new Card(9, "Clubs"), new Card(9, "Diamonds"), // All 9s
                new Card(10, "Spades"), new Card(10, "Hearts"), new Card(10, "Clubs"), new Card(10, "Diamonds"), // All 10s
                new Card(11, "Spades"), new Card(11, "Hearts"), new Card(11, "Clubs"), new Card(11, "Diamonds"), // All jacks
                new Card(12, "Spades"), new Card(12, "Hearts"), new Card(12, "Clubs"), new Card(12, "Diamonds"), // All queens
                new Card(13, "Spades"), new Card(13, "Hearts"), new Card(13, "Clubs"), new Card(13, "Diamonds") // All kings
            };
            drawnCard = deck[Random.Range(0, deck.Count)];
            deck.Remove(drawnCard);
            return drawnCard;
        }
    }

}
