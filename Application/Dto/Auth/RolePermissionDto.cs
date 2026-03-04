using System.ComponentModel.DataAnnotations;

namespace SwimGo.Application.Dto
{
    public class RolePermissionDto : EntityDto
    {
        public long PermissionId { get; set; }

        public string PermissionName { get; set; }
    }
}
