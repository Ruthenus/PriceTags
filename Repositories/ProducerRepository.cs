using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class ProducerRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Producer>(context, loggerFactory)
{
}