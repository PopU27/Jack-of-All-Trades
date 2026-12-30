using UnityEngine;
using Fusion;
using System.Linq;
using System.Collections.Generic;
using static Chip;

public class Host : NetworkBehaviour
{
    [Networked, Capacity(4)]
    public NetworkLinkedList<float> life { get; }
    [Networked, Capacity(4)]
    public NetworkLinkedList<float> bets { get; }

    [SerializeField] private float startingLife;
    [Space]
    [SerializeField] private Blackjack blackjack;
    [SerializeField] private GameObject damagePrefab;
    [Space]
    [SerializeField] private List<ChipContainer> heldChipContainers;
    [SerializeField] private List<ChipContainer> playChipContainers;

    private List<List<Card>> hands = new List<List<Card>> { };
    private List<List<NetworkObject>> handNetObjs = new List<List<NetworkObject>> { };

    private List<List<Chip>> chips = new List<List<Chip>> { };
    private List<List<Chip>> heldChips = new List<List<Chip>> { };

    private List<int> handValues = new List<int> { };
    private List<bool> hasGone = new List<bool> { };

    private Vector3[] spawnPositions = new Vector3[] // TBU upon table rework 
        {
            new Vector3(0, 1.5f, -1.8f), // Player 0
            new Vector3(-1.8f, 1.5f, 0),  // Player 1
            new Vector3(0, 1.5f, 1.8f),  // Player 2
            new Vector3(1.8f, 1.5f, 0)   // Player 3
        };
    
    private int turn = 0;
    private bool isHost = false;

