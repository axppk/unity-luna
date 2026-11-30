using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    //角色血量蓝量
    public int lunaHP;
    public float lunaCurrentHP;

    public int lunaMP;
    public float lunaCurrentMP;

    //怪物血量
    public int monsterHP;
    public int monsterCurrentHP;

    //控制对话用
    public int dialogInfoIndex;
    public bool canControlLuna;

    //任务相关
    public bool hasPetTheDog;
    public int candleNum;
    public int killNum;
    public GameObject monstersGo;

    //获取任务角色
    public NPCDialog npc;

    //获取战斗场景和战斗怪物
    public GameObject battleGo;
    private GameObject battleMonsterGo;

    //确认进入战斗用
    public bool enterBattle;

    public AudioSource audioSource;

    public AudioClip normalClip;
    public AudioClip battleClip;

    //弃用 没用单例前通讯用的全局变量
    // public int lunaHP { get { return lunaHP; } }
    //  public int lunaCurrentHP { get { return lunaCurrentHP; } }
    private void Awake()
    {
        Instance = this;

        lunaHP = 100;
        lunaMP = 100;
        lunaCurrentHP = lunaHP - 20;
        lunaCurrentMP = lunaMP;


        monsterCurrentHP = monsterHP = 50;
    }

    private void Update()
    {
        if(!enterBattle)
        {
            if(lunaCurrentHP<=100)
            {
                AddOrDecreaseHP(Time.deltaTime);
            }
            if(lunaCurrentMP<=100)
            {
                AddOrDecreaseMP(Time.deltaTime);
            }
        }
    }

    /*    public void ChangeHealth(int amount)
        {
            lunaCurrentHP = Mathf.Clamp(lunaCurrentHP + amount, 0, lunaHP);

            Debug.Log(lunaCurrentHP);
        }*/

    public void EnterOrExitBattle(bool enter = true, int addKillNum = 0)
    {
        UIManager.Instance.ShowOrHideBattlePanel(enter);
        battleGo.SetActive(enter);
        if(!enter)
        {
            killNum += addKillNum;
            if(addKillNum > 0)
            {
                DestroyMonster();
            }
            monsterCurrentHP = 50;
            //播放正常音乐
            PlayMusic(normalClip);

            if(lunaCurrentHP <= 0)
            {
                lunaCurrentHP = 100;
                lunaCurrentMP = 0;
                battleMonsterGo.transform.position += new Vector3(0, 2, 0);
            }
        }
        else
        {
            //播放战斗音乐
            PlayMusic(battleClip);
        }
        enterBattle = enter;
    }

    public void AddOrDecreaseHP(float value)
    {
        lunaCurrentHP += value;
        if (lunaCurrentHP >= lunaHP) { lunaCurrentHP = lunaHP; }
        if (lunaCurrentHP <= 0) { lunaCurrentHP = 0; }
        UIManager.Instance.SetHPValue(lunaCurrentHP / lunaHP);
    }

    public void AddOrDecreaseMP(float value)
    {
        lunaCurrentMP += value;
        if (lunaCurrentMP >= lunaMP) { lunaCurrentMP = lunaMP; }
        if (lunaCurrentMP <= 0) { lunaCurrentMP = 0; }
        UIManager.Instance.SetMPValue(lunaCurrentMP / lunaMP);
    }

    public bool CanUsePlayerMP(int value)
    {
        return lunaCurrentMP >= value;
    }

    public int AddOrDecreaseMonsterHP(int value)
    {
        monsterCurrentHP += value;
        return monsterCurrentHP;
    }

    public void ShowMonsters()
    {
        if(!monstersGo.activeSelf)
        {
            monstersGo.SetActive(true);
        }
    }

    public void SetContentIndex()
    {
       npc.SetContentIndex();
    }

    public void DestroyMonster()
    {
        Destroy(battleMonsterGo);
    }

    public void SetMonster(GameObject go)
    {
        battleMonsterGo = go;
    }

    public void PlayMusic(AudioClip audioClip)
    {
        if(audioSource.clip != audioClip)
        {
            audioSource.clip = audioClip;
            audioSource.Play();
        }
    }
    
    public void PlaySound(AudioClip audioClip)
    {
        if(audioClip)
        {
            audioSource.PlayOneShot(audioClip);
        }
    }
}
