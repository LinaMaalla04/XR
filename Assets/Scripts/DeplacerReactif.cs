
using UnityEngine;
using UnityEngine.InputSystem;

public class DeplacerReactif : MonoBehaviour
{
    private Camera cameraPrincipale;
    private Plane planDeplacement;
    private Vector3 decalage;
    private bool enDeplacement;

    private void Awake()
    {
        cameraPrincipale = Camera.main;
    }

    private void OnEnable()
    {
        enDeplacement = false;
    }

    private void Update()
    {
        if (cameraPrincipale == null)
            cameraPrincipale = Camera.main;

        if (cameraPrincipale == null || Mouse.current == null)
            return;

        Vector2 positionSouris = Mouse.current.position.ReadValue();

        if (Mouse.current.leftButton.wasPressedThisFrame)
            CommencerDeplacement(positionSouris);

        if (Mouse.current.leftButton.isPressed && enDeplacement)
            Deplacer(positionSouris);

        if (Mouse.current.leftButton.wasReleasedThisFrame)
            enDeplacement = false;
    }

    private void CommencerDeplacement(Vector2 positionSouris)
    {
        Ray rayon = cameraPrincipale.ScreenPointToRay(positionSouris);

        RaycastHit[] impacts = Physics.RaycastAll(rayon);

        foreach (RaycastHit impact in impacts)
        {
            if (impact.transform == transform ||
                impact.transform.IsChildOf(transform))
            {
                planDeplacement = new Plane(
                    Vector3.up,
                    new Vector3(0, transform.position.y, 0)
                );

                if (planDeplacement.Raycast(rayon, out float distance))
                {
                    decalage = transform.position - rayon.GetPoint(distance);
                    enDeplacement = true;
                }

                return;
            }
        }
    }

    private void Deplacer(Vector2 positionSouris)
    {
        Ray rayon = cameraPrincipale.ScreenPointToRay(positionSouris);

        if (planDeplacement.Raycast(rayon, out float distance))
        {
            Vector3 point = rayon.GetPoint(distance) + decalage;

            transform.position = new Vector3(
                point.x,
                transform.position.y,
                point.z
            );
        }
    }

    private void OnDisable()
    {
        enDeplacement = false;
    }

    private void OnDestroy()
    {
        enDeplacement = false;
    }
}
