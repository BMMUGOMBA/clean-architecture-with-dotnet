using System;

namespace Renoir.Domain.AccessControl;

[Flags]
public enum ProductPermission
{
    None = 0,
    Read = 1,
    Write =2,
    Download =4,
    ManageMembers = 8
}