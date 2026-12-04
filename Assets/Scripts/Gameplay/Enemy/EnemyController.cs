using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public void Awake()
    {
        Debug.Log("initialize enemy");
    }

    public void Destroy()
    {
        Debug.Log("enemy is killing and disapear");
    }
}