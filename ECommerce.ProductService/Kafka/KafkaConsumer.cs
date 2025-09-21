
using Confluent.Kafka;
using ECommerce.Model;
using Newtonsoft.Json;

namespace ECommerce.ProductService.Kafka
{
    public class KafkaConsumer : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public KafkaConsumer(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return Task.Run(() => ConsumeAsync("order-topic", stoppingToken), stoppingToken);
        }

        public async Task ConsumeAsync(string topic, CancellationToken cancellationToken)
        {
            var config = new ConsumerConfig
            {
                GroupId = "product-service-group",
                BootstrapServers = "localhost:9092",
                AutoOffsetReset = Confluent.Kafka.AutoOffsetReset.Earliest
            };
            using var consumer = new ConsumerBuilder<string, string>(config).Build();
            consumer.Subscribe(topic);

            while (!cancellationToken.IsCancellationRequested)
            {
                var consumeResult = consumer.Consume(cancellationToken);

                var order = JsonConvert.DeserializeObject<OrderModel>(consumeResult.Message.Value);

                using var scope = _serviceScopeFactory.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<Data.ProductDbContext>();

                var product = await dbContext.Products.FindAsync(order.ProductId);
                if (product != null)
                {
                    product.Quantity -= order.Quantity;
                    await dbContext.SaveChangesAsync();
                }
            }
            consumer.Close();
        }
    }
}
