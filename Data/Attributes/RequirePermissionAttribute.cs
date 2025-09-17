using System;
using Suntravel.Data.Models.Users;
namespace Suntravel.Data.Attributes
{
    [AttributeUsage(AttributeTargets.Class,AllowMultiple = true)]
    public class RequirePermissionAttribute : Attribute
    {

        public string PermissionName { get; }    
        public string Resource { get; }          
        public PermissionType Type { get; }      
        public string? Description { get; set; } 

        public RequirePermissionAttribute(string permissionName, string resource, PermissionType type)
        {
            PermissionName = permissionName;
            Resource = resource;
            Type = type;
        }
    }
}