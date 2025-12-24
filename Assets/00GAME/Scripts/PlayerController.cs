using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] 
    Animator animtorController;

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
}
