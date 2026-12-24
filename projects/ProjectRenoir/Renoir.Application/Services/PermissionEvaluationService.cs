using Renoir.Domain.AccessControl;
using Renoir.Domain.Services;

namespace Renoir.Application.Services;

public sealed class PermissionEvaluationService
{
    private readonly ProductPermissionPolicy _policy;

    public PermissionEvaluationService() : this (new ProductPermissionPolicy())
    {
        
    }

    public PermissionEvaluationService(ProductPermissionPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(policy);

        _policy =policy;
    }

    public bool HasPermission(
        string userId,
        int productId,
        ProductMembership? membership,
        ProductPermission requiredPermission)
    {
        return _policy.HasPermission(
            userId,
            productId,
            membership,
            requiredPermission
        );
    }
}