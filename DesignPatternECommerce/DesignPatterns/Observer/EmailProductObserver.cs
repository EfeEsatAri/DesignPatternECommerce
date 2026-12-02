using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection; // ScopeFactory için ekle
using DesignPatternECommerce.Entities;
using DesignPatternECommerce.Context; // Context namespace'in

namespace DesignPatternECommerce.DesignPatterns.Observer
{
    public class EmailProductObserver : IProductObserver
    {
        private readonly IServiceScopeFactory _scopeFactory;

        // IServiceProvider yerine IServiceScopeFactory enjekte ediyoruz
        public EmailProductObserver(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        public void ProductChanged(Product product, string actionType)
        {
            Task.Run(() => SendEmailToAllUsers(product, actionType));
        }

        private void SendEmailToAllUsers(Product product, string actionType)
        {
            try
            {
                // Artık asla imha edilmeyecek olan _scopeFactory üzerinden yeni bir scope açıyoruz
                using (var scope = _scopeFactory.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                    var userEmails = context.AppUsers.Select(x => x.Email).ToList();

                    if (!userEmails.Any())
                    {
                        Debug.WriteLine("[SMTP INFO] Kayıtlı kullanıcı bulunamadı, mail gönderilmedi.");
                        return;
                    }

                    string senderEmail = "efeesat00@gmail.com";
                    string appPassword = "jaik yaez fjcj fmcl";

                    using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.Credentials = new NetworkCredential(senderEmail, appPassword.Replace(" ", ""));
                        smtp.EnableSsl = true;
                        smtp.UseDefaultCredentials = false;

                        foreach (var receiverEmail in userEmails)
                        {
                            try
                            {
                                var mail = new MailMessage();
                                mail.From = new MailAddress(senderEmail, "🌾 Organik Çiftlik Otomasyonu");
                                mail.To.Add(receiverEmail);
                                mail.Subject = $"📢 [{actionType}] - {product.ProductName}";
                                mail.IsBodyHtml = true;

                                mail.Body = $@"
                                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 10px; overflow: hidden;'>
                                        <div style='background-color: #198754; color: white; padding: 20px; text-align: center;'>
                                            <h2 style='margin: 0;'>🌾 Organik Çiftlik Bildirimi</h2>
                                        </div>
                                        <div style='padding: 20px; background-color: #f9f9f9;'>
                                            <p>Sistemde yeni bir ürün işlemi gerçekleşti: <strong>{actionType}</strong></p>
                                            <ul>
                                                <li><strong>Ürün Adı:</strong> {product.ProductName}</li>
                                                <li><strong>Fiyat:</strong> {product.Price:C2}</li>
                                                <li><strong>Stok:</strong> {product.Stock} {product.Unit}</li>
                                            </ul>
                                        </div>
                                    </div>";

                                smtp.Send(mail);
                                Debug.WriteLine($"[SMTP SUCCESS] E-posta başarıyla {receiverEmail} adresine iletildi!");
                            }
                            catch (Exception mailEx)
                            {
                                Debug.WriteLine($"[SMTP ERROR] {receiverEmail} adresine e-posta gönderilemedi: {mailEx.Message}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[SMTP ERROR] Genel Observer Hatası: {ex.Message}");
            }
        }
    }
}