using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : NetworkBehaviour
{
    public float speed = 10f;
    public float turnSpeed = 100f;

    private Rigidbody rb;

    public override void OnNetworkSpawn()
    {
        rb = GetComponent<Rigidbody>();

        if (IsOwner)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
        else
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void FixedUpdate()
    {
        if (!IsOwner) return;
        if (GameManager.Instance == null) return;
        if (!GameManager.Instance.raceStarted.Value) return;

        float move = Input.GetAxis("Vertical");
        float turn = Input.GetAxis("Horizontal");

        // Auto-stop when no input
        if (Mathf.Abs(move) < 0.1f)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.drag = 2f;
            rb.angularDrag = 3f;
            return;
        }

        // Normal movement drag
        rb.drag = 0.1f;
        rb.angularDrag = 0.1f;

        // Forward direction (flattened so car never moves upward)
        Vector3 forward = new Vector3(transform.forward.x, 0, transform.forward.z).normalized;

        // Movement
        Vector3 moveDir = forward * move * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + moveDir);

        // Turning
        Quaternion turnRot = Quaternion.Euler(0f, turn * turnSpeed * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * turnRot);
    }
}



