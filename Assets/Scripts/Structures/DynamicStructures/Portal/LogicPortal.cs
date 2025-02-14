using UnityEngine;
public class LogicPortal : Portal
{
    // Utilizar quando for criado o componente ou classe Challenge para gerenciar o desafio
    // public Challenge desafio;

    public LogicChallenge desafio;

    public override void ValidateAndOpen()
    {
        if (desafio != null && desafio.CheckSolution())
        {
            Open();
            Debug.Log($"{gameObject.name} abriu após resolver o desafio lógico.");
        }
        else
        {
            Debug.Log($"{gameObject.name} não abriu: desafio não resolvido.");
        }
    }
    public void OnMouseDown()
    {
        if (desafio != null)
        {
            desafio.CheckSolution();
        }
        ValidateAndOpen(); 
    }

}

    // Script para testar o funcionamento do Portal Lógico
public class LogicChallenge : MonoBehaviour
{
    [SerializeField] 
    public bool solution = true;
    
    public bool CheckSolution() => solution;
}

