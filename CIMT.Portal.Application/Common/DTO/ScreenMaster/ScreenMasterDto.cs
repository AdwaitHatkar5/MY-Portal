namespace CIMT.Portal.Application.Common.DTO.ScreenMaster
{
    public class ScreenMasterDto
    {
        public int Id { get; set; }
        public int? ScreenId { get; set; }
        public string? ScreenName { get; set; }
        public bool? IsView { get; set; }
        public bool? IsEdit { get; set; }
        public bool? IsDelete { get; set; }
        public bool? IsCreate { get; set; }
        public int? RoleId { get; set; }
        public string? ScreenCode { get; set; }

    }
}