using System;

namespace CalculateFunding.EndToEnd.Tests.Support
{
    public static class Guard
    {
        public static void IsNotEmptyOrWhiteSpace(string item, string name, string message = null)
        {
            if (!string.IsNullOrWhiteSpace(item))
            {
                return;
            }
            
            throw new ArgumentNullException(name, message);
        }
        
        public static void IsNotNull<TItem>(TItem item, string name, string message = null)
        {
            if (item != null)
            {
                return;
            }
            
            throw new ArgumentNullException(name, message);
        }

        public static void Ensure(bool expression, string message)
        {
            if (expression)
            {
                return;
            }
            
            throw new Exception(message);
        }
    }
}