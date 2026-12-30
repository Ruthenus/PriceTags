using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class ServiceRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Service>(context, loggerFactory)
{
}