    public override void Spawned()
    {
        if (Object.HasStateAuthority)
        {
            isHost = true;
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (!isHost) return;

        int target = Runner.ActivePlayers.Count();

        EnsureCapacity(hands, target);
        EnsureCapacity(handNetObjs, target);
        EnsureCapacity(chips, target);

        while (handValues.Count < target)
        {
            handValues.Add(0);
        }
        while (hasGone.Count < target)
        {
            hasGone.Add(false);
        }

        while (life.Count < target)
        {
            life.Add(startingLife);
            Debug.Log($"Added {startingLife} starting life to player {life.Count}.");
        }
        while (bets.Count < target)
        {
            bets.Add(0);
        }
    }

    // COMMANDS FROM CLIENT
    [Rpc(sources: RpcSources.All, targets: RpcTargets.StateAuthority)]
    public void RPC_SendCommand(PlayerRef sender, string command, ChipType chipType = ChipType.None, ChipState chipState = ChipState.None, int target = 0){
        if (!isHost) {return;}
        int playerNum = sender.PlayerId - 1;
        Debug.Log($"Recieved command {command} from player {playerNum}.");
        

        if (Runner.TryGetPlayerObject(sender, out var plObject) && plObject != null)
        {
            
            if (command == "hit")
            {
                if (hasGone[playerNum]) return;

                if (chips[playerNum].Count < 1) {Debug.Log($"Player {playerNum} tried to hit but has no chips!"); return;}

                if (chips[playerNum].Count > life[playerNum]) return;

                Vector3 spawnRotation = new Vector3(-60, playerNum * 90, 0);

                float cardIndexOffset = (hands[playerNum].Count - 2) * 0.25f;
                Vector3 localOffset = new Vector3(cardIndexOffset, -0.3f, 0.5f);

                Vector3 baseCardPos = Quaternion.Euler(0, playerNum * 90f, 0) * localOffset;
                Vector3 playerPos = playerNum < spawnPositions.Length ? spawnPositions[playerNum] : Vector3.zero;
                Vector3 spawnPosition = playerPos + baseCardPos;

                (Card drawnCard, NetworkObject spawnedObj) = blackjack.Hit(spawnPosition, spawnRotation);
                hands[playerNum].Add(drawnCard);
                handNetObjs[playerNum].Add(spawnedObj);

                int handValue = blackjack.FindHandValue(hands[playerNum]);
                handValues[playerNum] = handValue;
                if (handValue > 21)
                {
                    Debug.Log("Bust!"); /////////////////////////////////////////////////////////////////////////////// make smol
                    hasGone[playerNum] = true;
                    turn += 1;
                    foreach (NetworkObject _obj in handNetObjs[playerNum].ToArray())
                    {
                        Runner.Despawn(_obj);
                    }
                    foreach (Chip _chip in chips[playerNum].ToArray())
                    {
                        if (_chip.type == ChipType.Hurt)
                            life.Set(playerNum, life[playerNum] - 1);
                        else if (_chip.type == ChipType.Heal)
                            life.Set(playerNum, life[playerNum] - 1);
                    }
                    foreach (Chip _chip in chips[playerNum].ToArray())
                    {
                        Runner.Despawn(_chip.networkObject);
                    }

                    if (turn == Runner.ActivePlayers.Count())
                    {
                        NewRound();
                        return;
                    }

                    handNetObjs[playerNum].Clear();
                    hands[playerNum].Clear();
                    handValues[playerNum] = 0;
                    bets.Set(playerNum, 0);

                    chips[playerNum].Clear();
                    
                }
            }
            else if (command == "addChip")
            {
                Chip chip = blackjack.AddChip(chipType, ChipState.InPlay, playChipContainers[playerNum]);
                chips[playerNum].Add(chip);
                bets.Set(playerNum, bets[playerNum] + 1);
            }

            // STAND (jojos?)
            else if (command == "stand")
            {
                if (hasGone[playerNum]) return;

                hasGone[playerNum] = true;
                turn += 1;

                if (turn == Runner.ActivePlayers.Count())
                {
                    NewRound();
                }
            }
        }
        else
        {
            Debug.LogWarning("plObject is null!");
        }
    }

    void NewRound()
    {
        if (!isHost) return;

        turn = 0;

        foreach (int playerIndex in blackjack.FindWinners(handValues))
        {
            List<Chip> damagingChips = new List<Chip> { };
            foreach (Chip _chip in chips[playerIndex].ToArray())
            {
                if (_chip.type == ChipType.Hurt)
                    {
                        life.Set(_chip.target, life[_chip.target] - 1);
                        damagingChips.Add(_chip);
                    }
                else if (_chip.type == ChipType.Heal)
                    {
                        life.Set(playerIndex, life[playerIndex] + 1);
                    }
            }

            if (damagingChips.Count > 0) 
            { 
                Debug.Log("Spawning"); 
                Vector3 spawnPos = spawnPositions[damagingChips[0].target] + new Vector3(0, 0.5f, 0); 

                string chipCountStr = "-" + damagingChips.Count().ToString();

                Runner.Spawn(
                    damagePrefab, 
                    spawnPos, 
                    Quaternion.identity, 
                    inputAuthority: null, 
                    onBeforeSpawned: (runner, obj) => 
                    {
                        if (obj.TryGetComponent<TextUpdater>(out var textUpdater))
                        {
                            textUpdater.ObjectName = chipCountStr;
                        }
                        if (obj.TryGetComponent<SFX>(out var sFX))
                        {
                            sFX.PlaySoundEffect();
                        }
                    }
                ); 
            }
        }

        for (int i = 0; i < Runner.ActivePlayers.Count(); i++)
        {
            foreach (NetworkObject _obj in handNetObjs[i].ToArray())
            {
                Runner.Despawn(_obj);
            }
            foreach (Chip _chip in chips[i].ToArray())
            {
                Runner.Despawn(_chip.networkObject);
            }

            handNetObjs[i].Clear();
            hands[i].Clear();
            handValues[i] = 0;

            chips[i].Clear();
            bets.Set(i, 0);
            hasGone[i] = false;
        }    
    }

    void EnsureCapacity<T>(List<List<T>> list, int targetCount)
    {
        int missing = targetCount - list.Count;
        if (missing > 0)
        {
            list.AddRange(Enumerable.Range(0, missing).Select(_ => new List<T>()));
        }
    }

}