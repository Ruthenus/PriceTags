using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class StandardRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Standard>(context, loggerFactory)
{
}