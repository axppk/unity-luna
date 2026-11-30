using DG.Tweening;
using System.Collections;
using UnityEngine;

public class BattleController : MonoBehaviour
{
    public Animator lunaAnimator;
    public Transform lunaTrans;
    public Transform monsterTrans;
   
    private Vector3 monsterInitPos;
    private Vector3 lunaInitPos;

    public SpriteRenderer monsterSr;
    public SpriteRenderer lunaSr;

    public GameObject skillEffectGo;
    public GameObject healthEffectGo;

    //音效
    public AudioClip attackSound;
    public AudioClip lunaAttackSound;
    public AudioClip lunaSkillSound;
    public AudioClip lunaRecoverSound;
    public AudioClip lunaHitSound;
    public AudioClip lunaDieSound;
    public AudioClip monsterAttackSound;
    public AudioClip monsterHitSound;
    public AudioClip monsterDieSound;


    // Start is called before the first frame update
    void Start()
    {
        monsterInitPos = monsterTrans.localPosition;
        lunaInitPos = lunaTrans.localPosition;
    }

    private void OnEnable()
    {
        monsterSr.DOFade(1, 0.01f);
        lunaSr.DOFade(1, 0.01f);
        lunaTrans.localPosition = new Vector3(3.9f, 0, 0);
        monsterTrans.localPosition = new Vector3(-3.6f, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void LunaAttack()
    {
        StartCoroutine(PerformAttackLogic());
    }

    IEnumerator PerformAttackLogic()
    {
        UIManager.Instance.ShowOrHideBattlePanel(false);
        lunaAnimator.SetBool("MoveState", true);
        lunaAnimator.SetFloat("MoveValue", -1);

        lunaTrans.DOLocalMove(monsterInitPos + new Vector3(1, 0, 0),0.5f).OnComplete
            (
                () =>
                {
                    //露娜攻击音效

                    GameManager.Instance.PlaySound(attackSound);
                    GameManager.Instance.PlaySound(lunaAttackSound);

                    lunaAnimator.SetBool("MoveState", false);
                    lunaAnimator.SetFloat("MoveValue", 0);
                    lunaAnimator.CrossFade("attack",0);
                    //new WaitForSeconds(0.3f);
                    //怎么好像音频会重叠来着
                    //GameManager.Instance.PlaySound(monsterHitSound);

                    monsterSr.DOFade(0.3f, 0.2f).OnComplete(() => { JudgeMonsterHP(-20); });
                }
            );
        yield return new WaitForSeconds(1.467f);
        lunaAnimator.SetBool("MoveState", true);
        lunaAnimator.SetFloat("MoveValue", 1);
        lunaTrans.DOLocalMove(lunaInitPos, 0.5f).OnComplete(
            () => {
                lunaAnimator.SetBool("MoveState", false); 
            });
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(MosterAttack());
    }

    IEnumerator MosterAttack()
    {
        monsterTrans.DOLocalMove(lunaInitPos - new Vector3(1.5f, 0, 0), 0.5f);

        //怪物攻击音效
        GameManager.Instance.PlaySound(monsterAttackSound);
        yield return new WaitForSeconds(0.5f);
        monsterTrans.DOLocalMove(lunaInitPos, 0.2f).OnComplete(() =>
        {
            monsterTrans.DOLocalMove(lunaInitPos - new Vector3(1.5f, 0, 0), 0.2f);
            lunaAnimator.CrossFade("damage", 0);

            //luna受击音效
            GameManager.Instance.PlaySound(lunaHitSound);

            lunaSr.DOFade(0.3f, 0.2f).OnComplete(() => { lunaSr.DOFade(1, 0.2f); });
            JudgeLunaHP(-20);
        });
        yield return new WaitForSeconds(0.4f);
        monsterTrans.DOLocalMove(monsterInitPos, 0.5f).OnComplete(() => {
            UIManager.Instance.ShowOrHideBattlePanel(true);
        });
    }
    private void JudgeLunaHP(int value)
    {
       GameManager.Instance.AddOrDecreaseHP(value);
        if(GameManager.Instance.lunaCurrentHP<=0)
        {
            lunaAnimator.CrossFade("die", 0);

            //luna死亡音效
            GameManager.Instance.PlaySound(lunaDieSound);

            lunaSr.DOFade(0, 0.8f).OnComplete(() =>
            {
                GameManager.Instance.EnterOrExitBattle(false);
            });
        }
    }
    private void JudgeMonsterHP(int value)
    {
        if (GameManager.Instance.AddOrDecreaseMonsterHP(value) <= 0)
        {
            
            monsterSr.DOFade(0, 0.4f).OnComplete(() =>
            {
                GameManager.Instance.PlaySound(monsterDieSound);
                GameManager.Instance.EnterOrExitBattle(false,1);
            });
        }
        else
        {
            monsterSr.DOFade(1f, 0.2f);
        }

       
    }

    public void LunaDefend()
    {
        StartCoroutine(PerformDefendLogic());
    }

    IEnumerator PerformDefendLogic()
    {
        UIManager.Instance.ShowOrHideBattlePanel(false);
        /*lunaAnimator.CrossFade("defend", 0);*/
        lunaAnimator.SetBool("Defend", true);
        monsterTrans.DOLocalMove(lunaInitPos - new Vector3(1.5f, 0, 0), 0.5f);
        yield return new WaitForSeconds(0.5f);
        monsterTrans.DOLocalMove(lunaInitPos, 0.2f).OnComplete(() =>
        {
            monsterTrans.DOLocalMove(lunaInitPos - new Vector3(1.5f, 0, 0), 0.2f);

            //播放怪物攻击音效
            GameManager.Instance.PlaySound(monsterAttackSound);

            lunaTrans.DOLocalMove(lunaInitPos + new Vector3(1,0,0), 0.2f).OnComplete(
            () => {
                lunaTrans.DOLocalMove(lunaInitPos, 0.2f);
            });

        });
        yield return new WaitForSeconds(0.4f);
        //露娜防御后怪物返回
        monsterTrans.DOLocalMove(monsterInitPos, 0.5f).OnComplete(() => {

            UIManager.Instance.ShowOrHideBattlePanel(true);
            lunaAnimator.SetBool("Defend", false);
        });

    }

    public void LunaUseSkill()
    {
        if(!GameManager.Instance.CanUsePlayerMP(30))
        {
            return;
        }
       StartCoroutine(PerFomSkillLogic());
    }

    IEnumerator PerFomSkillLogic()
    {
        UIManager.Instance.ShowOrHideBattlePanel(false);
        lunaAnimator.CrossFade("skill", 0);
        GameManager.Instance.AddOrDecreaseMP(-30);
        yield return new WaitForSeconds(0.25f);

        //播放露娜技能音效
        GameManager.Instance.PlaySound(lunaAttackSound);
        GameManager.Instance.PlaySound(lunaSkillSound);

        GameObject go = Instantiate(skillEffectGo,monsterTrans);
        go.transform.localPosition = Vector3.zero;
        yield return new WaitForSeconds(0.4f);

        monsterSr.DOFade(0.3f, 0.2f).OnComplete(() =>
        {
            JudgeMonsterHP(-40);
        });

        yield return new WaitForSeconds(0.5f);

        StartCoroutine(MosterAttack());
    }

    public void LunaRecoverHP()
    {
        if (!GameManager.Instance.CanUsePlayerMP(50))
        {
            return;
        }
        StartCoroutine(PerformRecoverHPLogic());
    }

    IEnumerator PerformRecoverHPLogic()
    {
        UIManager.Instance.ShowOrHideBattlePanel(false);
        lunaAnimator.CrossFade("recoverHP", 0);
        GameManager.Instance.AddOrDecreaseMP(-50);
        yield return new WaitForSeconds(0.1f);

        //播放回血技能音效
        GameManager.Instance.PlaySound(lunaAttackSound);
        GameManager.Instance.PlaySound(lunaRecoverSound);

        GameObject go = Instantiate(healthEffectGo, lunaTrans);
        go.transform.localPosition = Vector3.zero;
        GameManager.Instance.AddOrDecreaseHP(40);
        yield return new WaitForSeconds(0.5f);

        StartCoroutine(MosterAttack());
    }

    public void LunaEscape()
    {
        UIManager.Instance.ShowOrHideBattlePanel(false );
        lunaTrans.DOLocalMove(lunaInitPos + new Vector3(5, 0, 0), 0.5f).OnComplete(() =>
        {
            GameManager.Instance.EnterOrExitBattle(false);
        });
        lunaAnimator.SetBool("MoveState", true);
        lunaAnimator.SetFloat("MoveValue", 1);
    }
}
