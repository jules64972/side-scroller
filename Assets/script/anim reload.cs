using UnityEngine;
using System.Collections; // ← indispensable pour IEnumerator

public class Reloadanim : MonoBehaviour
{
    [Header("Références")]
    public Animator anim;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            anim.SetFloat("shoot", 0.5f);
            StartCoroutine(ResetShootFloat());
        }
    }

    IEnumerator ResetShootFloat()
    {
        yield return new WaitForSeconds(0.08f); // délai avant reset
        anim.SetFloat("shoot", 0f);
    }
}