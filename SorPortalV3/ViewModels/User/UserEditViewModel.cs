// โฟลเดอร์: ViewModels/User/UserEditViewModel.cs
namespace SorPortalV3.ViewModels.User
{
    public class UserEditViewModel
    {
        public string? StudentId { get; set; }   // PK
        public string? Email { get; set; }

        public string? FirstName { get; set; }
        public string? Surname { get; set; }

        public string? FacultyId { get; set; }
        public int? RoleId { get; set; }
        public int? PositionId { get; set; }

        // เฉพาะแสดงผล
        public string? FacultyName { get; set; }
        public string? RoleName { get; set; }
        public string? PositionName { get; set; }
    }
}
