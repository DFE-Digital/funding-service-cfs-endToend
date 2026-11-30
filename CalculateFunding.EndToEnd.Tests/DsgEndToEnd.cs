using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalculateFunding.EndToEnd.Tests
{
    [TestClass]
    public class DsgEndToEnd : FullEndToEnd
    {
        public DsgEndToEnd() : base("FY",
            DateTime.Now.Ticks.ToString(),
            "DSG",
            "DSG-002",
            "dsg-end2end-2019-09-18",
            "1001349",
            "DSG Rate and Baselines data for End To End.xlsx",
            "PUF",
            "10008915",
            201)
        {
        }
    }
}