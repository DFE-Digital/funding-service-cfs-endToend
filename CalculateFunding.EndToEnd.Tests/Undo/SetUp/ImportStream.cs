using System.IO;
using Microsoft.Azure.Cosmos;

namespace CalculateFunding.EndToEnd.Tests.Undo.SetUp
{
    public class ImportStream
    {
        public ImportStream(MemoryStream stream, string partitionKey, string blobName)
        {
            Stream = stream;
            PartitionKey = new PartitionKey(partitionKey);
            BlobName = blobName;
        }

        public MemoryStream Stream { get; }
        
        public PartitionKey PartitionKey { get; }
        
        public string BlobName { get; }
    }
}