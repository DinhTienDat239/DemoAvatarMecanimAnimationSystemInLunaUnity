using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class EnemyController : MonoBehaviour
{
    [SerializeField]
    Animator animator;
    [SerializeField]
    GameObject PatrolPoint1;
    [SerializeField]
    GameObject PatrolPoint2;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Patrol(){

    }
    public void Deadth(){
        animator.SetBool("Running",false);
        animator.SetBool("Walking", false);

    }
}
