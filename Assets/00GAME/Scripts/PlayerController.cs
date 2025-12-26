using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Animations;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] 
    Animator animtorController;

    bool isAttacking = false;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void MoveByVector(Vector2 direction)
    {
        if(isAttacking) {
            StopMoving();
            return;
        }
        Vector3 moveDir = new Vector3(direction.x, 0, direction.y);
        if (moveDir.sqrMagnitude > 0.01f) // Chỉ quay nếu có hướng đi rõ ràng
        {
            transform.rotation = Quaternion.LookRotation(moveDir, Vector3.up);
        }
        transform.position += moveDir * moveSpeed * Time.deltaTime;
        animtorController.SetBool("Running", true);
    }
    public void StopMoving()
    {
        animtorController.SetBool("Running", false);
    }
    public void Attack(){
        
        animtorController.SetTrigger("Attack");
        isAttacking = true;
        StartCoroutine(AttackDelay());
    }
    IEnumerator AttackDelay(){
        yield return new WaitForSeconds(2f);
        isAttacking = false;
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.transform.tag == "Bullet"){
            Debug.Log("-HP");
            return;
        }
        if(other.transform.parent == null) return;
        if(other.transform.parent.tag == "Enemy" && !isAttacking && other.tag == "PlayerAttack"){
            
            EnemyController enemyCtrl = other.transform.parent.GetComponent<EnemyController>();
            if(!enemyCtrl.isPatrol) return;
            Attack();
            enemyCtrl.Deadth();
        }
    }
}
