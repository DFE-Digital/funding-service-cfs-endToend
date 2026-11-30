using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CalculateFunding.EndToEnd.Tests
{
    [TestClass]
    public class PsgEndToEnd : FullEndToEnd
    {
        public PsgEndToEnd() : base(
            "AY",
            DateTime.Now.Ticks.ToString(),
            "PSG",
            "TotalAllocation",
            "psg-end2end-2021-04-08-02",
            "1221999",
            "PE and Sports Grant Data End To End Upload 2019.09.17.xlsx",
            "NumberOfSoleRegisteredOfSoleMainOfPupilsInYearGroup1",
            "10079319",
            30)
        {
        }
    }
}