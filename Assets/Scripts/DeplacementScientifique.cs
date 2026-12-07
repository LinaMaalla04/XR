
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class DeplacementScientifique : MonoBehaviour
{
    public float vitesse = 2f;

    private NavMeshAgent agent;
    private Animator animator;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        agent.updateRotation = false;
        agent.ResetPath();

        Debug.Log("Controle First Person initialise.");
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        float vertical = 0f;

        if (Keyboard.current.upArrowKey.isPressed)
            vertical = 1f;

        if (Keyboard.current.downArrowKey.isPressed)
            vertical = -1f;

        if (vertical != 0f)
        {
            Vector3 direction = transform.forward * vertical;

            agent.Move(direction * vitesse * Time.deltaTime);

            animator.speed = 1f;
        }
        else
        {
            animator.speed = 0f;
        }
    }
}
