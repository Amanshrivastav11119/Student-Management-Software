using Microsoft.AspNetCore.Mvc;
using visual_softech_your_name_backend.Data;
using visual_softech_your_name_backend.Model;

namespace visual_softech_your_name_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _db;

        public StudentController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var data = _db.Students.ToList();

            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var s = _db.Students.Find(id);

            if (s == null)
                return NotFound();

            return Ok(s);
        }


        [HttpPost]
        public IActionResult Create([FromForm] Student model)
        {
            if (model == null) return BadRequest("Invalid student data.");

            string savedFileName = null;

            if (model.Photo != null && model.Photo.Length > 0)
            {
                if (model.Photo.Length > 2 * 1024) // 2 KB limit
                    return BadRequest("Image size exceeds 2 KB limit.");

                string uploads = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                savedFileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Photo.FileName);
                var fullPath = Path.Combine(uploads, savedFileName);
                using var fs = new FileStream(fullPath, FileMode.Create);
                model.Photo.CopyTo(fs);
            }

            var student = new Student
            {
                Name = model.Name,
                Age = model.Age,
                DateOfBirth = model.DateOfBirth,
                Address = model.Address,
                State = model.State,
                PhoneNumber = model.PhoneNumber,
                Subjects = model.Subjects, 
                Photos = savedFileName
            };

            _db.Students.Add(student);
            _db.SaveChanges();

            return Ok(new { Message = "Student created successfully", Image = savedFileName });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromForm] Student model)
        {
            var s = _db.Students.Find(id);
            if (s == null) return NotFound("Not found");

            if (model.Photo != null && model.Photo.Length > 0)
            {
                if (model.Photo.Length > 2 * 1024)
                    return BadRequest("Image size exceeds 2 KB limit.");

                string uploads = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

             
                if (!string.IsNullOrEmpty(s.Photos))
                {
                    var oldPath = Path.Combine(uploads, s.Photos);
                    if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                }

                var newFile = Guid.NewGuid().ToString() + Path.GetExtension(model.Photo.FileName);
                var fullPath = Path.Combine(uploads, newFile);
                using (var fs = new FileStream(fullPath, FileMode.Create))
                {
                    model.Photo.CopyTo(fs);
                }
                s.Photos = newFile;
            }

     
            s.Name = model.Name;
            s.Age = model.Age;
            s.DateOfBirth = model.DateOfBirth;
            s.Address = model.Address;
            s.State = model.State;
            s.PhoneNumber = model.PhoneNumber;
            s.Subjects = model.Subjects; 

            _db.SaveChanges();

            return Ok(new { Message = "Student updated", Image = s.Photos });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var s = _db.Students.Find(id);
            if (s == null)
                return NotFound("Not found" );

            _db.Students.Remove(s);
            _db.SaveChanges();

            return Ok( "Deleted");
        }
    }
}
