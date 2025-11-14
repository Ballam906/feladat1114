using System.ComponentModel.DataAnnotations;

namespace feladat1114.DTO
{
    public class Blogger
    {
            [Key]
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public DateTime RegTime { get; set; }
            public DateTime ModTime { get; set; }

    }
}
