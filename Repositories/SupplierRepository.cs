using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class SupplierRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Supplier>(context, loggerFactory)
{
}