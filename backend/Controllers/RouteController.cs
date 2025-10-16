using Microsoft.AspNetCore.Mvc;
using ShortRouteApi.Models;
using ShortRouteApi.Services;

namespace ShortRouteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RouteController : ControllerBase
    {
        private readonly IRouteService _routeService;
        private readonly ILogger<RouteController> _logger;

        public RouteController(IRouteService routeService, ILogger<RouteController> logger)
        {
            _routeService = routeService;
            _logger = logger;
        }

        [HttpGet("nodes")]
        public ActionResult<List<string>> GetNodes()
        {
            try
            {
                var nodes = _routeService.GetAllNodes();
                return Ok(nodes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting nodes");
                return StatusCode(500, "An error occurred while retrieving nodes.");
            }
        }

        [HttpGet]
        public ActionResult<RouteResponse> GetShortestRoute([FromQuery] string start, [FromQuery] string end)
        {
            try 
            {
                if (string.IsNullOrEmpty(start) || string.IsNullOrEmpty(end))
                {
                    return BadRequest(new RouteResponse
                    {
                        ShortestPath = new List<string>(),
                        TotalDistance = -1,
                        Message = "Start and End nodes are required"
                    });
                }

                var result = _routeService.FindShortestPath(start.ToUpper(), end.ToUpper());

                if (result.TotalDistance == -1)
                {
                    return NotFound(result);
                }

                return Ok(result);

            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error calculating route");
                return StatusCode(500, new RouteResponse
                {
                    Message = "An error occurred while calculating the route."
                });
            }
           
        }
    }
}