using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Navistar.Business.Core.Catalog;
using Navistar.Business.Core.Security;
using Navistar.Business.Core.Utility;
using Navistar.Business.Core.Warranty;
using Navistar.Business.CoreImp.Catalog;
using Navistar.Business.CoreImp.ScheduleTask;
using Navistar.Business.CoreImp.Security;
using Navistar.Business.CoreImp.Utility;
using Navistar.Business.CoreImp.Warranty;
using Navistar.DAO.Core;
using Navistar.DAO.CoreImp.Configuracion;
using Navistar.Model.common;
using Navistar.Model.common.Configuracion;
using Navistar.Model.Request;
using Navistar.Model.Request.Configuracion;
using Navistar.Repository.Carga.Catalog;
using Navistar.Repository.Carga.ScheduleTask;
using Navistar.Repository.Carga.Security;
using Navistar.Repository.Carga.Utility;
using Navistar.Repository.Carga.Warranty;
using Navistar.Repository.CargaImp.Catalog;
using Navistar.Repository.CargaImp.ScheduleTask;
using Navistar.Repository.CargaImp.Security;
using Navistar.Repository.CargaImp.Utility;
using Navistar.Repository.CargaImp.Warranty;
using Navistar.Web.API.Providers;

namespace Navistar.Web.API
{
    public static class ServiceRegistration
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
            services.AddAutoMapper(configuration =>
            {
                configuration.CreateMap<MensajeRequest, MensajeAplicacion>();
                configuration.CreateMap<GeneralRequest, General>();
            }, typeof(Startup));

            // DAO
            services.AddScoped<IMensajeDAO, MensajeDAOImp>();

            // Repository
            services.AddScoped<IUserAccessRepository, UserAccessRepository>();
            services.AddScoped<ICatalogRepository, CatalogRepository>();
            services.AddScoped<IClaimRepository, ClaimRepository>();
            services.AddScoped<IUtilityRepository, UtilityRepository>();
            services.AddScoped<IScheduleTaskRepository, ScheduleTaskRepository>();

            // Business
            services.AddScoped<IUserAccessBusiness, UserAccessBusinessImp>();
            services.AddScoped<ICatalogBusiness, CatalogBusinessImp>();
            services.AddScoped<IClaimBusiness, ClaimBusinessImp>();
            services.AddScoped<IUtilityBusiness, UtilityBusinessImp>();
            services.AddHostedService<ScheduleTask>();

            // Singleton
            services.AddScoped<ISecurity, Security>();
        }
    }
}
