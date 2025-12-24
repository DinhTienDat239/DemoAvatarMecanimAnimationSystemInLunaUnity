using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


public class PlayerInput : MonoBehaviour
{
    private Vector2 startTouchPosition;
    private Vector2 currentTouchPosition;
    private bool isTouching;
    [SerializeField]
    private PlayerController playerController;

    void Awake()
    {
        playerController = FindObjectOfType<PlayerController>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        TouchHandler();
        if(isTouching){
            currentTouchPosition = Input.mousePosition;
            Vector2 direction = (currentTouchPosition - startTouchPosition) * 0.1f;
            if(direction.magnitude > 10f){
                direction = direction.normalized * 10f;
            }
            playerController.MoveByVector(direction);
        }
    }
    public void TouchHandler(){
        if(Input.GetMouseButtonDown(0)){
            startTouchPosition = Input.mousePosition;
            isTouching = true;
        }
        else if(Input.GetMouseButtonUp(0)){
            isTouching = false;
            playerController.StopMoving();
        }        
    }
}
