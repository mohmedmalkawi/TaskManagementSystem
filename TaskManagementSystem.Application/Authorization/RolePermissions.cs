using TaskManagmentSystem.Domain.Enums;

namespace TaskManagmentSystem.Application.Authorization
{
    public static class RolePermissions
    {
        public static readonly Dictionary<UserRole, List<string>> PermissionsByRole;

        static RolePermissions()
        {
            PermissionsByRole = new Dictionary<UserRole, List<string>>()
            {
                [UserRole.Admin] = new()
                {
                     Permissions.User_ViewPage,
                     Permissions.User_View,
                     Permissions.User_Create,
                     Permissions.User_Update,
                     Permissions.User_Delete,
                     Permissions.TaskItem_ViewPage,
                     Permissions.TaskItem_View,
                     Permissions.TaskItem_Create,
                     Permissions.TaskItem_Update,
                     Permissions.TaskItem_UpdateStatus,
                     Permissions.TaskItem_Delete
                },
                [UserRole.User] = new()
                {
                     Permissions.User_View,
                     Permissions.TaskItem_View,
                     Permissions.TaskItem_UpdateStatus,
                }
            };
        }
    }
}
