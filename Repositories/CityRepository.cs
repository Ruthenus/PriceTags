using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class CityRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<City>(context, loggerFactory)
{
}