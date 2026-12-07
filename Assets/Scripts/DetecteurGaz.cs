
using UnityEngine;

public class DetecteurGaz : MonoBehaviour
{
    private bool detecteurActif;

    private void Awake()
    {
        detecteurActif = false;
        Debug.Log("DetecteurGaz initialise.");
    }

    private void OnEnable()
    {
        detecteurActif = true;
        Debug.Log("DetecteurGaz active.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!detecteurActif)
            return;

        if (other.gameObject.name == "Particule_CO2")
        {
            Debug.Log("Gaz detecte ! L'extracteur doit demarrer.");
        }
    }

    private void OnDisable()
    {
        detecteurActif = false;
    }

    private void OnDestroy()
    {
        detecteurActif = false;
    }
}
