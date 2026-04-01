using UnityEngine;

public class PooledBullet : MonoBehaviour
{
    //release the object to get it to the pool
    public void Release()
    {
        gameObject.SetActive(false);
        gameObject.transform.position = Vector3.zero;
    }
}
