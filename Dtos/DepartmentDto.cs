namespace hrr.Dtos
{
    public class DepartmentDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
    }

    public class CreateDepartmentDto
    {
        public string? Name { get; set; }
    }   

    public class UpdateDepartmentDto
    {
        public string? Name { get; set; }
    }
}
