using System.Collections.Generic;
using UnityEngine;

public class NPCDialog : MonoBehaviour
{
    private List<DialogInfo[]> dialogInfoList;
    private int contentIndex;

    public Animator animator;

    private void Start()
    {
        dialogInfoList = new List<DialogInfo[]>()
        {   //1
            new DialogInfo[] {
                new DialogInfo()
                {
                    name = "Luna",content = "hello，我是Luna，你可以用上下左右控制我移动，空格键与NPC进行对话，战斗中需要简单点击按钮执行相应行为”\r\n"
                },
            },
            //2
            new DialogInfo[]
            {
                new DialogInfo(){ name = "Nala",content = "好久不见了，小猫咪(ΦωΦ*)，Luna~。" },
                new DialogInfo(){ name = "Luna", content = "好久不见，Nala.你还是那么有活力，哈哈" },
                new DialogInfo(){ name = "Nala",content = "还好吧~" },
                new DialogInfo(){ name = "Nala", content = "我的狗一直在叫，但是我这会忙不过来，你能帮我安抚一下它吗？" },
                new DialogInfo(){ name = "Luna",content = "啊？" },
                new DialogInfo(){ name = "Nala", content = "(,,·ω·,,)/(·ω·,,)摸摸他就行，摸摸说呦西呦西，真是个好孩子呐" },
                new DialogInfo(){ name = "Nala",content = "别看他叫的这么凶，其实他就是想引起别人的注意" },
                new DialogInfo(){ name = "Luna",content = "可是。。。。" },
                new DialogInfo(){ name = "Luna",content = "我是猫女郎啊" },
                new DialogInfo(){ name = "Nala",content = "安心啦，不会咬你哒，去吧去吧" },
            },
            //3
            new DialogInfo[]
            {
                new DialogInfo(){name = "Nala",content = "他还在叫呢"}
            },
            //4
            new DialogInfo[]
            {
                new DialogInfo(){ name = "Nala", content = "感谢你呐，Luna，你还是那么可靠！" }, // B的感谢
                new DialogInfo(){ name = "Nala", content = "我想请你帮个忙好吗" }, // B请求帮忙
                new DialogInfo(){ name = "Nala", content = "说起来这事怪我。。。" }, // B铺垫原因
                new DialogInfo(){ name = "Nala", content = "今天我睡过头了，出门比较匆忙，然后装蜡烛的袋子口子没封好！o(╯□╰)o，结果就。。。蜡烛基本丢完了" }, // B说明经过
                new DialogInfo(){ name = "Luna", content = "你还是老样子，哈哈。。" }, // A调侃
                new DialogInfo(){ name = "Nala", content = "所以，所以喽，你帮帮忙，帮我把蜡烛找回来。如果你能帮我找回全部的5根蜡烛，我就送你一把神器。" }, // B提出委托+奖励
                new DialogInfo(){ name = "Luna", content = "神器？(⊙_⊙)" }, // A惊讶
                new DialogInfo(){ name = "Nala", content = "是的，我感觉很适合你，加油！" }, // B鼓励

            },
            //5
            new DialogInfo[]
            {
                new DialogInfo(){ name = "Nala", content = "你还没帮我收集到所有的蜡烛，宝~\r\n"}
            },
            //6
            new DialogInfo[]
            {
                new DialogInfo(){ name = "Nala", content = "可喜啊！竟然一个不差的全收集回来了！" }, // B 赞叹
                new DialogInfo(){ name = "Luna", content = "你知道多累吗？我到处跑，真的很难收集！" }, // A 抱怨（修正原句“你到处跑”为“我到处跑”，逻辑更通顺）
                new DialogInfo(){ name = "Nala", content = "辛苦啦辛苦啦～ 这是给你的奖励，蓝纹火锤，传说中的神器，应该挺适合你的。" }, // B 安抚+给奖励
                new DialogInfo(){ name = "Luna", content = "获得蓝纹火锤（遇到怪物可触发战斗）。哇，谢谢你了！Thanks！(*^▽^*)/ 【50金币】" }, // A 获得奖励+感谢（补充金币格式，和前文一致）
                new DialogInfo(){ name = "Nala", content = "嘿嘿(●'◡'●) 咱们的关系不用客气～ 正好，最近山里出现了一堆怪物，你也算为民除害，帮忙清理5只怪物呗？" }, // B 提出新请求
                new DialogInfo(){ name = "Luna", content = "啊？这才是你的真实目的吧？！" }, // A 拆穿
                new DialogInfo(){ name = "Nala", content = "拜托拜托啦，否则真的很不方便我卖东西呀～" }, // B 解释原因
                new DialogInfo(){ name = "Luna", content = "无语中。。。" }, // A 无奈
                new DialogInfo(){ name = "Nala", content = "求求你了，嗷嗷～ 【60金币】" }, // B 撒娇+悬赏
                new DialogInfo(){ name = "Luna", content = "哎，行吧，谁让你大呢" }, // A 妥协
                new DialogInfo(){ name = "Nala", content = "嘻嘻，那辛苦宝子啦～" }, // B 开心感谢

            },
            //7         
            new DialogInfo[]
            {
                 new DialogInfo(){ name = "Nala", content = "宝，你还没清理干净呢，这样我不方便嘛~\r\n"}
            },
            //8
            new DialogInfo[]
            {
                new DialogInfo(){ name = "Nala", content = "真棒，luna，周围的居民都会十分感谢你的，有机会来我家喝一杯吧~\r\n"},
                new DialogInfo(){ name = "Luna", content = "我觉得可行，哈哈~\r\n"}
            },
            //9
            new DialogInfo[]
            {
                new DialogInfo(){ name = "Nala", content = "改天再见啦"}
            },
        };
        GameManager.Instance.dialogInfoIndex = 0;
        contentIndex = 1;
       
    }

    public void DisPlayDialog()
    {
        if(GameManager.Instance.dialogInfoIndex > 7)
        {
            //对话结束
            return;
        }
        if(contentIndex >= dialogInfoList[GameManager.Instance.dialogInfoIndex].Length)
        {

            if (GameManager.Instance.dialogInfoIndex == 2 && !GameManager.Instance.hasPetTheDog)
            {

            }
            else if (GameManager.Instance.dialogInfoIndex == 4 && GameManager.Instance.candleNum < 5)
            {

            }
            else if (GameManager.Instance.dialogInfoIndex == 6 && GameManager.Instance.killNum < 5)
            {

            }
            else
            {
                GameManager.Instance.dialogInfoIndex++;
            }
            if (GameManager.Instance.dialogInfoIndex == 6)
            {
                GameManager.Instance.ShowMonsters();
            }

            //解除控制
            contentIndex = 0;
            UIManager.Instance.ShowDialog();
            GameManager.Instance.canControlLuna = true;
        }
        else
        {
            //正常对话
            DialogInfo dialogInfo = dialogInfoList[GameManager.Instance.dialogInfoIndex][contentIndex];
            UIManager.Instance.ShowDialog(dialogInfo.content,dialogInfo.name);
            contentIndex++;
            animator.SetTrigger("Talk");
        }
    }

    public void SetContentIndex()
    {
        contentIndex = dialogInfoList[GameManager.Instance.dialogInfoIndex].Length;
    }
}


/// <summary>
/// 结构体
/// </summary>
public struct DialogInfo
{
    public string name;
    public string content;
}
