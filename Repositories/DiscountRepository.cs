using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class DiscountRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Discount>(context, loggerFactory)
{
}