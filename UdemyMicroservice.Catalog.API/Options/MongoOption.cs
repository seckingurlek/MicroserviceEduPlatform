using System.ComponentModel.DataAnnotations;

namespace UdemyMicroservice.Catalog.API.Options
{
    public class MongoOption
    {
        [Required]
        public string DataBaseName { get; set; }
        public string ConnectionString { get; set; }
    }
}
