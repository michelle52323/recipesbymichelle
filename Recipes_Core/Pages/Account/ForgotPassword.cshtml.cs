using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Recipes_Core.Data;
using Recipes_Core.Models;
using Recipes_Core.Models.ViewModels.Account;
using Recipes_Core.Services;
using Recipes_Core.Helpers;
using Recipes_Core.Models.Entities;
using Recipes_Core.Migrations;
using Microsoft.EntityFrameworkCore;
using Recipes_Core.Configuration;
using Microsoft.Extensions.Options;

namespace Recipes_Core.Pages.Account
{

    public class ForgotPasswordRequestAction
    {
        public int? Id { get; set; }
        public Guid? Token { get; set; }
        public string Code { get; set; }
    }
    public class ForgotPasswordModel : BasePageModel
    {

        private readonly EmailService _emailService;

        private readonly OrganizationSettings _organizationSettings;

        public ForgotPasswordModel(AppDbContext context, ThemeService themeService, 
            EmailService emailService, IOptions<OrganizationSettings> organizationSettings) 
            : base(context, themeService)
        {
            _emailService = emailService;
            _organizationSettings = organizationSettings.Value;
        }



        [BindProperty]
        public ForgotPasswordViewModel ForgotPasswordViewModel { get; set; }


        private User? user { get; set; }

        public async Task OnGetAsync()
        {

            await LoadPublicThemeAsync();

            preferredLayout = Request.Cookies["preferredLayout"] ?? "mobile";
        }

        public async Task<IActionResult> OnPostAsync()
        {

            if (!ModelState.IsValid)
            {
                await LoadPublicThemeAsync();
                return Page();
            }

            ForgotPasswordRequestAction fAction = await SaveForgotPasswordRequest();

            if (fAction.Code.Contains("invalid"))
            {
                Message = "No user with email found";
                TempData["Message"] = Message;
                TempData["ReturnPage"] = "not-found";
                return RedirectToPage("/Account/ForgotPassword");
            }

            SendEmail(fAction.Token.ToString());
            

            return RedirectToPage("/Account/ForgotPassword");
        }

        public async Task<ForgotPasswordRequestAction> SaveForgotPasswordRequest()
        {

            user = await GetUserByEmailAsync(ForgotPasswordViewModel.Email.ToLower().Trim());

            if (user == null) {
                return new ForgotPasswordRequestAction { Id = null, Token = null, Code = "invalid email" };
            }
            else
            {
                try
                {
                    ForgotPasswordRequestAction fAction = await CheckExistingForgotPasswordRequest(ForgotPasswordViewModel.Email.ToLower().Trim());

                    if (fAction.Code == "insert")
                    {
                        var resetRequest = new ForgotPasswordRequest
                        {
                            UserId = user.Id,
                            Token = Guid.NewGuid(),
                            Updated = false,
                            ExpiresAt = DateTime.UtcNow.AddHours(24)
                        };

                        // 3. Insert into DB
                        _context.ForgotPasswordRequests.Add(resetRequest);
                        await _context.SaveChangesAsync();

                        fAction.Token = resetRequest.Token;
                    }
                    else if (fAction.Code == "update" && fAction.Id != null)
                    {
                        await UpdateForgotPasswordRequestExpiryAsync(Convert.ToInt32(fAction.Id));
                    }



                    return fAction;
                }
                catch (Exception ex) {
                    Message = "Error sending email";
                    TempData["Message"] = Message;
                    return new ForgotPasswordRequestAction { Id = null, Token = null, Code = "error" };
                }

                
            }

            
        }

        public void SendEmail(string Token)
        {

            try
            {
                string subject = "Reset Your Password – Secure Your Account";
                string OrganizationName = _organizationSettings.OrganizatioName;
                string AdminEmail = _emailService.AdminEmail;
                string passwordResetUrl = _organizationSettings.OrganizationUrl + "/Account/ResetPassword?token=" + Token;

                string body = @"    Hi " + user.FirstName + @", 

                                <br/<br/><br/>We received a request to reset your password for " + OrganizationName + @". Click the link below to reset your password:  

                                <br/<br/><br/>🔗 **Reset Password:** " + passwordResetUrl + @" 

                                <br/<br/><br/>If you did not request this change, you can ignore this email—your password will remain unchanged. For security reasons, this reset link will expire in **24 hours**.  

                                <br/<br/><br/>Need help? Contact our support team at " + AdminEmail + @".  

                                <br/<br/><br/>Thanks,  
                                <br/<br/><br/>" + OrganizationName + @" Team  ";

                string error = _emailService.SendEmail(ForgotPasswordViewModel.Email.Trim(), subject, body);

                if (String.IsNullOrEmpty(error))
                {
                    Message = "Password reset request sent successfully!";
                    TempData["Message"] = Message;
                    TempData["ReturnPage"] = "success";
                }
                else
                {
                    Message = "Error creating forgot password request";
                    TempData["Message"] = Message;
                    TempData["ReturnPage"] = "error";
                    TempData["ErrorMessage"] = error;
                }
                
            }
            catch (Exception ex)
            {
               
            }
            
        }
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return null;

            return await _context.Users
                .Where(u => u.Email == email)
                .FirstOrDefaultAsync();
        }

        public async Task<ForgotPasswordRequestAction> CheckExistingForgotPasswordRequest(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return new ForgotPasswordRequestAction { Id = null, Token = null, Code = "invalid email" };

            var user = await _context.Users
                .Where(u => u.Email.ToLower() == email.ToLower().Trim())
                .FirstOrDefaultAsync();

            if (user == null)
                return new ForgotPasswordRequestAction { Id = null, Token = null, Code = "invalid user" };

            var existingRequest = await _context.ForgotPasswordRequests
                .Where(r => r.UserId == user.Id)
                .OrderByDescending(r => r.Id)
                .FirstOrDefaultAsync();

            if (existingRequest == null) 
                return new ForgotPasswordRequestAction { Id = null, Token = null, Code = "insert" };

            if (existingRequest.Updated)
                return new ForgotPasswordRequestAction { Id = null, Token = null, Code = "insert" };

            var now = DateTime.UtcNow;
            var timeRemaining = existingRequest.ExpiresAt - now;

            if (existingRequest.ExpiresAt < now)
                return new ForgotPasswordRequestAction { Id = null, Token = null, Code = "insert" };

            if (timeRemaining.TotalHours <= 3)
                return new ForgotPasswordRequestAction { Id = existingRequest.Id, Token = existingRequest.Token, Code = "update" };

            // Valid request with >3 hours remaining
            return new ForgotPasswordRequestAction { Id = null, Token = existingRequest.Token, Code = "exists" };
        }

        public async Task UpdateForgotPasswordRequestExpiryAsync(int resetRequestId)
        {
            var request = await _context.ForgotPasswordRequests
                .Where(r => r.Id == resetRequestId)
                .FirstOrDefaultAsync();

            if (request != null)
            {
                request.ExpiresAt = DateTime.UtcNow.AddHours(24);
                await _context.SaveChangesAsync();
            }
        }

    }
}
