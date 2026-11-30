using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using CalculateFunding.EndToEnd.TestSupport.Config;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalculateFunding.EndToEnd.Tests
{
    [TestClass]
    public static class Initialize
    {
        [AssemblyInitialize]
        public static void AssemblyInitialize(TestContext context)
        {
            SettingsService.InitializeConfig();
        }

        [AssemblyCleanup]
        public static void AssemblyCleanup()
        {
        }
    }
}
