using App.Domain.Models.Base;

namespace App.Domain.Models.Developers
{
    public class Developer : BaseEntity
    {
        public string? NameEn { get; set; }
        public string? NameAr { get; set; }
        public string? DescriptionEn { get; set; }
        public string? DescriptionAr { get; set; }
        public string? LogoUrl { get; set; }
    }
}
