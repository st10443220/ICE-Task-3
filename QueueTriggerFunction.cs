using Azure;
using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MockAzureFunction
{
    public class ProductEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = "ProductPartition";
        public string RowKey { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = "Sample Product";
        public int Quantity { get; set; } = 10;
        public decimal Price { get; set; } = 100.0m;
        public bool Clearance { get; set; } = false;
        public ETag ETag { get; set; } = ETag.All;
        public DateTimeOffset? Timestamp { get; set; }
    }

    public class QueueTriggerFunction
    {
        [Function("QueueTriggerFunction")]
        public async Task Run(
            [QueueTrigger("myqueue-items", Connection = "AzureWebJobsStorage")] string myQueueItem,
            FunctionContext context
        )
        {
            var logger = context.GetLogger("QueueTriggerFunction");
            logger.LogInformation($"Queue message received: {myQueueItem}");

            // MOCK: pretend to insert into Azure Table Storage
            ProductEntity product = new ProductEntity
            {
                Name = myQueueItem,
                Quantity = 5,
                Price = 50.0m,
                Clearance = true,
            };

            // Simulate async table insert
            await Task.Delay(500); // pretend we wrote to the table
            logger.LogInformation($"Mock insert into Table Storage for product: {product.Name}");
        }
    }
}
