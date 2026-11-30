using System;
using System.Text;

namespace CalculateFunding.EndToEnd.TestSupport.Helpers
{
    public static class RandomString
    {
        public static string Create(int length = 10)
        {
            StringBuilder str = new StringBuilder();
            char c;
            Random random = new Random((int)DateTime.Now.Ticks);

            for (int i = 0; i < length; i++)
            {
                c = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                str.Append(c);
            }

            return str.ToString();
        }
    }
}