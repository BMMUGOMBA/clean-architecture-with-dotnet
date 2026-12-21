using Renoir.Application.Interfaces;
using Renoir.Domain.AccessControl;

namespace Renoir.Application.Tests.TestDoubles;

public sealed class StubProductMembershipStore
    : IProductMembershipStore
{
    private readonly ProductMembership? _membership;

    public StubProductMembershipStore(
        ProductMembership? membership)
    {
        _membership = membership;
    }

    public ProductMembership? FindMembership(
        string userId,
        int productId)
    {
        return _membership;
    }
}