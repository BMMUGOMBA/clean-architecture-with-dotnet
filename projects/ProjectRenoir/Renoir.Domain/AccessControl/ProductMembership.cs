namespace Renoir.Domain.AccessControl;

public sealed record ProductMembership(
    string UserId,
    int ProductId,
    ProductRole Role,
    ProductPermission GrantedPermissions =
        ProductPermission.None,
    ProductPermission DeniedPermissions =
        ProductPermission.None
);