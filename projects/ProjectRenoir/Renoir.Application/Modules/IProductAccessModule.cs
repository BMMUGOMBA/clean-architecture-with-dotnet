using Renoir.Domain.AccessControl;

namespace Renoir.Application.Modules.AccessControl;

public interface IProductAccessModule
{
    bool HasPermission(
        string userId,
        int productId,
        ProductPermission requiredPermission
    );
}