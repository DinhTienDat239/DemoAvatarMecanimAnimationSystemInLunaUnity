using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;


public class EnemyController : MonoBehaviour
{
    [SerializeField]
    Animator animator;
    [SerializeField]
    GameObject PatrolPoint1;
    [SerializeField]
    GameObject PatrolPoint2;
    private float moveSpeed = 1f;
    public bool isPatrol = false;
    [SerializeField]
    BulletController bullet;
    public bool shootAllow = true;


    // Start is called before the first frame update
    void Start()
    {
        this.transform.position = new Vector3(this.PatrolPoint2.transform.position.x, this.transform.position.y, this.PatrolPoint2.transform.position.z);
        Patrol();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private Sequence patrolSequence;
    public void Patrol(){
        Debug.Log("Patrol");
        animator.SetBool("Running", false);
        animator.SetBool("Walking", true);
        isPatrol = true;
        if(patrolSequence != null && patrolSequence.IsActive()) patrolSequence.Kill();
        Vector3 patrol1Pos = new Vector3(PatrolPoint1.transform.position.x, this.transform.position.y, PatrolPoint1.transform.position.z);
        Vector3 patrol2Pos = new Vector3(PatrolPoint2.transform.position.x, this.transform.position.y, PatrolPoint2.transform.position.z);
        patrolSequence = DOTween.Sequence();
        float patrol1To2Distance = (patrol2Pos - patrol1Pos).magnitude;
        patrolSequence.Append(this.transform.DOLookAt(patrol1Pos, 0.25f));
        patrolSequence.Append(this.transform.DOMove(patrol1Pos, (patrol1Pos - this.transform.position).magnitude / moveSpeed).SetEase(Ease.Linear));
        patrolSequence.Append(this.transform.DOLookAt(patrol2Pos, 0.25f));
        patrolSequence.Append(this.transform.DOMove(patrol2Pos, patrol1To2Distance / moveSpeed).SetEase(Ease.Linear));
        patrolSequence.OnComplete(() => {
            if(isPatrol) Patrol();
        });
        patrolSequence.Play();
    } 
    Sequence moveSequence;
    public void MoveToTarget(Vector3 targetPos){
        animator.SetBool("Running", true);
        animator.SetBool("Walking", false);
        isPatrol = false;
        if(patrolSequence != null && patrolSequence.IsActive()) patrolSequence.Kill();
        if(moveSequence != null) moveSequence.Kill();
        this.transform.DOKill();
        Vector3 targetPosY = new Vector3(targetPos.x, this.transform.position.y, targetPos.z);
        Vector3 moveDir = (targetPosY - this.transform.position).normalized;
        moveSequence = DOTween.Sequence();
        moveSequence.Append(this.transform.DOLookAt(targetPosY, 0.25f));
        moveSequence.Append(this.transform.DOMove(targetPosY, (targetPosY - this.transform.position).magnitude / moveSpeed).SetEase(Ease.Linear));
        moveSequence.Play();
        moveSequence.OnComplete(() => {
            Patrol();
        });
    }
    public void Shoot(Vector3 targetPos){
        if(!shootAllow) return;
        if(patrolSequence != null && patrolSequence.IsActive()) patrolSequence.Kill();
        if(moveSequence != null) moveSequence.Kill();
        shootAllow = false;
        animator.SetBool("Running", false);
        animator.SetBool("Walking", false);
        animator.SetTrigger("Attack");
        isPatrol = false;
        StartCoroutine(shootDelay());
        Vector3 targetPosY = new Vector3(targetPos.x, this.transform.position.y, targetPos.z);
        Vector3 moveDir = (targetPosY - this.transform.position).normalized;
        this.transform.DOLookAt(targetPosY, 0.25f);
        BulletController b = Instantiate(bullet);
        b.transform.position = this.transform.position;
        b.Init(moveDir);
        b.gameObject.SetActive(true);
    }
    IEnumerator shootDelay(){
        yield return new WaitForSeconds(1f);
        shootAllow = true;
    }
    public void Deadth(){
        animator.SetBool("Running", false);
        animator.SetBool("Walking", false);
        isPatrol = false;
        if(patrolSequence != null && patrolSequence.IsActive()) patrolSequence.Kill();
        this.transform.DOKill();
        animator.SetBool("Running",false);
        animator.SetBool("Walking", false);
        Sequence deathSequence = DOTween.Sequence();
        deathSequence.AppendInterval(0.5f);
        deathSequence.Append(this.transform.DOMoveY(this.transform.position.y + 1, 0.2f));
        deathSequence.AppendCallback(() => {
            this.gameObject.SetActive(false);
        });
        deathSequence.Play();
    }
}
