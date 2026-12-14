using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class SwordEnemy : MonoBehaviour
{
    public Rigidbody RB;
    public float Speed = 3;
    public GameObject Target;

    private void Awake()
    {
        if (RB == null)
            RB = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        if (Target == null)
            return;

        Vector3 direction = Target.transform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude == 0f)
            return;

        direction.Normalize();
        RB.MoveRotation(Quaternion.LookRotation(direction));

        Vector3 velocity = RB.linearVelocity;
        Vector3 horizontalVelocity = new Vector3(velocity.x, 0f, velocity.z);
        horizontalVelocity = Vector3.Lerp(horizontalVelocity, direction * Speed, 10f * Time.fixedDeltaTime);
        RB.linearVelocity = new Vector3(horizontalVelocity.x, velocity.y, horizontalVelocity.z);
    }
}
