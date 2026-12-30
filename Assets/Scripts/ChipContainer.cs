using System.Collections.Generic;
using UnityEngine;
using static Chip;

public class ChipContainer : MonoBehaviour
{
    public enum ContainerType
    {
        Held,
        Play
    }

    [SerializeField] public ContainerType containerType;

    public Vector3 position;
    public List<Chip> attackChips = new List<Chip> { };
    public List<Chip> healChips = new List<Chip> { }; // Continue pattern when i add more chips

    public void StackChip(Chip chip)
    {
        if (chip.type == ChipType.Hurt)
        {
            attackChips.Add(chip);
            chip.networkObject.transform.SetParent(transform.GetChild(0));
        }
        else if (chip.type == ChipType.Heal)
        {
            healChips.Add(chip);
            chip.networkObject.transform.SetParent(transform.GetChild(1));
        }
        
        chip.networkObject.transform.position = Vector3.zero;
    }
}
