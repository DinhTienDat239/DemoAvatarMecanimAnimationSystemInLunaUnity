
using DG.Tweening;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

public class BulletController : MonoBehaviour
{
    float moveSpeed = 2f;
    Vector3 moveDir = new Vector3();

    // Update is called once per frame
    void Update()
    {
         transform.position += moveDir.normalized * moveSpeed * Time.deltaTime;
    }
    public void Init(Vector3 dir){
        moveDir = dir;
        this.transform.DOLookAt(dir,0f);
    }
}
