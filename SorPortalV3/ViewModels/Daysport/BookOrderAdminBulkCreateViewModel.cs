using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SorPortalV3.ViewModels.Daysport
{
    // รายการย่อย 1 แถว
    public class BookOrderAdminBulkItemViewModel
    {
        public int? FieldId { get; set; }
        public int? DateId { get; set; }
        public int? SlotimeId { get; set; }
        public int? SportId { get; set; }

        public string? AffId { get; set; }
        public string? UserId { get; set; }

        public bool Status { get; set; } = true;
        public int StatusOder { get; set; } = 0;
        public DateTime? OrderTimeLocal { get; set; } = DateTime.Now;

        public bool OderVisible { get; set; } = true;
    }

    // ViewModel หลักของหน้า BulkCreate
    public class BookOrderAdminBulkCreateViewModel
    {
        public List<BookOrderAdminBulkItemViewModel> Items { get; set; }
            = new List<BookOrderAdminBulkItemViewModel>();

        // dropdown ร่วมกันทุกแถว
        public List<SelectListItem> FieldOptions { get; set; } = new();
        public List<SelectListItem> DateOptions { get; set; } = new();
        public List<SelectListItem> SlotimeOptions { get; set; } = new();
        public List<SelectListItem> SportOptions { get; set; } = new();
    }
}
