using UnityEngine;

public class PhoneAnimation : MonoBehaviour
{
    [SerializeField] private Animator phoneAnimator; 

    public void StartRinging()
    {
        phoneAnimator.SetBool("IsRInging", true);
    }


    public void StopRinging()
    {
        phoneAnimator.SetBool("IsRInging", false);
            
            
            
    }
}
