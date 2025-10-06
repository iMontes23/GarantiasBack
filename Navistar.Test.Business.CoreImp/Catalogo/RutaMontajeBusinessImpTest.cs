using AutoMapper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Navistar.Business.CoreImp;
using Navistar.DAO.Core;
using System;
using System.Threading.Tasks;

namespace Navistar.Test.Business.CoreImp.Catalogo
{
 
    [TestClass]
    public class RutaMontajeBusinessImpTest
    {

        [TestMethod]
        public void ObtenerCategoriaPorId()
        {
            /**
            // Preparación
            var rutaID = new RutaMontajeResponse();
            var mockDao = new Mock<IRutaMontajeRepository>();

            var mockMapper = new Mock<IMapper>();
            mockMapper.Setup(x => x.Map<RutaMontaje, RutaMontajeResponse>(It.IsAny<RutaMontaje>()))
                .Returns(rutaID);

            var mockMsjDao = new Mock<IMensajeDAO>();
            var mensajeBD = new MensajeBD();

            var msjBusiness = new MensajeBusinessImp(mockMsjDao.Object, mensajeBD);

            var business = new RutaMontajeBusinessImp(mockDao.Object, msjBusiness, mockMapper.Object);

            Exception expectedException = null;
            Int32 idRutaExistente = 1;

            Task<RutaMontajeResponse> ruta = null;
            // Prueba
            try
            {
                ruta = business.Get(idRutaExistente);
            } catch (Exception e)
            {
                expectedException = e;
            }

            // Verificación 
            Assert.IsTrue(ruta != null);
            **/
        }

    }
}
