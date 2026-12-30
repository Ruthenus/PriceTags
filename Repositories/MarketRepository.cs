using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class MarketRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Market>(context, loggerFactory)
{
}