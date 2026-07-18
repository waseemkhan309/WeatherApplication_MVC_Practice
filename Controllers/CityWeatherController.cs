using Microsoft.AspNetCore.Mvc;
using WeatherApplication_MVC_Practice.Models;

namespace WeatherApplication_MVC_Practice.Controllers
{
    public class CityWeatherController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {
            var cityDetails = new List<CityDetail>
            {
                new CityDetail { CityUniqueCode = "NYC", CityName = "New York", WeatherTemperature = 33, CityDateTime = DateTime.Now },
                new CityDetail { CityUniqueCode = "LDN", CityName = "London", WeatherTemperature = 60, CityDateTime = DateTime.Now },
                new CityDetail { CityUniqueCode = "TKY", CityName = "Tokyo", WeatherTemperature = 88, CityDateTime = DateTime.Now }
            };
            return View(cityDetails);
        }

        [Route("/MoreWeatherDetails/{cityUniqueCode}")]
        public IActionResult MoreWeatherDetails(string cityUniqueCode)
        {
            var cityDetails = new List<CityDetail>
            {
                new CityDetail { CityUniqueCode = "NYC", CityName = "New York", WeatherTemperature = 33, CityDateTime = DateTime.Now },
                new CityDetail { CityUniqueCode = "LDN", CityName = "London", WeatherTemperature = 60, CityDateTime = DateTime.Now },
                new CityDetail { CityUniqueCode = "TKY", CityName = "Tokyo", WeatherTemperature = 88, CityDateTime = DateTime.Now }
            };

            var city = cityDetails.FirstOrDefault(c => c.CityUniqueCode == cityUniqueCode);
            if (city == null)
            {
                return NotFound();
            }

            return View(city);
        }
    }
}