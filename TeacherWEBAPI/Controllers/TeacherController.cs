using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TeacherServices.Interfaces;
using TeacherViewModel;

namespace TeacherWEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacherServices? _service;

        public TeacherController(ITeacherServices? service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllTeachers()
        {
            var result = await _service.GetAll();

            return Ok(result);
        }

        [HttpGet("{id}")]

        public async Task<ActionResult> GetTeacherById(int id)
        {
            if(id > 0)
            {
                var result = await _service.GetTeacherById(id);

                return Ok(result);
            }

            return BadRequest();
        }

        [HttpPost]

        public async Task<ActionResult> InsertTeacher(TeacherModel teacher)
        {
            if(teacher != null)
            {
                if (ModelState.IsValid)
                {
                    await _service.InsertTeacher(teacher);
                    return Created("GetTeacherById", teacher);
                }
                return BadRequest();
            }
            return BadRequest();
        }

        [HttpPut]
        public async Task<ActionResult> UpdateTeacher1(TeacherModel teacher)
        {
            if(teacher != null)
            {
                if (ModelState.IsValid)
                {
                    await _service.UpdateTeacher(teacher);
                    return Ok();
                }                
            }
            return BadRequest();
        }

        [HttpDelete]

        public async Task<ActionResult> DeleteTeacher(int id)
        {
            if(id > 0)
            {
                if (ModelState.IsValid)
                {
                    await _service.DeleteTeacherById(id); ;

                    return Ok();
                }
            }
            return BadRequest();
        }
    }
}
