using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCampus.Application.Factories;
using SmartCampus.Application.Observers;
using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Enums;
using SmartCampus.Infrastructure.Repositories;
using SmartCampus.Presentation.Models.ViewModels;

namespace SmartCampus.Presentation.Controllers;

[Authorize]
public class AnnouncementController : Controller
{
    private readonly IAnnouncementRepository _announcementRepository;
    private readonly IUserRepository _userRepository;

    public AnnouncementController(
        IAnnouncementRepository announcementRepository,
        IUserRepository userRepository)
    {
        _announcementRepository = announcementRepository;
        _userRepository = userRepository;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var isTeacher = User.IsInRole(Role.Teacher.ToString());
        var currentUser = GetCurrentUser();

        var viewModel = new AnnouncementIndexViewModel
        {
            Announcements = _announcementRepository.GetAll()
                .OrderByDescending(a => a.CreatedDate)
                .ToList(),
            IsTeacher = isTeacher,
            CurrentUserId = currentUser?.Id,
            CurrentUserEmail = currentUser?.Email
        };

        return View(viewModel);
    }

    [HttpGet]
    [Authorize(Roles = nameof(Role.Teacher))]
    public IActionResult Create()
    {
        return View(new CreateAnnouncementViewModel());
    }

    [HttpPost]
    [Authorize(Roles = nameof(Role.Teacher))]
    [ValidateAntiForgeryToken]
    public IActionResult Create(CreateAnnouncementViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var authorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var announcement = AnnouncementFactory.CreateAnnouncement(
            model.AnnouncementType,
            model.Title,
            model.Content,
            authorId,
            model.Date,
            model.Location);

        _announcementRepository.Add(announcement);

        var publisher = new AnnouncementPublisher();
        foreach (var user in _userRepository.GetAll())
        {
            switch (user)
            {
                case Student student:
                    publisher.Attach(new StudentObserver(student));
                    break;
                case Teacher teacher:
                    publisher.Attach(new TeacherObserver(teacher));
                    break;
            }
        }

        publisher.AddAnnouncement(announcement);

        TempData["Success"] = "Duyuru oluşturuldu ve bildirimler gönderildi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = nameof(Role.Teacher))]
    public IActionResult Edit(int id)
    {
        var announcement = _announcementRepository.GetAll()
            .FirstOrDefault(a => a.Id == id);

        if (announcement == null)
        {
            return NotFound();
        }

        var unauthorized = EnsureAnnouncementOwner(announcement);
        if (unauthorized != null)
        {
            return unauthorized;
        }

        var model = new EditAnnouncementViewModel
        {
            Id = announcement.Id,
            Title = announcement.Title,
            Content = announcement.Content
        };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = nameof(Role.Teacher))]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(EditAnnouncementViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var announcement = _announcementRepository.GetAll()
            .FirstOrDefault(a => a.Id == model.Id);

        if (announcement == null)
        {
            return NotFound();
        }

        var unauthorized = EnsureAnnouncementOwner(announcement);
        if (unauthorized != null)
        {
            return unauthorized;
        }

        announcement.Title = model.Title;
        announcement.Content = model.Content;

        _announcementRepository.Update(announcement);

        TempData["Success"] = "Duyuru başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = nameof(Role.Teacher))]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var announcement = _announcementRepository.GetAll()
            .FirstOrDefault(a => a.Id == id);

        if (announcement == null)
        {
            return NotFound();
        }

        var unauthorized = EnsureAnnouncementOwner(announcement);
        if (unauthorized != null)
        {
            return unauthorized;
        }

        _announcementRepository.Delete(id);

        TempData["Success"] = "Duyuru başarıyla silindi.";
        return RedirectToAction(nameof(Index));
    }

    private User? GetCurrentUser()
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        return _userRepository.GetAll()
            .FirstOrDefault(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
    }

    private IActionResult? EnsureAnnouncementOwner(Announcement announcement)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null || announcement.AuthorId != currentUser.Id)
        {
            TempData["Error"] = "Bu duyuru üzerinde işlem yapma yetkiniz yok.";
            return RedirectToAction(nameof(Index));
        }

        return null;
    }
}
