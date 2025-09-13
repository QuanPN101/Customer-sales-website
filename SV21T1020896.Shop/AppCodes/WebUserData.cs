using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SV21T1020896.Shop
{
    public class WebUserData
    {
        public string UserId { get; set; } = ""; //CustomerID
        public string UserName { get; set; } = ""; //Email
        public string DisplayName { get; set; } = ""; //Customername
        public string ContactName { get; set; } = "";
        public string Province { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Photo { get; set; } = "";
       
        public List<string>? Roles { get; set; }

        /// <summary>
        /// Danh sách các claim
        /// </summary>
        private List<Claim> Claims
        {
            get
            {
                List<Claim> claims = new List<Claim>()
                {
                    new Claim(nameof(UserId), UserId),
                    new Claim(nameof(UserName), UserName),
                    new Claim(nameof(DisplayName), DisplayName),
                    new Claim(nameof(ContactName), ContactName),
                    new Claim(nameof(Province), Province),
                    new Claim(nameof(Address), Address),
                    new Claim(nameof(Phone), Phone),
                    new Claim(nameof(Photo), Photo)
                };
                if (Roles != null)
                {
                    foreach (var role in Roles)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role));
                    }
                }
                return claims;
            }
        }
        /// <summary>
        /// Tạo ClaimsPricipal dựa trên thông tin của người dùng 
        /// </summary>
        /// <returns></returns>
        public ClaimsPrincipal CreatePrincipal()
        {
            var identity = new ClaimsIdentity(Claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            return principal;
        }
    }
}
