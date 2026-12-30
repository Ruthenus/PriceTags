using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class ProductRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Product>(context, loggerFactory)
{
}