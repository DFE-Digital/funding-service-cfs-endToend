using System;
using System.Collections.Generic;
using System.Text;

namespace CalculateFunding.EndToEnd.Tests.Support
{
    public static class StringExtensions
    {
        public static byte[] AsUTF8Bytes(this string input)
        {
            return string.IsNullOrWhiteSpace(input) ? new byte[0] : Encoding.UTF8.GetBytes(input);
        }

        public static string Join(this IEnumerable<string> inputs, string separator = null)
        {
            return string.Join(separator ?? Environment.NewLine, inputs);
        } 
    }
}