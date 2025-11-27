namespace CatProjectData.Entities
{
    public class Breed
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public ICollection<Cat> Cats { get; set; }

    }
}
