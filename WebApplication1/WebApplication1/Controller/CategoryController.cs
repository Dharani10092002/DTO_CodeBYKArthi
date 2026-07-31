using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Model;


namespace WebApplication1.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ApplicationDbContex _dbContex ;

        public CategoryController(ApplicationDbContex db)
        {
            _dbContex = db;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [HttpGet]
        public ActionResult Get()
        {
            var cat = _dbContex.category.ToList();
            return Ok(cat);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet]
        [Route("Details")]
        public ActionResult Get(int id)
        {
            var cat = _dbContex.category.FirstOrDefault(x => x.Id == id);

            if (cat == null)
            {
                return NotFound("Category Not Found for -" + id);
            }
 
            return Ok(cat);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        [HttpPost]
        public ActionResult Create([FromBody] Catogery cat)
        {
            if(!ModelState.IsValid) //here not need
            {
                return BadRequest(ModelState);
            }
            _dbContex.category.Add(cat);
            _dbContex.SaveChanges();
            return Ok();
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]

        [HttpPut]

        public ActionResult Update([FromBody] Catogery cat)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _dbContex.category.Update(cat);
            _dbContex.SaveChanges();
            return NoContent();
                
        }

        //

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        [HttpDelete]

        public ActionResult Delete(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }
            var cat = _dbContex.category.FirstOrDefault(x => x.Id == id);

            if(cat == null)
            {
                return NotFound();
            }

            _dbContex.category.Remove(cat);
            _dbContex.SaveChanges();
            return NoContent();

        }
    }
}
