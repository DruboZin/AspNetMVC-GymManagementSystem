using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace GMS.Models
{
    public class Member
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
        [ForeignKey("GymBranchId")]
        public virtual GymBranch GymBranch { get; set; }
        [StringLength(100)]
        [Display(Name = "Blood Group")]
        public string BloodGroup { get; set; }
        
        public virtual ICollection<MemberPlan> MemberPlans { get; set; } = new List<MemberPlan>();

    }
    public class MembershipPlan
    {
        public int MembershipPlanId { get; set; }

        [Required, StringLength(100)]
        public string PlanName { get; set; }

        public decimal Price { get; set; }

        public int DurationMonths { get; set; }

       
    }
    public class MemberPlan
    {
        [Key]
        public int MemberPlanId { get; set; }

        
        public int MemberId { get; set; }
        [ForeignKey("MemberId")]
        public virtual Member Member { get; set; }

        public int MembershipPlanId { get; set; }
        [ForeignKey("MembershipPlanId")]
        public virtual MembershipPlan MembershipPlan { get; set; }

        
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

    }
    

public class User
    {
        public int Id { get; set; }

        [UIHint("Gender")] 
        public string Gender { get; set; }
    }


    public class GymBranch
    {
        public int GymBranchId { get; set; }

        [Required, StringLength(150)]
        [Display(Name = "Branch Name")]
        public string BranchName { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        [Phone]
        public string Phone { get; set; }
        public virtual ICollection<Member> Members { get; set; } = new List<Member>();
    }

}