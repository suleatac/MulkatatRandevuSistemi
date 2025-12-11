using App.Repository;
using App.Repository.AppointmentItems;
using App.Repository.UserItems;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace App.UI.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "Id", "Name");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(User loginUser)
        {
            // 1. Kullanıcıyı veritabanında kullanıcı adına göre ara.
            var userInDb = await _context.Users.FirstOrDefaultAsync(u => u.Username == loginUser.Username);

            // 2. Kullanıcı var mı ve şifre doğru mu kontrol et.
            // DİKKAT: Bu basit bir şifre karşılaştırmasıdır. Gerçek uygulamalarda
            // şifreler her zaman "hash"lenerek saklanmalı ve karşılaştırılmalıdır.
            if (userInDb != null && userInDb.Password == loginUser.Password)
            {
                // 3. Bilgiler doğruysa, kullanıcının ID'sini oturuma kaydet.
                HttpContext.Session.SetInt32("UserId", userInDb.Id);

                // 4. Kullanıcıyı ana sayfaya veya bir "dashboard" sayfasına yönlendir.
                return RedirectToAction("Index", "Appointments");
            }
            else
            {
                // 5. Bilgiler yanlışsa, ekranda gösterilmek üzere bir hata mesajı ekle.
                ModelState.AddModelError(string.Empty, "Geçersiz kullanıcı adı veya şifre.");

                // 6. Hata mesajıyla birlikte giriş sayfasını tekrar göster.
                return View();
            }
        }
    }
}
