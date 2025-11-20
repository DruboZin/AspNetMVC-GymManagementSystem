using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace GMS.Models.View
{
    public class MemberViewModel
    {
        public int MemberId { get; set; }

        
        [Required, StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [StringLength(1)]
        [Display(Name = "Gender")]
        public string Gender { get; set; }

        [Phone]
        public string Phone { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [StringLength(200)]
        public string Address { get; set; }
        public HttpPostedFileBase ImageFile { get; set; }

        public string ImagePath { get; set; }

      
        [StringLength(100)]
        [Display(Name = "Emergency Contact Name")]
        public string EmergencyContactName { get; set; }

        [Phone]
        [Display(Name = "Emergency Contact Phone")]
        public string EmergencyContactPhone { get; set; }

        
        [DataType(DataType.Date)]
        [Display(Name = "Join Date")]
        public DateTime JoinDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Membership Expiry Date")]
        public DateTime MembershipExpiryDate { get; set; }

        public bool IsActive { get; set; } = true;

        [Display(Name = "Branch")]
        public int GymBranchId { get; set; }

        [StringLength(100)]
        [Display(Name = "Blood Group")]
        public string BloodGroup { get; set; }

        
        [Display(Name = "Membership Plans")]
        public List<int> SelectedMembershipPlanIds { get; set; } = new List<int>();

       
        public IEnumerable<SelectListItem> GymBranches { get; set; } = new List<SelectListItem>();
        public IEnumerable<SelectListItem> MembershipPlans { get; set; } = new List<SelectListItem>();
    }

}