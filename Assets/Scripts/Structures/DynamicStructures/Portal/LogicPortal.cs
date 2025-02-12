using UnityEngine;
public class LogicPortal : Portal
{
    // Utilizar quando for criado o componente ou classe Challenge para gerenciar o desafio
    // public Challenge desafio;

    public int desafio;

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
}