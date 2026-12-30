using UnityEngine;

public class OutlineToggle : MonoBehaviour
{
    private Outline outlineComponent;
    public void Start()
    {
        outlineComponent = GetComponent<Outline>();
    }
    public void EnableOutline()
    {
        if (outlineComponent == null)
        {
            outlineComponent.enabled = false;
            
            outlineComponent.OutlineColor = Color.white;
            outlineComponent.OutlineWidth = 5f;
            outlineComponent.OutlineMode = Outline.Mode.OutlineAll;
        }
        else
        {
            outlineComponent.enabled = true;
        }
    }


    public void DisableOutline()
    {
        if (outlineComponent != null)
        {
            outlineComponent.enabled = false;
        }
    }
}
