using Autopujcovna.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Autopujcovna.Controllers
{
    [ApiController]
    [Route("api/branches")]
    public class BranchesController :  ControllerBase
    {
        private static readonly List<Branch> _branch = new List<Branch>
        {
            new Branch {Id = 1, Name = "Kamil", Adress = "Javornice 350"},
            new Branch {Id = 2, Name = "Emil", Adress = "Javornice 450"}
        };
        public ActionResult<List<Branch>> GetAll()
        {
            return Ok(_branch);
        }

        [HttpGet("{id}")]
        public ActionResult<Branch> GetById(int id)
        {
            foreach (var a in _branch)
            {
                if (a.Id == id)
                {
                    return Ok(a);
                }
            }
            return NotFound();
        }

    }
}
