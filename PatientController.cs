using Asp.Versioning;
using HospitalManagement.Data;
using HospitalManagement.Model;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel;

namespace HospitalManagement.Controllers.V2
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Tags("Hospital Management V2 APIs")]
    public class PatientController : ControllerBase
    {
        private AppDbContext context;

        public PatientController(AppDbContext context)
        {
            this.context = context;
        }
   

        [HttpGet]
        [SwaggerOperation(
            Summary = "Get All Patients",
            Description = "Returns all patient records from the database."
        )]
        public IActionResult GetAll()
        {
            return Ok(context.Patients.ToList());
        }

     

       [SwaggerOperation(Summary = "Search by gender",Description = "It will returns all the patients with specified gender")]
       [HttpGet("Search/gender")]
            public IActionResult SearchByGender(string gender)
            {
                var p = context.Patients.Where(e => e.Gender.ToLower() == gender.ToLower()).ToList();
                if (!p.Any())
                {
                    return NotFound("No Patients Found");
                }
                 return Ok(p);
            }

            [SwaggerOperation(Summary = "Search by Address", Description = "It will returns all the patients by Address")]
            [HttpGet("Search/address")]
            public IActionResult SearchByAddress(string address)
            {
                var p = context.Patients.Where(e => e.Address.ToLower() == address.ToLower()).ToList();
                if (!p.Any())
                {
                    return NotFound("No Patients Found");
                }
                return Ok(p);
            }

            [SwaggerOperation(Summary = "Pagination",Description = "It will return records according to the pagination")]
            [HttpGet("Pagination")]
            public IActionResult Pagination(int pageNo=1,int pageSize=5)
            {
               var c = context.Patients.OrderBy(p => p.PatientId).Skip((pageNo - 1) * pageSize).Take(pageSize).ToList();
                return Ok(c);
            }

    }
}
