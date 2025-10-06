namespace Navistar.Model.Response.Warranty
{
    public class NotificationUpdateDto
    {
        public int ID { get; set; }
        public int NotificacionID { get; set; }
        public int PeriodicidadID { get; set; }
        public string UserID { get; set; }
        public int cd_Dealer { get; set; }
    }
}
