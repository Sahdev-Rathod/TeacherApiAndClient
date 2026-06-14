using CategoryAPI2.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CategoryAPI2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryDbContext _context;

        public CategoryController(CategoryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetALL()
        {
            var Categories =  _context.Categories.ToList();

            return Ok(Categories);
        }

        [HttpGet("{id}")]
        public IActionResult GetALLCateCatById(int id)
        {
            if(id > 0)
            {
              var result = _context.Categories.Find(id);

                if(result == null)
                {
                    return NotFound();
                }

                return Ok(result);
            }
            return BadRequest("Id is Not Valid");
        }

        [HttpPost]

        public IActionResult InsertCategory(Category category)
        {
            if(category != null)
            {
                if (ModelState.IsValid)
                {
                    var data = _context.Categories.Add(category);
                    _context.SaveChanges();

                    return Created("GetALLCateCatById", category);

                }
                return BadRequest();
                
            }

            return BadRequest();
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCategory(int id , Category category)
        {
            if (id != category.Id)
            {
                return BadRequest("Id mismatch.");
            }

            if (!_context.Categories.Any(x => x.Id == id))
            {
                return NotFound("Category not found.");
            }

            _context.Entry(category).State = EntityState.Modified;
            _context.SaveChanges();

            return Ok("Updated Successfully");
        }

        [HttpDelete("{id}")]

        public IActionResult DeleteCategory(int id)
        {
            var catId = _context.Categories.Find(id);

            if(catId != null)
            {
                if (ModelState.IsValid)
                {
                    var deleted = _context.Categories.Remove(catId);

                    _context.SaveChanges();

                    return Ok(deleted);
                }
                return BadRequest();
               
            }

            return BadRequest();
        }
    }
}
