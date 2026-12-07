
using UnityEngine;

public class ReactionChimique : MonoBehaviour
{
    [Header("Reactif oppose")]
    public GameObject autreReactif;

    [Header("Gaz produit")]
    public int nombreParticules = 30;
    public float distanceReaction = 0.6f;
    public float forceMontee = 1.5f;

    private bool reactionDeclenchee;
    private bool scriptActif;

    private void Awake()
    {
        reactionDeclenchee = false;
        scriptActif = false;

        Debug.Log("Reaction chimique initialisee.");
    }

    private void OnEnable()
    {
        scriptActif = true;
        Debug.Log("Reaction chimique active.");
    }

    private void Update()
    {
        if (!scriptActif || reactionDeclenchee || autreReactif == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            autreReactif.transform.position
        );

        if (distance <= distanceReaction)
        {
            reactionDeclenchee = true;
            ProduireGaz();
        }
    }

    private void ProduireGaz()
    {
        Debug.Log("Reaction declenchee : degagement de CO2 !");

        for (int i = 0; i < nombreParticules; i++)
        {
            GameObject gaz =
                GameObject.CreatePrimitive(PrimitiveType.Sphere);

            gaz.name = "Particule_CO2";

            gaz.transform.position = transform.position
                + Random.insideUnitSphere * 0.2f;

            float taille = Random.Range(0.04f, 0.09f);
            gaz.transform.localScale = Vector3.one * taille;

            Rigidbody rb = gaz.AddComponent<Rigidbody>();
            rb.useGravity = false;

            rb.linearVelocity = new Vector3(
                Random.Range(-0.3f, 0.3f),
                forceMontee,
                Random.Range(-0.3f, 0.3f)
            );

            Destroy(gaz, 5f);
        }
    }

    private void OnDisable()
    {
        scriptActif = false;
    }

    private void OnDestroy()
    {
        scriptActif = false;
    }
}
