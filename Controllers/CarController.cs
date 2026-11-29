using CarSiteDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace CarSiteDemo.Controllers
{
    [Route("car")]
    [ApiController]
    public class CarController : ControllerBase 
    {
        private static List<Car> _Car = new List<Car>
        {
            new Car
            {
               Id = Guid.NewGuid(),
                MakeName = "Chevrolet",
                ModelName = "Tahoe",
            },
            new Car
            {
               Id = Guid.NewGuid(),
                MakeName = "Chevrolet",
                ModelName = "Suburban",
            },
            new Car
            {
               Id = Guid.NewGuid(),
                MakeName = "Ford",
                ModelName = "Explorer",
            },
            new Car
            {
               Id = Guid.NewGuid(),
                MakeName = "Honda",
                ModelName = "Accord",
            },
        };
        
        [HttpGet("")]
        public IActionResult GetCars()
        {
            var data = _Car.OrderBy(x=>x.MakeName).ToList();
            return Ok(_Car);
        }

        [HttpPost("")]
        public IActionResult CreateCar([FromBody] CreateCarBody body)
        {
            _Car.Add(new Car
            {
                Id= Guid.NewGuid(),
                MakeName = body.MakeName,
                ModelName = body.ModelName,
            });

            return Ok(new {succes = true});
        }


    }
}
