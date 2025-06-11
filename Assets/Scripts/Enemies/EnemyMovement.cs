using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public enum MovePattern
    {
        Horizontal,
        Vertical,
        CircularClockwise,
        CircularCounterClockwise
    }

    [Header("Basic Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] public float patrolDistance = 3f;

    [Header("MoveSet Settings")]
    [SerializeField] private MovePattern movePattern = MovePattern.Horizontal;

    [Header("Wall Detection")]
    [SerializeField] private Transform wallCheck;
    [SerializeField] private float wallCheckDistance = 0.5f;
    [SerializeField] private LayerMask wallLayer;

    private Vector3 startPosition;
    private int direction = 1;
    private Vector2 moveDirection;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        startPosition = transform.position;
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Define a direção inicial com base no padrão
        switch (movePattern)
        {
            case MovePattern.Vertical:
                moveDirection = Vector2.up;
                break;
            case MovePattern.Horizontal:
            case MovePattern.CircularClockwise:
            case MovePattern.CircularCounterClockwise:
                moveDirection = Vector2.right;
                break;
        }
    }

    void Update()
    {
        transform.Translate(moveDirection * direction * moveSpeed * Time.deltaTime);

        RaycastHit2D wallHit = Physics2D.Raycast(wallCheck.position, moveDirection * direction, wallCheckDistance, wallLayer);

        if (wallHit.collider != null || (patrolDistance > 0 && Vector3.Distance(transform.position, startPosition) >= patrolDistance))
        {
            switch (movePattern)
            {
                case MovePattern.Horizontal:
                case MovePattern.Vertical:
                    direction *= -1;
                    break;

                case MovePattern.CircularClockwise:
                    moveDirection = Rotate90Clockwise(moveDirection);
                    break;

                case MovePattern.CircularCounterClockwise:
                    moveDirection = Rotate90CounterClockwise(moveDirection);
                    break;
            }

            startPosition = transform.position;
        }

        if (moveDirection.x * direction < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (moveDirection.x * direction > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    private Vector2 Rotate90Clockwise(Vector2 dir)
    {
        return new Vector2(dir.y, -dir.x);
    }

    private Vector2 Rotate90CounterClockwise(Vector2 dir)
    {
        return new Vector2(-dir.y, dir.x);
    }
}
