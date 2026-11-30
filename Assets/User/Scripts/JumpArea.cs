using DG.Tweening;
using UnityEngine;

public class JumpArea : MonoBehaviour
{
    public Transform jumpPointA;
    public Transform jumpPointB;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Luna"))
        {
            LunaController controller = collision.GetComponent<LunaController>();
            controller.Jump(true);
            float disA = Vector3.Distance(controller.transform.position, jumpPointA.position);
            float disB = Vector3.Distance(controller.transform.position, jumpPointB.position);
            Transform targetTrans;

            targetTrans = disA > disB ? jumpPointA : jumpPointB;
            controller.transform.DOMove(targetTrans.position, 0.5f).OnComplete(() => { EndJump(controller); });

            //没有父级
/*            Transform lunaLocalTrans = controller.transform;
            Sequence sequence = DOTween.Sequence();
            sequence.Append(lunaLocalTrans.DOLocalMoveY(7.4f, 0.25f).SetEase(Ease.InOutSine));
            sequence.Append(lunaLocalTrans.DOLocalMoveY(6.4f, 0.25f).SetEase(Ease.InOutSine));
            sequence.Play();*/
           

            /*  if( disA > disB )
              {
                  //B近 跳A
                  targetTrans = jumpPointA;
              }
              else
              {
                  targetTrans = jumpPointB;
              }*/
        }
    }

    private void EndJump(LunaController controller)
    {
        controller.Jump(false);
    }
}
