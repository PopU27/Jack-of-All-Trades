using TMPro;
using UnityEngine;

public class UpdateVersionText : MonoBehaviour
{
    TMP_Text text;
    void Start()
    {
        text = GetComponent<TMP_Text>();
        text.text = Application.version;
    }
}
