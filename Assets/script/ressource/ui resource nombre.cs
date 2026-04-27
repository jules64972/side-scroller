using UnityEngine;
using TMPro;

public class ResourceUI : MonoBehaviour
{
    TextMeshProUGUI text;

    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        text.text = " : " + ResourceCounter.amount;
    }
}
