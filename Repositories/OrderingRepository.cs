using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class OrderingRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Ordering>(context, loggerFactory)
{
}