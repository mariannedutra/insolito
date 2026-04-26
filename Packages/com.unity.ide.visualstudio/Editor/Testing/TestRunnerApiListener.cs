using UnityEditor;

namespace Microsoft.Unity.VisualStudio.Editor.Testing
{
    [InitializeOnLoad]
    internal static class TestRunnerApiListener
    {
        static TestRunnerApiListener()
        {
        }

        public static void RetrieveTestList(string mode)
        {
            // Unity 6000.3 in this project is resolving the Visual Studio package
            // without the Test Runner API assembly. Keep the editor integration
            // active, but disable test-list plumbing instead of hard failing compile.
            VisualStudioIntegration.BroadcastMessage(Messaging.MessageType.TestListRetrieved, $"{mode}:{{}}");
        }

        public static void ExecuteTests(string command)
        {
            // Test execution integration is disabled in this embedded package override.
        }
    }
}
