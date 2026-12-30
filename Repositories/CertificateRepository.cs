using Microsoft.Extensions.Logging;
using PriceTags.Models;

namespace PriceTags.Repositories;

public class CertificateRepository(PriceTagsDbContext context,
    ILoggerFactory loggerFactory) : Repository<Certificate>(context, loggerFactory)
{
}