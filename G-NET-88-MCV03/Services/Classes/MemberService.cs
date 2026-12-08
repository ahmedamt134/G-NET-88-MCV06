//using AutoMapper;
//using GymManagement.Services.Interfaces;
//using GymManagement.ViewModels.Members;

//{
//    public class MemberService : IMemberService
//{

//private readonly IMemberRepository _memberRepository;
//private readonly IMapper _mapper;
//private readonly IMembershipRepository _membershipRepository;
//private readonly IAttachmentService _attachmentService;

//public MemberService(IMemberRepository memberRepository, IMapper mapper, IMembershipRepository membershipRepository, IAttachmentService attachmentService)
//{
//    _memberRepository = memberRepository;
//    _mapper = mapper;
//    _membershipRepository = membershipRepository;
//    _attachmentService = attachmentService;
//}

//private const string PhotosFolder = "MembersPictures";

//public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
//{
//    var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);

//    if (!IsOldEnough)
//        return false;

//    if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
//        return false;

//    if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
//        return false;

//    await using var photoStream = model.PhotoFile.OpenReadStream();

//    var photo = await _attachmentService.UploadAsync(photoStream, model.PhotoFile.FileName, PhotosFolder, ct);

//    if (string.IsNullOrEmpty(photo))
//        return false;

//    var member = _mapper.Map<Entities.Member>(model);
//    member.Photo = photo;

//    var result = await _memberRepository.AddAsync(member, ct) > 0;

//    return result;
//}

//    public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
//    {
//        var members = await _memberRepository.GetAllAsync(ct);

//        var viewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);

//        return viewModels;
//    }

//    public Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
//    {
//        var now = DateTime.UtcNow;

//        var member = await _memberRepository.GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);

//        if (member is null) return null;

//        var viewModel = _mapper.Map<MemberDetailsViewModel>(member);

//        var membership = member.MemberSubscriptions.FirstOrDefault();

//        if (membership is not null)
//            viewModel.MembershipStatus = membership.Status;

//        return viewModel;
//    }
//    public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
//    {
//        var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now).AddYears(-16);

//        if (!IsOldEnough)
//            return false;

//        if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
//            return false;

//        if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
//            return false;
//    }

//public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
//{
//    var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);

//    if (member is null) return false;

//    var now = DateTime.Now;

//    if (await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
//        return false;

//    var result = await _memberRepository.DeleteAsync(member, ct) > 0;

//    if (result && member.Photo is not null)
//    {
//        _attachmentService.Delete(member.Photo, PhotosFolder);
//    }

//    return result;
//}


//    }
//}

