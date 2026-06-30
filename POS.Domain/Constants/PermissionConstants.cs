namespace POS.Domain.Constants;

public static class PermissionConstants
{
    public const string Dashboard_View = "Dashboard.View";

    public const string Products_View = "Products.View";
    public const string Products_Create = "Products.Create";
    public const string Products_Edit = "Products.Edit";
    public const string Products_Delete = "Products.Delete";

    public const string Categories_View = "Categories.View";
    public const string Categories_Create = "Categories.Create";
    public const string Categories_Edit = "Categories.Edit";
    public const string Categories_Delete = "Categories.Delete";

    public const string Inventory_View = "Inventory.View";
    public const string Inventory_Adjust = "Inventory.Adjust";
    public const string Inventory_Transfer = "Inventory.Transfer";

    public const string Sales_View = "Sales.View";
    public const string Sales_Create = "Sales.Create";
    public const string Sales_Edit = "Sales.Edit";
    public const string Sales_Cancel = "Sales.Cancel";
    public const string Sales_Return = "Sales.Return";
    public const string Sales_Discount = "Sales.Discount";

    public const string Tables_View = "Tables.View";
    public const string Tables_Edit = "Tables.Edit";

    public const string Customers_View = "Customers.View";
    public const string Customers_Create = "Customers.Create";
    public const string Customers_Edit = "Customers.Edit";

    public const string Users_View = "Users.View";
    public const string Users_Create = "Users.Create";
    public const string Users_Edit = "Users.Edit";
    public const string Users_Delete = "Users.Delete";

    public const string Roles_View = "Roles.View";
    public const string Roles_Create = "Roles.Create";
    public const string Roles_Edit = "Roles.Edit";
    public const string Roles_Delete = "Roles.Delete";

    public const string Permissions_View = "Permissions.View";
    public const string Permissions_Create = "Permissions.Create";
    public const string Permissions_Edit = "Permissions.Edit";
    public const string Permissions_Delete = "Permissions.Delete";

    public const string Reports_View = "Reports.View";
    public const string Reports_Export = "Reports.Export";

    public const string Settings_View = "Settings.View";
    public const string Settings_Edit = "Settings.Edit";

    public const string Audit_View = "Audit.View";

    public const string CashClosure_View = "CashClosure.View";
    public const string CashClosure_Create = "CashClosure.Create";

    public const string System_Backup = "System.Backup";
    public const string System_Restore = "System.Restore";
    public const string System_Update = "System.Update";

    public static IEnumerable<string> GetAll()
    {
        return typeof(PermissionConstants)
            .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.FlattenHierarchy)
            .Where(f => f.IsLiteral && !f.IsInitOnly && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!);
    }
}
