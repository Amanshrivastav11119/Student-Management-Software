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

        //[HttpPost]
        //public IActionResult Create([FromForm] Student student)
        //{
        //    //string subjectString = string.Join(",", student.Subjects);

        //    //Student s = new Student
        //    //{
        //    //    Name = student.Name,
        //    //    Age = student.Age,
        //    //    DateOfBirth = student.DateOfBirth,
        //    //    Address = student.Address,
        //    //    State = student.State,
        //    //    PhoneNumber = student.PhoneNumber,
        //    //    Subjects = subjectString,
        //    //    Photos = student.Photos
        //    //};

        //    //_db.Students.Add(s);
        //    //_db.SaveChanges();

        //    //return Ok("Student Created");
        //    if (student == null)
        //        return BadRequest("Invalid student data.");

        //    string filePath = null;

        //    // ✅ Save image if provided (max 2 KB)
        //    if (student.Photo != null && student.Photo.Length > 0)
        //    {
        //        if (student.Photo.Length > 2 * 1024)
        //            return BadRequest("Image size exceeds 2 KB limit.");

        //        // Save in "uploads" folder in current working directory
        //        string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
        //        if (!Directory.Exists(uploadDir))
        //            Directory.CreateDirectory(uploadDir);

        //        filePath = Guid.NewGuid().ToString() + Path.GetExtension(student.Photo.FileName);
        //        string fullPath = Path.Combine(uploadDir, filePath);

        //        using (var stream = new FileStream(fullPath, FileMode.Create))
        //        {
        //            student.Photo.CopyTo(stream);
        //        }
        //    }

        //    var s = new Student
        //    {
        //        Name = student.Name,
        //        Age = student.Age,
        //        DateOfBirth = student.DateOfBirth,
        //        Address = student.Address,
        //        State = student.State,
        //        PhoneNumber = student.PhoneNumber,
        //        Subjects = string.Join(",", student.Subjects),
        //        Photo = student.Photo
        //    };

        //    _db.Students.Add(student);
        //    _db.SaveChanges();

        //    return Ok("Student created successfully");
        //}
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

            // Create entity to persist (avoid relying on NotMapped property)
            var student = new Student
            {
                Name = model.Name,
                Age = model.Age,
                DateOfBirth = model.DateOfBirth,
                Address = model.Address,
                State = model.State,
                PhoneNumber = model.PhoneNumber,
                Subjects = model.Subjects, // expect comma-separated string from client
                Photos = savedFileName
            };

            _db.Students.Add(student);
            _db.SaveChanges();

            return Ok(new { Message = "Student created successfully", Image = savedFileName });
        }

        //[HttpPut("{id}")]
        //public IActionResult Update(int id, [FromBody] Student student)
        //{
        //    var s = _db.Students.Find(id);
        //    if (s == null)
        //        return NotFound("Not found");

        //    s.Name = student.Name;
        //    s.Age = student.Age;
        //    s.DateOfBirth = student.DateOfBirth;
        //    s.Address = student.Address;
        //    s.State = student.State;
        //    s.PhoneNumber = student.PhoneNumber;
        //    s.Subjects = string.Join(",", student.Subjects);
        //    //s.Photos = student.Photos;


        //    _db.SaveChanges();

        //    return Ok("Updated");
        //}

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromForm] Student model)
        {
            var s = _db.Students.Find(id);
            if (s == null) return NotFound("Not found");

            // Handle new uploaded photo if present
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
            s.Subjects = model.Subjects; // expect comma-separated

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
