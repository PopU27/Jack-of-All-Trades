using Fusion;
using UnityEngine;
using System.Collections.Generic;
using static Chip;
using System.Linq;
using Unity.VisualScripting;

public class Blackjack : NetworkBehaviour
{
    [SerializeField] private Deck deck;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private GameObject defaultChipPrefab;
    [SerializeField] private GameObject healChipPrefab;

    public Chip AddChip(ChipType chipType, ChipState chipState, ChipContainer chipContainer)
    {
        Chip chip = new Chip(chipType, chipState, 0);

        if (chipType == ChipType.Hurt)
        {
            chip.networkObject = Runner.Spawn(defaultChipPrefab, chipContainer.transform.position);
            chipContainer.StackChip(chip);
            chipContainer.attackChips.Add(chip);
        }
        else if (chipType == ChipType.Heal)
            chip.networkObject = Runner.Spawn(healChipPrefab, chipContainer.transform.position);
            chipContainer.healChips.Add(chip);

        chip.networkObject.GetComponent<SFX>().PlaySoundEffect();

        return chip;
    }

    public (Card, NetworkObject) Hit(Vector3 cardPos, Vector3 rotation)
    {
        Debug.Log("Hitting...");

        Card _card = deck.DrawCard();

        NetworkObject cardObject = Runner.Spawn(cardPrefab, cardPos, Quaternion.Euler(rotation));
        cardObject.GetComponent<TextUpdater>().UpdateName(_card.CardToString());

        Debug.Log(cardObject.GetComponent<TextUpdater>().ObjectName);
        Debug.Log($"spawned {cardObject}");

        return (_card, cardObject);
    }

    public int FindHandValue(List<Card> hand)
    {
        int handValue = 0;
        foreach (Card _card in hand)
        {
            handValue += _card.GetValue();
        }
        return handValue;
    }

    public List<int> FindWinners(List<int> handValues)
    {
        int maxValue = handValues.Max();
                    
        List<int> winners = handValues
            .Select((value, index) => new { value, index })
            .Where(x => x.value == maxValue)
            .Select(x => x.index)
            .ToList();

        return winners;
    }

    public List<int> FindLosers(List<int> handValues)
    {
        int maxValue = handValues.Max();

        List<int> losers = handValues
            .Select((value, index) => new { value, index })
            .Where(x => x.value != maxValue)
            .Select(x => x.index)
            .ToList();
        
        return losers;
    }

}
