namespace week1.DTOS.Request.ModuleCreateDtos
{
    public class ModuleCreateDtos
    {
        public string Title { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int Credit { get; set; }
        public int CourseId { get; set; }
    }
}