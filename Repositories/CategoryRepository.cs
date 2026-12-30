using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class CategoryRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Category>(context, loggerFactory)
{
}