namespace TaskManagementSystem.API.Attributes
{
    [AttributeUsage(AttributeTargets.Method)]
    public class RequiresPermissionAttribute : Attribute
    {
        public string Permission { get; }
        public RequiresPermissionAttribute(string permission)
        {
            Permission = permission;
        }
    }
}
