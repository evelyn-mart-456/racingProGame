using UnityEngine;
using Unity.Netcode;

public class PlayerMovement : NetworkBehaviour
{
    public float speed = 5f;
    public float turnSpeed = 100f;

    void Update()
{
    if (!IsOwner) return;

    // 🚫 Don't move before race starts
    if (!GameManager.Instance.raceStarted) return;

    float move = Input.GetAxis("Vertical") * speed * Time.deltaTime;
    float turn = Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime;

    transform.Translate(0, 0, move);
    transform.Rotate(0, turn, 0);
}
}
