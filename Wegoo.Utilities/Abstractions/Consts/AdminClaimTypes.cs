namespace Wegoo.Utilities.Abstractions.Consts;

/// <summary>Claim type used to store an admin permission on a role (AspNetRoleClaims table).</summary>
public static class AdminClaimTypes
{
    public const string Permission = "permission";
}

/// <summary>Names of the authorization policies used by the admin area.</summary>
public static class AdminPolicies
{
    /// <summary>Signed-in user who is an Admin, or whose role has at least one admin permission.</summary>
    public const string Access = "AdminAccess";

    /// <summary>Prefix of dynamic per-permission policies, e.g. "perm:users.view".</summary>
    public const string PermissionPrefix = "perm:";
}
