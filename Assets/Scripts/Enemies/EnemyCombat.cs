using System.Collections;
using UnityEngine;

// OBJETIVO: Este script é responsável por EXECUTAR as ações de combate do inimigo.
// Ele não decide QUANDO atacar, apenas executa a ação quando solicitado.
public class EnemyCombat : MonoBehaviour
{
    [Header("Damage Settings")]
    [SerializeField] private int collisionDamageAmount = 10; // Dano ao encostar
    [SerializeField] private int hitDamageAmount = 20;     // Dano do ataque animado

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    // Causa dano contínuo se o jogador ficar em contato com o inimigo.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth player = collision.gameObject.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(collisionDamageAmount);
            }
        }
    }

    // Esta é a função pública que o EnemyMovement irá chamar.
    public void ExecuteAttack()
    {
        // Toca a animação de ataque
        animator.SetTrigger("attacking");
        
        // Futuramente, o dano pode ser aplicado aqui, talvez com um delay
        // para sincronizar com a animação, ou através de um Animation Event.
        Debug.Log("Inimigo executou o ataque!");
    }
}