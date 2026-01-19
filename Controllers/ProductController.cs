using EfcoreDto.Dtos;

using EfcoreDto.Services;
using Microsoft.AspNetCore.Mvc;

namespace EfcoreDto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController:ControllerBase

    {
        private readonly IstudentService _studentservices;
        public ProductController(IstudentService studentservices)
        {
            _studentservices = studentservices;
        }
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(_studentservices.GetAllStudents());
        }
        [HttpPost]
        public IActionResult AddProduct(ProductDto dto)
        {
            _studentservices.AddStudent(dto);
            return Ok("Product added successfully");
        }
    }
}
