using UnityEngine;

public class TargetArrow : MonoBehaviour
{
    public Transform player;
    public Transform target;

    void Update()
    {
        bool canPoint = player != null && target != null && target.gameObject.activeInHierarchy;
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = canPoint;
        }

        if (!canPoint)
        {
            return;
        }

        Vector2 direction = target.position - player.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
