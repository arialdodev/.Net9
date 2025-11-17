namespace PruebaTecnica3.Api.Dto
{
    public class ResourceTypesCreateDto
    {
        public int Id { get; }
        public string TypeName { get; private set; }
        public string Description { get; private set; }
        public ResourceTypesCreateDto( int id, string typeName, string description)
        {
            Id = id;
            TypeName = typeName;
            Description = description;
        }
    }
}
