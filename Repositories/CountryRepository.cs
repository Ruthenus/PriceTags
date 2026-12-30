using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class CountryRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Country>(context, loggerFactory)
{
}