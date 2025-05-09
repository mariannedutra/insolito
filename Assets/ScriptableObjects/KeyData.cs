// KeyData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewKey", menuName = "Items/Key", order = 2)]
public class KeyData : ItemData // Herda de ItemData
{
    [Header("Configurações Específicas da Chave")]
    [SerializeField]
    private string keyId; // Um identificador para qual porta/fechadura esta chave abre

    public string KeyId => keyId;

}