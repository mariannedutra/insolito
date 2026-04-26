using System;

namespace Microsoft.Unity.VisualStudio.Editor.Testing
{
    [Serializable]
    internal class TestAdaptorContainer
    {
        public TestAdaptor[] TestAdaptors;
    }

    [Serializable]
    internal class TestAdaptor
    {
        public string Id;
        public string Name;
        public string FullName;
        public string Type;
        public string Method;
        public string Assembly;
        public int Parent;
    }
}
