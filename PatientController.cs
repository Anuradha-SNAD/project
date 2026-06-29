using Asp.Versioning;
using HospitalManagement.Data;
using HospitalManagement.Model;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel;

namespace HospitalManagement.Controllers.V3
{
    [ApiController]
    [ApiVersion("3.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Tags("Hospital Management V3 APIs")]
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
    
    }
}
