namespace EnterprisePOS.API.Constants
{
    public static class RoleTypes
    {
        // Administrative roles
        public const string ADMIN = "ADMIN";
        public const string TenantOwner = "TenantOwner";
        public const string TenantAdmin = "TenantAdmin";

        // Operational roles
        public const string BranchManager = "BranchManager";
        public const string Cashier = "Cashier";
        public const string InventoryManager = "InventoryManager";
        public const string Accountant = "Accountant";
    }
}
