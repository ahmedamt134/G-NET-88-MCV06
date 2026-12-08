//using GymManagement.ViewModels.Members;
//using Microsoft.AspNetCore.Mvc;

//namespace G-NET-88-MCV04.Controllers
//{
//    public class MemberController : Controller
//{
//    private readonly IMemberService _memberService;

//    public MemberController(IMemberService memberService)
//    {
//        _memberService = memberService;
//    }

//    public async Task<IActionResult> Index(CancellationToken ct)
//    {
//        var members = await _memberService.GetAllMembersAsync(ct);
//        return View(members);
//    }

//    public async Task<IActionResult> Details(int id, CancellationToken ct)
//    {
//        var member = await _memberService.GetMemberDetailsAsync(id, ct);

//        if (member is null)
//        {
//            TempData["ErrorMessage"] = "Member not found";
//            return RedirectToAction(nameof(Index));
//        }

//        return View(member);
//    }

//    public IActionResult Create()
//    {
//        return View();
//    }
//    [HttpPost]
//    [ValidateAntiForgeryToken]
//    public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
//    {
//        if (!ModelState.IsValid) return View(model);
//        var result = await _memberService.CreateMemberAsync(model, ct);

//        if (!result)
//        {
//            ModelState.AddModelError(string.Empty, "A member with this email or phone number exists or is not old Enough");
//            return View(model);
//        }

//        TempData["SuccessMessage"] = "Member Created Successfully.";

//        return RedirectToAction(nameof(Index));

//        [HttpGet]
//        public async Task<IActionResult> Edit(int id, CancellationToken ct)
//        {
//            var member = await _memberService.GetMemberToUpdateAsync(id, ct);

//            if (member is null)
//            {
//                TempData["ErrorMessage"] = "Member not found";
//                return RedirectToAction(nameof(Index));
//            }

//            return View(member);
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel model, CancellationToken ct)
//        {
//            if (!ModelState.IsValid) return View(model);

//            TempData["SuccessMessage"] = "Member Created Successfully.";
//            return RedirectToAction(nameof(Index));
//        }
//        [HttpGet]
//        public async Task<IActionResult> Delete(int id, CancellationToken ct)
//        {
//            var member = await _memberService.GetMemberDetailsAsync(id, ct);

//            if (member is null)
//            {
//                TempData["ErrorMessage"] = "Member not found";
//                return RedirectToAction(nameof(Index));
//            }

//            return View(member);
//        }
//        [HttpPost]
//        [ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
//        {
//            var result = await _memberService.RemoveMemberAsync(id, ct);
//            if (result)
//                TempData["SuccessMessage"] = "Member Deleted Successfully.";
//            else
//                TempData["ErrorMessage"] = "Member Can not be deleted.";

//            return RedirectToAction(nameof(Index));
//        }


//        private readonly IMembershipService _membershipService;

//    public MembershipController(IMembershipService membershipService)
//    {
//        _membershipService = membershipService;
//    }

//    public async Task<IActionResult> Index(CancellationToken ct)
//    {
//        var memberships = await _membershipService.GetAllMembershipsAsync(ct);
//        return View(memberships);
//    }


//[HttpGet]
//public async Task<IActionResult> Picture(int id, CancellationToken ct)
//{
//    var photo = await _memberService.GetMemberPhotoAsync(id, ct);

//    if (string.IsNullOrEmpty(photo)) return NotFound();

//    var file = _attachmentService.GetFile(photo, "MembersPictures");

//    if (file is null) return NotFound();

//    return File(file.Value.Stream, file.Value.ContentType);
//}
//  }

//}

