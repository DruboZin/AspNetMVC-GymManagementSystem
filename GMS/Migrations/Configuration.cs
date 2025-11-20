namespace GMS.Migrations
{
    using GMS.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<GMS.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(GMS.Models.ApplicationDbContext context)
        {
            
            context.GymBranches.AddOrUpdate(
        b => b.BranchName,
        new GymBranch
        {
            BranchName = "Dhaka Central Gym",
            Address = "123 Motijheel, Dhaka, Bangladesh",
            Phone = "+8801712345678"
        },
        new GymBranch
        {
            BranchName = "Gulshan Fitness Center",
            Address = "45 Gulshan Avenue, Dhaka, Bangladesh",
            Phone = "+8801812345678"
        },
        new GymBranch
        {
            BranchName = "Banani Gym Club",
            Address = "67 Banani Road, Dhaka, Bangladesh",
            Phone = "+8801912345678"
        },
        new GymBranch
        {
            BranchName = "Chittagong Fit Gym",
            Address = "89 Agrabad, Chittagong, Bangladesh",
            Phone = "+8801312345678"
        },
        new GymBranch
        {
            BranchName = "Khulna Active Gym",
            Address = "22 Khalishpur, Khulna, Bangladesh",
            Phone = "+8801712345679"
        }
    );

            context.SaveChanges();
            context.MembershipPlans.AddOrUpdate(
        p => p.PlanName, 
        new MembershipPlan
        {
            PlanName = "Monthly Plan",
            Price = 50m,
            DurationMonths = 1
        },
        new MembershipPlan
        {
            PlanName = "Quarterly Plan",
            Price = 140m,
            DurationMonths = 3
        },
        new MembershipPlan
        {
            PlanName = "Half-Yearly Plan",
            Price = 270m,
            DurationMonths = 6
        },
        new MembershipPlan
        {
            PlanName = "Yearly Plan",
            Price = 500m,
            DurationMonths = 12
        }
    );

            context.SaveChanges();
        }
    }
}
