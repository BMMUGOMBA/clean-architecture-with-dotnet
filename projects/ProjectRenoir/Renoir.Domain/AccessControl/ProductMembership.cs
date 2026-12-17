namespace Renoir.Domain.AccessControl;

public sealed record ProductMembership(
    string UserId,
    int ProductId,
    ProductRole Role,
    ProductPermission GrantedPermission = ProductPermission.None,
    ProductPermission DeniedPermissions = ProductPermission.None
);