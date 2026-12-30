using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class DeliveryRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Delivery>(context, loggerFactory)
{
}