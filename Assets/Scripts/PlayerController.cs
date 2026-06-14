using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    public Transform boss;          // Boss 本體
    public float bossBlockRadius = 3f;

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0, v);

        if (move.magnitude > 1f)
        {
            move = move.normalized;
        }

        Vector3 nextPos =
            transform.position +
            move * moveSpeed * Time.deltaTime;

        // 不讓玩家走進 Boss
        if (Vector3.Distance(nextPos, boss.position) > bossBlockRadius)
        {
            transform.position = nextPos;
        }
    }
}