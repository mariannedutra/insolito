// #if UNITY_EDITOR
// using UnityEditor;
// using UnityEngine;

// public class DynamicStructureEditorWindow : EditorWindow
// {
//     [MenuItem("Window/Dynamic Structure Manager")]
//     public static void ShowWindow()
//     {
//         GetWindow<DynamicStructureEditorWindow>("Estruturas Dinâmicas");
//     }

//     private void OnGUI()
//     {
//         EditorGUILayout.LabelField("Lista de Estruturas Dinâmicas", EditorStyles.boldLabel);

//         if (DynamicStructureManager.Instance != null)
//         {
//             var structures = DynamicStructureManager.Instance.GetDynamicStructures();
//             if (structures.Count == 0)
//             {
//                 EditorGUILayout.LabelField("Nenhuma estrutura registrada.");
//             }
//             else
//             {
//                 foreach (var ds in structures)
//                 {
//                     EditorGUILayout.BeginHorizontal();

//                     // Mostra o nome da estrutura
//                     EditorGUILayout.LabelField(ds.gameObject.name, GUILayout.Width(200));

//                     // Permite alterar o estado via toggle
//                     bool currentState = ds.IsOpen();
//                     bool newState = EditorGUILayout.Toggle("Aberto", currentState);
//                     if (newState != currentState)
//                     {
//                         if (newState)
//                             ds.Open();
//                         else
//                             ds.Close();
//                     }

//                     EditorGUILayout.EndHorizontal();
//                 }
//             }
//         }
//         else
//         {
//             EditorGUILayout.LabelField("DynamicStructureManager não encontrado na cena.");
//         }


//         if (GUILayout.Button("Abrir Todas"))
//         {
//             if (DynamicStructureManager.Instance != null)
//                 DynamicStructureManager.Instance.OpenAllStructures();
//         }
//     }
// }
// #endif
