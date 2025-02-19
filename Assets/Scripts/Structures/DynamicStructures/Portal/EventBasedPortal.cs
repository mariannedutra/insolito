using UnityEngine;
public class EventBasedPortal : Portal
{
    private bool eventoAtivado = false;

    public void ActivateEvent()
    {
        eventoAtivado = true;
        Debug.Log($"{gameObject.name} ativou o evento.");
    }
    
    public void DeactivateEvent()
    {
        eventoAtivado = false;
        Debug.Log($"{gameObject.name} desativou o evento.");
    }

    public override void ValidateAndOpen()
    {
        if (eventoAtivado)
        {
            Open();
            Debug.Log($"{gameObject.name} abriu após o evento.");
        }
        else
        {
            Debug.Log($"{gameObject.name} não abriu: evento não ativado.");
        }
    }

    public void OnMouseDown()
    {
        ValidateAndOpen();
    }
}

