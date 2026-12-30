using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class AddressRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Address>(context, loggerFactory)
{
}