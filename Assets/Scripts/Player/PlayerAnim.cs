using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    private PlayerController player;
    private Animator anim;
    private PlayerCombat playerCombat; // Adicionar referência

    void Start()
    {
        player = GetComponent<PlayerController>();
        anim = GetComponent<Animator>();
        playerCombat = GetComponent<PlayerCombat>(); // Obter referência
    }

    void Update()
    {
        if (player.direction.sqrMagnitude > 0)
        {
            anim.SetInteger("transition", 1);
        }
        else
        {
            anim.SetInteger("transition", 0);
        }

        if (player.direction.x > 0)
        {
            transform.eulerAngles = new Vector2(0, 0);
        }
        else if (player.direction.x < 0)
        {
            transform.eulerAngles = new Vector2(0, 180);
        }

        // Só permite trigger de ataque se não estiver atacando
        if (Input.GetKeyDown(KeyCode.K) && !playerCombat.IsAttacking)
        {
            anim.SetTrigger("attack");
        }
    }

    // Método público para PlayerCombat chamar
    public void TriggerAttackAnimation()
    {
        anim.SetTrigger("attack");
    }
}
