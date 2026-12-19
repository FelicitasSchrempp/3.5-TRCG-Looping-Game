using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void SetAnimation(int id)
    {
        _animator.SetTrigger("ActionTrigger");
        _animator.SetInteger("ActionID", id);
    }
}
