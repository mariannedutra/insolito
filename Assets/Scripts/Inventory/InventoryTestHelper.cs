// // InventoryTestHelper.cs
//   using UnityEngine;

//   public class InventoryTestHelper : MonoBehaviour
//   {
//       void Update()
//       {
//           // Seleciona o primeiro slot ao apertar '1', segundo com '2', etc. (para a hotbar)
//           if (Input.GetKeyDown(KeyCode.Alpha1)) SelectSlotUI(0);
//           if (Input.GetKeyDown(KeyCode.Alpha2)) SelectSlotUI(1);
//           // Adicione mais para outros slots se necessário

//           if (Input.GetKeyDown(KeyCode.Space)) // Tecla para consumir o item selecionado
//           {
//               if (PlayerInventory.Instance != null)
//               {
//                   InventoryEntry consumedDetails;
//                   bool success = PlayerInventory.Instance.ConsumeSelectedItem(out consumedDetails);
//                   if (success)
//                   {
//                       if(consumedDetails.itemDefinition != null) // Verifica se algo foi realmente "consumido" ou retornado
//                       {
//                           Debug.Log($"TESTE: Item '{consumedDetails.itemDefinition.Name}' consumido. Usos restantes: {consumedDetails.usesRemaining}. Foi removido? {(consumedDetails.usesRemaining <= 0 && consumedDetails.itemDefinition.DestroyOnMaxUses)}");
//                       }
//                       else {
//                           Debug.Log("TESTE: ConsumeSelectedItem retornou true, mas consumedDetails estava vazio (item pode ter sido removido e seleção resetada).");
//                       }
//                   }
//                   else
//                   {
//                       Debug.Log("TESTE: Falha ao consumir o item selecionado (já sem usos ou nada selecionado).");
//                   }
//               }
//           }

//           // Para adicionar itens de teste ao inventário (se não fez no PlayerInventory.Start)
//           if (Input.GetKeyDown(KeyCode.P)) {
//               PlayerInventory.Instance?.AddTestItems();
//           }
//       }

//       void SelectSlotUI(int slotIndex)
//       {
//           // Precisamos acessar a InventoryUI para simular um clique no slot.
//           // Ou, mais diretamente, apenas chamar o PlayerInventory para atualizar sua seleção interna.
//           // Isso é mais para testar a lógica do PlayerInventory do que a UI completa.
//           var inventoryUI = FindFirstObjectByType<InventoryUI>(); // Não é ideal em Update, mas ok para teste rápido
//           if (inventoryUI != null) {
//               inventoryUI.SelectSlotVisual(slotIndex); // Isso também chamará PlayerInventory.UpdateSelectedUIIndex
//               Debug.Log($"TESTE: Tentando selecionar slot visual {slotIndex}.");
//           } else {
//                // Se não encontrar a UI, podemos tentar setar diretamente no inventário para teste
//                if(PlayerInventory.Instance != null) {
//                    PlayerInventory.Instance.UpdateSelectedUIIndex(slotIndex);
//                    Debug.Log($"TESTE: Seleção do PlayerInventory definida para o índice {slotIndex} (sem interação com UI).");
//                }
//           }
//       }
//   }