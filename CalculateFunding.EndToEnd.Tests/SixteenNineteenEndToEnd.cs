using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalculateFunding.EndToEnd.Tests
{
    [TestClass]
    public class SixteenNineteenEndToEnd : FullEndToEnd
    {
        public SixteenNineteenEndToEnd() : base("AS",
            DateTime.Now.Ticks.ToString(),
            "1619",
            "1619-001",
            "1619-end2end-2022-05-03-197",
            "1780200",
            "2223_1619_Students_25032022.v51.v8.xlsx",
            "StudentsR04TotalforRATIO",
            "10000055",
            1604)
        {
        }
    }
}