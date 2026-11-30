using UnityEngine;

public class Candle : MonoBehaviour
{
    public GameObject effectGo;
    public AudioClip pickClip;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        GameManager.Instance.candleNum++;

        Instantiate(effectGo,transform.position,Quaternion.identity);
        if(GameManager.Instance.candleNum >= 5)
        {
            GameManager.Instance.SetContentIndex();
        }
        //≤•∑≈ ∞»°“Ù–ß
        GameManager.Instance.PlaySound(pickClip);

        Destroy(gameObject);
    }
}
