using System;

[Serializable]
public class Card
{
    public int number;
    public string suit;

    public Card(int cardNumber, string cardSuit)
    {
        number = cardNumber;
        suit = cardSuit;
    }

    public string NumberToName()
    {
        if (number == 0)
        {
            return "Ace";
        }
        if (number == 11)
        {
            return "Jack";
        }
        if (number == 12)
        {
            return "Queen";
        }
        if (number == 13)
        {
            return "King";
        }
        return number.ToString();
    }

    public int GetValue()
    {
        if (number == 0)
        {
            return 11;
        }
        if (number == 11)
        {
            return 10;
        }
        if (number == 12)
        {
            return 10;
        }
        if (number == 13)
        {
            return 10;
        }
        return number;
    }

    public string CardToString()
    {
        return $"{NumberToName()} of {suit}";
    }
}
