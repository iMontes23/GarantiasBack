using System;
using System.Collections.Generic;
using System.Text;
using Navistar.Model.Response;
using System.Threading.Tasks;

namespace Navistar.Business.Core.Utility
{
    public interface IUtilityBusiness
    {
        Task<ExecutionResponse> getWeekDays(int ID);
    }
}
