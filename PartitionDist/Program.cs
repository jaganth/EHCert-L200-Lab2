using Azure.Identity;
using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Producer;
using System;
using System.Text;
using System.Threading.Tasks;

namespace PartitionDist
{
    class Program
    {
        // Fully qualified Event Hubs namespace (no connection string — uses Managed Identity)
        static string fullyQualifiedNamespace = "ehlab2-ns-3dbkbvgazmng2.servicebus.windows.net";
        static string eventhubName = "EHLab2Hub";

        static async Task Main(string[] args)
        {
            var credential = new DefaultAzureCredential();

            // Create Event Hub producer client using Managed Identity
            await using var producerClient = new EventHubProducerClient(
                fullyQualifiedNamespace, eventhubName, credential);

            // Send 100 messages to the Event Hub, all routed to the same logical partition
            var batchOptions = new CreateBatchOptions { PartitionKey = "FirstPartition" };
            using (EventDataBatch eventBatch = await producerClient.CreateBatchAsync(batchOptions))
            {
                for (int i = 0; i < 100; i++)
                {
                    eventBatch.TryAdd(new EventData(Encoding.UTF8.GetBytes("Hello World!")));
                }
                await producerClient.SendAsync(eventBatch);
            }

            // Display the distribution of messages in each partition
            string[] partitionIds = await producerClient.GetPartitionIdsAsync();
            foreach (string partitionId in partitionIds)
            {
                var partInfo = await producerClient.GetPartitionPropertiesAsync(partitionId);
                Console.WriteLine(
                    $"Partition {partitionId} contains {partInfo.LastEnqueuedSequenceNumber} messages");
            }
        }
    }
}
