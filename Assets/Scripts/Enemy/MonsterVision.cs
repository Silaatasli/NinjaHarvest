using UnityEngine;

public class MonsterVision : MonoBehaviour
{
    [SerializeField] private LayerMask obstacleLayers;

    public bool CanSee(Transform target, float range)
    {
        Vector2 eye = transform.position;
        Vector2 toTarget = (Vector2)target.position - eye;
        float distance = toTarget.magnitude;

        if (distance > range)
        {
            return false;
        }

        RaycastHit2D hit = Physics2D.Raycast(eye, toTarget.normalized, distance, obstacleLayers);
        bool blocked = hit.collider != null;

        Debug.DrawLine(eye, blocked ? hit.point : (Vector2)target.position, blocked ? Color.red : Color.green);
        return !blocked;
    }
}