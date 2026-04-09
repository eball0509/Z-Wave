using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2f;
    public float rotationSpeed = 360f;

    public void MoveToPlayer(Transform playerTransform)
    {
        // 1. Calculate the direction to the player (2D vector)
        Vector2 directionToPlayer = (playerTransform.position - transform.position).normalized;

        // 2. Calculate the angle (in degrees) towards the player
        float targetAngle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg - 90f;

        // 3. Create the target rotation (as a Quaternion in 3D, but only rotating around Z-axis for 2D)
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);

        // 4. Smoothly rotate towards the target angle (around the Z-axis)
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        // 5. Move towards the player
        transform.position = Vector2.MoveTowards(transform.position, playerTransform.position, speed * Time.deltaTime);
    }

}
