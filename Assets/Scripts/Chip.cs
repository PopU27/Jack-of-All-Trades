using System;
using Fusion;
using UnityEngine;

[Serializable]
public class Chip : INetworkStruct
{
    public enum ChipType
    {
        None, // i dont know about this one
        Hurt,
        Heal
        // add more later, ie echo?
    }
    public enum ChipState
    {
        None, // how this would happen im not sure
        Hand,
        InPlay
    }
    public ChipType type;
    public ChipState state;
    public NetworkObject networkObject;

    public int target;

    public Chip(ChipType type, ChipState state, int target, NetworkObject networkObject = null)
    {
        this.type = type;
        this.target = target;
        this.state = state;
        this.networkObject = networkObject;
    }
 
}
