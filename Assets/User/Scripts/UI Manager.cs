using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public Image hpMaskImage;
    public Image mpMaskImage;

    public Image characterImage;

    private float originalSize;

    public GameObject battlePanelGo;
    public GameObject talkPanelGo;

    public Sprite[] characterSprtes;

    public Text contentText;
    public Text nameText;


    private void Awake()
    {
        Instance = this;
        originalSize = hpMaskImage.rectTransform.rect.width;
    }
    /// <summary>
    /// 血条UI填充
    /// </summary>
    /// <param name="fillPercent">填充百分比</param>
    public void SetHPValue(float fillPercent)
    {
        hpMaskImage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fillPercent * originalSize);
    }

    /// <summary>
    /// 蓝条UI填充
    /// </summary>
    /// <param name="fillPercent">填充百分比</param>
    public void SetMPValue(float fillPercent)
    {
        mpMaskImage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fillPercent * originalSize);
    }

    public void ShowOrHideBattlePanel(bool show)
    {
        battlePanelGo.SetActive(show);
    }

    public void ShowDialog(string content = null, string name = null)
    {
        if(content == null)
        {
            talkPanelGo.SetActive(false);
        }
        else
        {
            talkPanelGo .SetActive(true);
            if(name!=null)
            {
                if(name == "Luna")
                {
                    characterImage.sprite = characterSprtes[0];
                }
                else
                {
                    characterImage.sprite = characterSprtes[1];
                }
            }
            characterImage.SetNativeSize();
        }
        contentText.text = content;
        nameText.text = name;
    }
}
