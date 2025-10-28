using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using githubcicd.Data;
using Microsoft.AspNetCore.Mvc;

namespace githubcicd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Get()
        {
            var employees = _context.Employees.ToList();
            return Ok(employees);
        }
    }
}