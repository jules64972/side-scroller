using UnityEngine;
using UnityEngine.UI;

public class ResourceButton2D : MonoBehaviour
{
    public Button button;
    public int cost = 5;

    void Update()
    {
        button.interactable = ResourceCounter.amount >= cost;
    }

    public void OnButtonClick()
    {

        if (ResourceCounter.Spend(cost))
        {
            button.interactable = false;
        }
    }
}
