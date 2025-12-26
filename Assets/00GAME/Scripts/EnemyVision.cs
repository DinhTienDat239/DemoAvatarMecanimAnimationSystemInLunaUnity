using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyVision : MonoBehaviour
{
    [SerializeField]
    EnemyController enemyController;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerStay(Collider other)
    {
        if(other.tag == "Player" && enemyController.shootAllow){
            enemyController.Shoot(other.transform.position);
        }
    }
    void OnTriggerExit(Collider other){
        if(other.tag == "Player"){
            enemyController.MoveToTarget(other.transform.position);
        }
    }
    
}
