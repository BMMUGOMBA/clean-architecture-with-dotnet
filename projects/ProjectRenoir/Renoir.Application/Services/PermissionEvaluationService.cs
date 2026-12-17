using Renoir.Domain.AccessControl;

namespace Renoir.Application.Services;

public sealed class PermissionEvaluationService
{
    private const ProductPermission AllPermissions =
        ProductPermission.Read |
        ProductPermission.Write |
        ProductPermission.Download |
        ProductPermission.ManageMembers;

    public bool HasPermission(
        string userId,
        int productId,
        ProductMembership? membership,
        ProductPermission requiredPermission)
    {
        if (membership is null ||
            string.IsNullOrWhiteSpace(userId) ||
            productId <= 0 ||
            membership.UserId != userId ||
            membership.ProductId != productId)
        {
            return false;
        }

        if (requiredPermission == ProductPermission.None ||
            (requiredPermission & ~AllPermissions) != 0)
        {
            return false;
        }

        if (membership.Role is not
            (ProductRole.Viewer or
             ProductRole.Contributor or
             ProductRole.Owner))
        {
            return false;
        }

        ProductPermission defaultPermissions =
            GetDefaultPermissions(membership.Role);

        ProductPermission effectivePermissions =
            (defaultPermissions |
             membership.GrantedPermissions)
             & ~membership.DeniedPermissions
             & AllPermissions;

        return (effectivePermissions & requiredPermission)
            == requiredPermission;
    }

    private static ProductPermission GetDefaultPermissions(
        ProductRole role)
    {
        return role switch
        {
            ProductRole.Viewer =>
                ProductPermission.Read,

            ProductRole.Contributor =>
                ProductPermission.Read |
                ProductPermission.Write |
                ProductPermission.Download,

            ProductRole.Owner =>
                AllPermissions,

            _ => ProductPermission.None
        };
    }
}