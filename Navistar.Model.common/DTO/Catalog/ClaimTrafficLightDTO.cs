namespace Navistar.Model.common.DTO.Catalog
{
    public class ClaimTrafficLightDto
    {
        public int ID { get; set; }
        public string Legend {  get; set; }
        public string Color { get; set; }
        public string Description {  get; set; }
        public int StartDay {  get; set; }
        public int EndDay { get; set; }
    }
}
