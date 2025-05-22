using UnityEngine;

public class Enemy : MonoBehaviour
{
    public enum EnemyType
    {
        Positive,
        Negative,
        Neutral
    }

    [Header("Enemy Settings")]
    [SerializeField] private EnemyType enemyType = EnemyType.Positive;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        switch (enemyType)
        {
            case EnemyType.Positive:
                spriteRenderer.color = Color.black;
                break;
            case EnemyType.Negative:
                spriteRenderer.color = Color.white;
                break;
            case EnemyType.Neutral:
                spriteRenderer.color = Color.gray;
                break;
        }
    }
}
