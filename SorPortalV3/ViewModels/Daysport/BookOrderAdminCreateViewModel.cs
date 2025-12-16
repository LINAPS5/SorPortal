using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SorPortalV3.ViewModels.Daysport
{
    public class BookOrderAdminCreateViewModel
    {
        // ===== ส่วนที่ "ต้องเลือก" =====
        [Required(ErrorMessage = "กรุณาเลือกสนามกีฬา")]
        public int? FieldId { get; set; }

        [Required(ErrorMessage = "กรุณาเลือกวันที่")]
        public int? DateId { get; set; }

        [Required(ErrorMessage = "กรุณาเลือกช่วงเวลา")]
        public int? SlotimeId { get; set; }

        [Required(ErrorMessage = "กรุณาเลือกชนิดกีฬา")]
        public int? SportId { get; set; }

        // ===== ส่วนที่ "ไม่บังคับ" =====
        public string? AffId { get; set; }      // เว้นว่างได้
        public string? UserId { get; set; }     // เว้นว่างได้

        public bool Status { get; set; } = true;
        public int StatusOder { get; set; } = 0;   // 0=ว่าง,1=pending,2=confirm

        // เวลาแบบ local ที่กรอกในฟอร์ม (เว้นว่างได้)
        public DateTime? OrderTimeLocal { get; set; }

        // ===== dropdown options =====
        public IEnumerable<SelectListItem> FieldOptions { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> DateOptions { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> SlotimeOptions { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> SportOptions { get; set; } = new List<SelectListItem>();
    }
}
