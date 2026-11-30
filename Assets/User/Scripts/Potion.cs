using UnityEngine;

public class Potion : MonoBehaviour
{
    public GameObject effectGo;
    public AudioClip pickClip;
    private void OnTriggerEnter2D(Collider2D other)
    {
        LunaController controller = other.GetComponent<LunaController>();
        if (controller != null)
        {
            if(GameManager.Instance.lunaCurrentHP < GameManager.Instance.lunaHP)
            {
                GameManager.Instance.AddOrDecreaseHP(40);
                Instantiate(effectGo, transform.position, Quaternion.identity);
                //²¥·ÅÊ°È¡ÒôÐ§
                GameManager.Instance.PlaySound(pickClip);

                Destroy(gameObject);
            }
        }

    }
}
