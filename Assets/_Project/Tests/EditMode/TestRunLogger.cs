using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

namespace Mahjong.Model.Tests
{
    [InitializeOnLoad]
    public static class TestRunLogger
    {
        private const string LogPrefix = "[TestRun]";

        private static readonly TestRunnerApi Api = ScriptableObject.CreateInstance<TestRunnerApi>();

        static TestRunLogger()
        {
            Api.RegisterCallbacks(new Callbacks());
        }

        private class Callbacks : ICallbacks
        {
            public void RunStarted(ITestAdaptor testsToRun) { }

            public void TestStarted(ITestAdaptor test) { }

            public void TestFinished(ITestResultAdaptor result)
            {
                if (result.HasChildren) return;
                Debug.Log($"{LogPrefix} {result.TestStatus} {result.Test.FullName} {result.Message}");
            }

            public void RunFinished(ITestResultAdaptor result)
            {
                Debug.Log($"{LogPrefix} Finished: {result.PassCount} passed, {result.FailCount} failed, {result.SkipCount} skipped");
            }
        }
    }
}
