using System.Security.Claims;

namespace SV21T1020896.Shop
{
    /// <summary>
    /// tao them 1 phuong thuc mo rong cho principal de lay thong tin cua
    /// nguoi dung dua tren cookie
    /// </summary>
    public static class WebUserExtensions
    {
        public static WebUserData? GetUserData(this ClaimsPrincipal principal)
        {
            try
            {
                if (principal == null || principal.Identity == null || !principal.Identity.IsAuthenticated)
                {
                    return null;
                }

                var userData = new WebUserData();

                userData.UserId = principal.FindFirstValue(nameof(userData.UserId)) ?? "";
                userData.UserName = principal.FindFirstValue(nameof(userData.UserName)) ?? "";
                userData.DisplayName = principal.FindFirstValue(nameof(userData.DisplayName)) ?? "";
                userData.ContactName = principal.FindFirstValue(nameof(userData.ContactName)) ?? "";
                userData.Province = principal.FindFirstValue(nameof(userData.Province)) ?? "";
                userData.Address = principal.FindFirstValue(nameof(userData.Address)) ?? "";
                userData.Phone = principal.FindFirstValue(nameof(userData.Phone)) ?? "";
                userData.Photo = principal.FindFirstValue(nameof(userData.Photo)) ?? "";

                userData.Roles = new List<string>();
                foreach (var item in principal.FindAll(ClaimTypes.Role))
                {
                    userData.Roles.Add(item.Value);
                }

                return userData;
            }
            catch
            {
                return null;
            }
        }
    }
}
