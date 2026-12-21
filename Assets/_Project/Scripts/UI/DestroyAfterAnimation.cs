using UnityEngine;

public class DestroyAfterAnimation : MonoBehaviour
{
    private void Start()
    {
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            float length = anim.GetCurrentAnimatorStateInfo(0).length;
            Destroy(gameObject, length);
        }
        else
        {
            Destroy(gameObject, 0.5f); // Dự phòng nếu không có Animator
        }
    }

    // Hoặc gọi hàm này bằng Animation Event ở frame cuối cùng của clip
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
