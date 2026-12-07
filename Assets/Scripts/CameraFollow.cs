
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform personnage;

    public float distance = 5f;
    public float hauteur = 2.5f;
    public float vitesseSuivi = 5f;

    private void LateUpdate()
    {
        if (personnage == null)
            return;

        Vector3 positionVoulue =
            personnage.position
            - personnage.forward * distance
            + Vector3.up * hauteur;

        transform.position = Vector3.Lerp(
            transform.position,
            positionVoulue,
            vitesseSuivi * Time.deltaTime
        );

        Vector3 pointRegarde = personnage.position
            + Vector3.up * 1.5f;

        transform.LookAt(pointRegarde);
    }
}
