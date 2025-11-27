using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatProjectData.Entities
{
    public class Cat
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string ImageURL {  get; set; }
        
        public Guid BreedId { get; set; }

        [ForeignKey(nameof(BreedId))]
        public Breed Breed;

    }
}
