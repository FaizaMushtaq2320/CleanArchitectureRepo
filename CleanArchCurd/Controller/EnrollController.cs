using Application.Interface;
using Application.Services;
using Domain.Dtos;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controller
{
    [ApiController]
    [Route("api/controller")]
    public class EnrollController : ControllerBase
    {
        IEnrollCourseInterface _service;
        public EnrollController(IEnrollCourseInterface service)
        {
            _service = service;
        }

        [HttpPost("Add")]
        public async Task<bool> Add(EnrollDtos enrollDtos)
        {

            await _service.Add(enrollDtos);
            return true;
        }
        [HttpGet("Get")]
        public async Task<List<CourseDtos>> Get(int Id)
        {

            var resp = await _service.Get(Id);
            return resp;
        }
        [HttpPost("Delete")]
        public async Task<bool> Delete(int Id)
        {

            await _service.Delete(Id);
            return true;
        }
        [HttpPut("Update")]
        public async Task<bool> Update(int Id)
        {

            await _service.Update(Id);
            return true;
        }
    }
}
