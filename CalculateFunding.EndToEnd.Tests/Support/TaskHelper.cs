using System.Collections.Generic;
using System.Threading.Tasks;

namespace CalculateFunding.EndToEnd.Tests.Support
{
    public static class TaskHelper
    {
        public static async Task WhenAllAndThrow(IEnumerable<Task> tasks)
        {
            if (tasks == null) return;
            
            await Task.WhenAll(tasks);
            
            foreach (Task task in tasks)
            {
                if (task.Exception != null)
                {
                    throw task.Exception;
                }
            }
        }
    }
}