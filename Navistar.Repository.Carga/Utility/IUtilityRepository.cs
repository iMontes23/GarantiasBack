using Navistar.Model.Response;
using System.Threading.Tasks;

namespace Navistar.Repository.Carga.Utility
{
    public interface IUtilityRepository
    {
        Task<ExecutionResponse> getWeekDays(int ID);
    }
}
