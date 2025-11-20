namespace GMS.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class rafi : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.GymBranches",
                c => new
                    {
                        GymBranchId = c.Int(nullable: false, identity: true),
                        BranchName = c.String(nullable: false, maxLength: 150),
                        Address = c.String(maxLength: 200),
                        Phone = c.String(),
                    })
                .PrimaryKey(t => t.GymBranchId);
            
            CreateTable(
                "dbo.Members",
                c => new
                    {
                        MemberId = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 100),
                        DateOfBirth = c.DateTime(nullable: false),
                        Gender = c.String(maxLength: 1),
                        Phone = c.String(),
                        Email = c.String(),
                        Address = c.String(maxLength: 200),
                        ImagePath = c.String(),
                        EmergencyContactName = c.String(maxLength: 100),
                        EmergencyContactPhone = c.String(),
                        JoinDate = c.DateTime(nullable: false),
                        MembershipExpiryDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        GymBranchId = c.Int(nullable: false),
                        BloodGroup = c.String(maxLength: 100),
                    })
                .PrimaryKey(t => t.MemberId)
                .ForeignKey("dbo.GymBranches", t => t.GymBranchId, cascadeDelete: true)
                .Index(t => t.GymBranchId);
            
            CreateTable(
                "dbo.MemberPlans",
                c => new
                    {
                        MemberPlanId = c.Int(nullable: false, identity: true),
                        MemberId = c.Int(nullable: false),
                        MembershipPlanId = c.Int(nullable: false),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.MemberPlanId)
                .ForeignKey("dbo.Members", t => t.MemberId, cascadeDelete: true)
                .ForeignKey("dbo.MembershipPlans", t => t.MembershipPlanId, cascadeDelete: true)
                .Index(t => t.MemberId)
                .Index(t => t.MembershipPlanId);
            
            CreateTable(
                "dbo.MembershipPlans",
                c => new
                    {
                        MembershipPlanId = c.Int(nullable: false, identity: true),
                        PlanName = c.String(nullable: false, maxLength: 100),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DurationMonths = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MembershipPlanId);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.MemberPlans", "MembershipPlanId", "dbo.MembershipPlans");
            DropForeignKey("dbo.MemberPlans", "MemberId", "dbo.Members");
            DropForeignKey("dbo.Members", "GymBranchId", "dbo.GymBranches");
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.MemberPlans", new[] { "MembershipPlanId" });
            DropIndex("dbo.MemberPlans", new[] { "MemberId" });
            DropIndex("dbo.Members", new[] { "GymBranchId" });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.MembershipPlans");
            DropTable("dbo.MemberPlans");
            DropTable("dbo.Members");
            DropTable("dbo.GymBranches");
        }
    }
}
