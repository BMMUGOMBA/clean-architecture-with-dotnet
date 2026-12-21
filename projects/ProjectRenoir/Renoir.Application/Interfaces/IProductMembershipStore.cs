using Renoir.Domain.AccessControl;

namespace Renoir.Application.Interfaces;

public interface IProductMembershipStore
{
    ProductMembership? FindMembership(string userId, int productId);
}