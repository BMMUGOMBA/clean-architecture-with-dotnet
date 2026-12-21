using Renoir.Domain.AccessControl;
using Renoir.Application.Interfaces;

namespace Renoir.Application.Services;

public sealed class DemoProductMembershipStore : IProductMembershipStore
{
    private readonly List<ProductMembership> _memberships =
        new()
        {
            new("USER-001", 1, ProductRole.Owner),

            new("USER-001", 2, ProductRole.Contributor),

            new("USER-002", 1, ProductRole.Viewer),

            new(
                "USER-003",
                1,
                ProductRole.Contributor,
                DeniedPermissions: ProductPermission.Read
            )
        };

         public ProductMembership? FindMembership(
        string userId,
        int productId)
    {
        return _memberships.FirstOrDefault(
            membership =>
                membership.UserId == userId &&
                membership.ProductId == productId
        );
    }
}