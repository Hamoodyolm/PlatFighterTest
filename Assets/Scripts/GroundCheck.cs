using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public BoxCollider2D groundCheckCollider;
    public PlayerMovement parentPlayerMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        groundCheckCollider = GetComponent<BoxCollider2D>();
        parentPlayerMovement = GetComponentInParent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void FixedUpdate()
    {
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<Ground>() != null)
        {
            parentPlayerMovement.isGrounded = true;
            Debug.Log("Touched " + other.name);
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Ground>() != null)
        {
            parentPlayerMovement.isGrounded = false;
        }
    }
}
