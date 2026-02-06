using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using HospitalWayfinding.Services;
using System.Text.Json;

namespace HospitalWayfinding.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly MapService _mapService;

        public string MapDataJson { get; private set; } = "[]";

        public IndexModel(ILogger<IndexModel> logger, MapService mapService)
        {
            _logger = logger;
            _mapService = mapService;
        }

        public void OnGet()
        {
            var data = _mapService.GetMapData();
            MapDataJson = JsonSerializer.Serialize(data.Nodes, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        }
    }
}
