using GreenLeafServiceHelper.EntityModels;
using GreenLeafServiceHelper.Repository;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

namespace GreenLeafServiceHelper.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublichController : ControllerBase
    {
        private readonly IBus _busService;
        private readonly IRepository<Campus> campusRepository;

        public PublichController(IBus busService, IRepository<Campus> campusRepository)
        {
            _busService = busService;
            this.campusRepository = campusRepository;
        }
        [HttpPost]
        public async Task<string> Get(long id)
        {
            if (id > 0)
            {
                Campus campus = await campusRepository.GetAsync(id);
                Uri uri = new Uri("rabbitmq://localhost/campusQueue");
                var endPoint = await _busService.GetSendEndpoint(uri);
                await endPoint.Send(campus);
                return "true";
            }
            return "false";
        }

    }
}
