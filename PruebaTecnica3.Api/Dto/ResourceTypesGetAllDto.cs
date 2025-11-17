namespace PruebaTecnica3.Api.Dto
{
    public class ResourceTypesGetAllDto
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }

        public ResourceTypesGetAllDto(int id, string name, string description)
        {
            Id = id;
            Name = name;
            Description = description;
        }
    }
}
