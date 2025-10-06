using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using log4net;
using Navistar.Business.Core.Utility;
using Navistar.Model.Response;
using Navistar.Repository.Carga.Utility;
using Navistar.Repository.Carga.Warranty;
using Navistar.Utils.Core;

namespace Navistar.Business.CoreImp.Utility
{
    public class UtilityBusinessImp : IUtilityBusiness
    {
        private readonly IUtilityRepository _utilityRepository;
        private ILog _log;
        private readonly ErrorManager _errorManager;
        public UtilityBusinessImp(IUtilityRepository utilityRepository)
        {
            this._utilityRepository = utilityRepository;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        public async Task<ExecutionResponse> getWeekDays(int ID)
        {
            return await _utilityRepository.getWeekDays(ID);
        }
    }
}
