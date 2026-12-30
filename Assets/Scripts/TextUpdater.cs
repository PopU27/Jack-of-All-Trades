using UnityEngine;
using Fusion;
using TMPro;

public class TextUpdater : NetworkBehaviour
{
    [SerializeField] private TextMeshPro labelText; 

    [Networked]
    [Capacity(50)]
    public string ObjectName { get; set; }

    public void UpdateName(string newName)
    {
        if (HasStateAuthority)
        {
            ObjectName = newName;
        }
    }
    public override void Render()
    {
        labelText.text = ObjectName;
    }
}
