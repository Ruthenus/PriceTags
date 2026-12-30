using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class RegionRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Region>(context, loggerFactory)
{
}