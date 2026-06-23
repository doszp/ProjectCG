using UnityEngine;

public class Empurravel : MonoBehaviour
{
    [SerializeField] Rigidbody rb;

    private void Awake()
    {
        if (rb == null)
        {
            Debug.LogError("ERROR: Empurrável não tem rigidbody relacionado. Tentando definir automaticamente", this);
            rb = GetComponent<Rigidbody>();
        }        
    }

    private void Update()
    {
        rb.WakeUp();

        if (rb.linearVelocity.y < 0)
        {
            rb.constraints = RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezeRotation;
        }
        else
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation;
        }
    }

}
