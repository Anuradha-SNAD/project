using Asp.Versioning;
using HospitalManagement.Data;
using HospitalManagement.Model;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.ComponentModel;

namespace HospitalManagement.Controllers.V1
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Tags("Hospital Management V1 APIs")]
    public class PatientController : ControllerBase
    {
        private AppDbContext context;

        public PatientController(AppDbContext context)
        {
            this.context = context;
        }
        [HttpPost]
        [SwaggerOperation(Summary ="Add Patient Details")]
        public IActionResult AddPatient(Patients patients)
        {
            context.Patients.Add(patients);
            context.SaveChanges();
            return Ok("Patient Added Successfully");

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

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Get By Patient Id", Description = "Get Patient Details by id")]
        [SwaggerResponse(200, "Patient Found")]
        [SwaggerResponse(404, "Patient Not Found")]
        public IActionResult GetById(int id)
        {
            var p = context.Patients.Find(id);
            if(p != null)
            {
                return Ok(p);
            }
            return NotFound("Patient Id Not Found");
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Delete Patient",Description = "Delete Patient details by id")]
        public IActionResult Delete(int id)
        {
            var p = context.Patients.Find(id);
            if (p != null)
            {
                context.Patients.Remove(p);
                context.SaveChanges();
                return Ok("Patient Data Deleted Successfully");
            }
            return NotFound("Patient Id Not Found");
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Update Details",Description = "Update All detail of patient by id")]
        public IActionResult Update(int id, Patients p)
        {
            var p1 = context.Patients.Find(id);
            if (p1 != null)
            { 
            p1.PatientName = p.PatientName;
            p1.Age = p.Age;
            p1.Gender = p.Gender;
            p1.Address = p.Address;
            context.SaveChanges();
            return Ok("Patient Details Updated");
            }
            return NotFound("Patient Id Not Found");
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
