using System;

namespace Microsoft.Unity.VisualStudio.Editor.Testing
{
    [Serializable]
    internal class TestResultAdaptorContainer
    {
        public TestResultAdaptor[] TestResultAdaptors;
    }

    [Serializable]
    internal class TestResultAdaptor
    {
        public string Name;
        public string FullName;
        public int PassCount;
        public int FailCount;
        public int InconclusiveCount;
        public int SkipCount;
        public string ResultState;
        public string StackTrace;
        public TestStatusAdaptor TestStatus;
        public int Parent;
    }
}
