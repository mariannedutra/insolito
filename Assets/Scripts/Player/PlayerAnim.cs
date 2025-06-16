using UnityEngine;

public class PlayerAnim : MonoBehaviour
{
    private PlayerController player;
    private Animator anim;
    private PlayerCombat combat;
    void Start()
    {
        player = GetComponent<PlayerController>();
        anim = GetComponent<Animator>();
        combat = GetComponent<PlayerCombat>();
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

        if (Input.GetKeyDown(KeyCode.K))
        {
            anim.SetTrigger("attack");
        }
        
    }
}
