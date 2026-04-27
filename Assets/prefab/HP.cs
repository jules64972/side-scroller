using UnityEngine;

public class HP : MonoBehaviour
{
    public int hpMax = 20;
    int hp = 20;

    private void Start()
    {
        hp = hpMax;
    }

    public void SetHP(int dgts)
    {
        hp -= dgts;
        Debug.Log(hp);
        if (hp <= 0) Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.name == "tank" || collision.gameObject.name == "sol" || collision.gameObject.name == "obus1(Clone)")
        {
            Destroy(gameObject);
        }

    }
}
