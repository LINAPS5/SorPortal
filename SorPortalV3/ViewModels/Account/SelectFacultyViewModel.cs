using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace SorPortalV3.ViewModel.Account
{
    public class SelectFacultyViewModel
    {
        [Required(ErrorMessage = "กรุณาเลือกคณะ")]
        [Display(Name = "คณะ")]
        public string FacultyId { get; set; } = null!;

        public string? ReturnUrl { get; set; }

        public List<SelectListItem> Faculties { get; set; } = new();
    }
}
