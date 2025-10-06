using System.Collections.Generic;
using System.Threading.Tasks;
using Navistar.Model.Response.Warranty;

namespace Navistar.Repository.Carga.ScheduleTask
{
    public interface IScheduleTaskRepository
    {
        Task executeExtractInvoices();
        Task executeExtractClaims();
        Task executeAutomaticReconciliation();
        Task executeNotification();
        Task<IEnumerable<NotificationMailDto>> executeExtractNotification();
        Task executeCloseNotification(int ID);
    }
}
