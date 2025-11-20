using GMS.Models;
using GMS.Models.View;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using PagedList;

namespace GMS.Controllers
{
    public class MemberController : Controller
    {
        ApplicationDbContext db = new ApplicationDbContext();
        
        public ActionResult Index(string searchString, int? page)
        {
            var members = db.Members
                .Include(m => m.GymBranch)
                .Include(m => m.MemberPlans.Select(mp => mp.MembershipPlan));

            if (!string.IsNullOrEmpty(searchString))
            {
                members = members.Where(m => m.FullName.Contains(searchString));
            }

            int pageSize = 5;
            int pageNumber = (page ?? 1); 

            return View(members.OrderBy(m => m.FullName).ToPagedList(pageNumber, pageSize));
        }

       
        public ActionResult Create()
        {
            var model = new MemberViewModel
            {
                GymBranches = db.GymBranches.ToList()
                            .Select(g => new SelectListItem
                            {
                                Value = g.GymBranchId.ToString(),
                                Text = $"{g.BranchName} - ${g.Address}",
                            }).ToList(),

                MembershipPlans = db.MembershipPlans.ToList()
                                .Select(x => new SelectListItem
                                {
                                    Value = x.MembershipPlanId.ToString(),
                                    Text = $"{x.PlanName} - ${x.Price}",
                                }).ToList()
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(MemberViewModel vm, int[] MembershipPlanId)
        {
            if (ModelState.IsValid)
            {
                string imagePath = null;
                if (vm.ImageFile != null && vm.ImageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(vm.ImageFile.FileName);
                    var folderPath = Server.MapPath("~/Uploads/Members/");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    imagePath = Path.Combine("/Uploads/Members/", fileName);
                    var physicalPath = Path.Combine(folderPath, fileName);
                    vm.ImageFile.SaveAs(physicalPath);
                }

                var member = new Member
                {
                    FullName = vm.FullName,
                    DateOfBirth = vm.DateOfBirth,
                    Gender = vm.Gender,
                    Phone = vm.Phone,
                    Email = vm.Email,
                    Address = vm.Address,
                    ImagePath = imagePath,
                    EmergencyContactName = vm.EmergencyContactName,
                    EmergencyContactPhone = vm.EmergencyContactPhone,
                    JoinDate = vm.JoinDate,
                    MembershipExpiryDate = vm.MembershipExpiryDate,
                    IsActive = vm.IsActive,
                    GymBranchId = vm.GymBranchId,
                    BloodGroup = vm.BloodGroup
                };

                if (MembershipPlanId != null && MembershipPlanId.Any())
                {
                    foreach (var planId in MembershipPlanId)
                    {
                        var plan = db.MembershipPlans.Find(planId);
                        if (plan != null)
                        {
                            member.MemberPlans.Add(new MemberPlan
                            {
                                MembershipPlanId = planId,
                                StartDate = vm.JoinDate,
                                EndDate = vm.JoinDate.AddMonths(plan.DurationMonths)
                            });
                        }
                    }
                }

                db.Members.Add(member);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            vm.GymBranches = db.GymBranches.Select(g => new SelectListItem
            {
                Value = g.GymBranchId.ToString(),
                Text = g.BranchName
            }).ToList();

            vm.MembershipPlans = db.MembershipPlans.Select(p => new SelectListItem
            {
                Value = p.MembershipPlanId.ToString(),
                Text = p.PlanName
            }).ToList();

            return View(vm);
        }

        public ActionResult AddOrderItemRow()
        {
            ViewBag.Items = db.MembershipPlans
                
                .ToList()
                .Select(x => new SelectListItem
                {
                    Value = x.MembershipPlanId.ToString(),
                    Text = $"{x.PlanName} - ${x.Price}",
                    
                })
                .ToList();

            

            return PartialView("_OrderItemRow");
        }
        public ActionResult Edit(int id)
        {
            var member = db.Members.Include("MemberPlans").FirstOrDefault(m => m.MemberId == id);
            if (member == null)
            {
                return HttpNotFound();
            }

            var vm = new MemberViewModel
            {
                MemberId = member.MemberId,
                FullName = member.FullName,
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender,
                Phone = member.Phone,
                Email = member.Email,
                Address = member.Address,
                ImagePath = member.ImagePath,
                EmergencyContactName = member.EmergencyContactName,
                EmergencyContactPhone = member.EmergencyContactPhone,
                JoinDate = member.JoinDate,
                MembershipExpiryDate = member.MembershipExpiryDate,
                IsActive = member.IsActive,
                GymBranchId = member.GymBranchId,
                BloodGroup = member.BloodGroup,
                SelectedMembershipPlanIds = member.MemberPlans.Select(mp => mp.MembershipPlanId).ToList(),

                GymBranches = db.GymBranches.ToList()
                    .Select(g => new SelectListItem
                    {
                        Value = g.GymBranchId.ToString(),
                        Text = $"{g.BranchName} - ${g.Address}",
                        Selected = g.GymBranchId == member.GymBranchId
                    }).ToList(),

                MembershipPlans = db.MembershipPlans.ToList()
                    .Select(p => new SelectListItem
                    {
                        Value = p.MembershipPlanId.ToString(),
                        Text = $"{p.PlanName} - ${p.Price}",
                        Selected = member.MemberPlans.Any(mp => mp.MembershipPlanId == p.MembershipPlanId)
                    }).ToList()
            };

            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(MemberViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var member = db.Members.Include("MemberPlans").FirstOrDefault(m => m.MemberId == vm.MemberId);
                if (member == null)
                {
                    return HttpNotFound();
                }

               
                if (vm.ImageFile != null && vm.ImageFile.ContentLength > 0)
                {
                    var fileName = Path.GetFileName(vm.ImageFile.FileName);
                    var folderPath = Server.MapPath("~/Uploads/Members/");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var imagePath = Path.Combine("/Uploads/Members/", fileName);
                    var physicalPath = Path.Combine(folderPath, fileName);
                    vm.ImageFile.SaveAs(physicalPath);
                    member.ImagePath = imagePath;
                }

              
                member.FullName = vm.FullName;
                member.DateOfBirth = vm.DateOfBirth;
                member.Gender = vm.Gender;
                member.Phone = vm.Phone;
                member.Email = vm.Email;
                member.Address = vm.Address;
                member.EmergencyContactName = vm.EmergencyContactName;
                member.EmergencyContactPhone = vm.EmergencyContactPhone;
                member.JoinDate = vm.JoinDate;
                member.MembershipExpiryDate = vm.MembershipExpiryDate;
                member.IsActive = vm.IsActive;
                member.GymBranchId = vm.GymBranchId;
                member.BloodGroup = vm.BloodGroup;

               
                var existingPlans = db.MemberPlans.Where(mp => mp.MemberId == member.MemberId).ToList();
                foreach (var plan in existingPlans)
                {
                    db.MemberPlans.Remove(plan);
                }

                if (vm.SelectedMembershipPlanIds != null && vm.SelectedMembershipPlanIds.Any())
                {
                    foreach (var planId in vm.SelectedMembershipPlanIds)
                    {
                        var plan = db.MembershipPlans.Find(planId);
                        if (plan != null)
                        {
                            member.MemberPlans.Add(new MemberPlan
                            {
                                MembershipPlanId = planId,
                                StartDate = vm.JoinDate,
                                EndDate = vm.JoinDate.AddMonths(plan.DurationMonths)
                            });
                        }
                    }
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

          
            vm.GymBranches = db.GymBranches.ToList().Select(g => new SelectListItem
            {
                Value = g.GymBranchId.ToString(),
                Text = $"{g.BranchName} - {g.Address}"
            }).ToList();

            vm.MembershipPlans = db.MembershipPlans.ToList().Select(p => new SelectListItem
            {
                Value = p.MembershipPlanId.ToString(),
                Text = $"{p.PlanName} - ${p.Price}"
            }).ToList();

            return View(vm);
        }

       
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var member = db.Members
                .Include("GymBranch")
                .Include("MemberPlans.MembershipPlan")
                .FirstOrDefault(m => m.MemberId == id);

            if (member == null)
                return HttpNotFound();

            var vm = new MemberViewModel
            {
                MemberId = member.MemberId,
                FullName = member.FullName,
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender,
                Phone = member.Phone,
                Email = member.Email,
                Address = member.Address,
                ImagePath = member.ImagePath,
                EmergencyContactName = member.EmergencyContactName,
                EmergencyContactPhone = member.EmergencyContactPhone,
                JoinDate = member.JoinDate,
                MembershipExpiryDate = member.MembershipExpiryDate,
                IsActive = member.IsActive,
                GymBranchId = member.GymBranchId,
                BloodGroup = member.BloodGroup,
                SelectedMembershipPlanIds = member.MemberPlans.Select(mp => mp.MembershipPlanId).ToList()
            };

            return View(vm);
        }

       
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var member = db.Members.Include("MemberPlans").FirstOrDefault(m => m.MemberId == id);

            if (member == null)
                return HttpNotFound();

            var vm = new MemberViewModel
            {
                MemberId = member.MemberId,
                FullName = member.FullName,
                DateOfBirth = member.DateOfBirth,
                Gender = member.Gender,
                Phone = member.Phone,
                Email = member.Email,
                Address = member.Address,
                ImagePath = member.ImagePath,
                EmergencyContactName = member.EmergencyContactName,
                EmergencyContactPhone = member.EmergencyContactPhone,
                JoinDate = member.JoinDate,
                MembershipExpiryDate = member.MembershipExpiryDate,
                IsActive = member.IsActive,
                GymBranchId = member.GymBranchId,
                BloodGroup = member.BloodGroup,
                GymBranches = db.GymBranches.Select(g => new SelectListItem
                {
                    Value = g.GymBranchId.ToString(),
                    Text = g.BranchName
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var member = db.Members.Include("MemberPlans").FirstOrDefault(m => m.MemberId == id);

            if (member != null)
            {
               
                db.MemberPlans.RemoveRange(member.MemberPlans);

                db.Members.Remove(member);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

    }
}