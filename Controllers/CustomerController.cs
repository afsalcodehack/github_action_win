using Microsoft.AspNetCore.Mvc;
using CustomerApi.Models;

namespace CustomerApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private static readonly List<Customer> StaticCustomers = new()
        {
            new Customer
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Phone = "+1-555-0123",
                Address = "123 Main St, New York, NY 10001",
                DateOfBirth = new DateTime(1985, 5, 15),
                IsActive = true
            },
            new Customer
            {
                Id = 2,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                Phone = "+1-555-0456",
                Address = "456 Oak Ave, Los Angeles, CA 90210",
                DateOfBirth = new DateTime(1990, 8, 22),
                IsActive = true
            },
            new Customer
            {
                Id = 3,
                FirstName = "Mike",
                LastName = "Johnson",
                Email = "mike.johnson@example.com",
                Phone = "+1-555-0789",
                Address = "789 Pine Rd, Chicago, IL 60601",
                DateOfBirth = new DateTime(1982, 12, 3),
                IsActive = false
            }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Customer>> GetAllCustomers()
        {
            return Ok(StaticCustomers);
        }

        [HttpGet("{id}")]
        public ActionResult<Customer> GetCustomer(int id)
        {
            var customer = StaticCustomers.FirstOrDefault(c => c.Id == id);
            
            if (customer == null)
            {
                return NotFound($"Customer with ID {id} not found");
            }

            return Ok(customer);
        }

        [HttpGet("active")]
        public ActionResult<IEnumerable<Customer>> GetActiveCustomers()
        {
            var activeCustomers = StaticCustomers.Where(c => c.IsActive).ToList();
            return Ok(activeCustomers);
        }
    }
}