namespace Identity.WebApi.Models.ViewModels
{
    public class InternalLoginVM
    {
        public string AccessToken { get; set; }

        public string RefreshToken { get; set; }

        public int ExpiresIn { get; set; }

        public List<ClaimVM> Claims { get; set; }
    }
}
