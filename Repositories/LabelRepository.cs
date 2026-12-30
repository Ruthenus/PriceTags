using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class LabelRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Label>(context, loggerFactory)
{
}