using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class WarrantyRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Warranty>(context, loggerFactory)
{
}