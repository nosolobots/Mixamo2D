using UnityEngine;
using UnityEngine.Animations;

public class PlayerAnimation : MonoBehaviour
{
    [SerializeField] float forwardModelRotation = 120f;
    [SerializeField] float backwardModelRotation = -60f;

    PlayerMovement playerMovement;
    Animator animator;
    void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();        
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        FlipModel();        
        SetAnimations();
    }

    void SetAnimations()
    {
        float moveX = playerMovement.Velocity.x;
        animator.SetFloat("Speed", Mathf.Abs(moveX));
    }

    void FlipModel()
    {
        float moveX = playerMovement.Velocity.x;
        if (Mathf.Abs(moveX) < 0.1f) return;

        Vector3 rotation = transform.localEulerAngles;
        rotation.y = moveX > 0 ? forwardModelRotation : backwardModelRotation;
        transform.localEulerAngles = rotation;
    }
}
