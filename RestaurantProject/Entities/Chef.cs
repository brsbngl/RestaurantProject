using RestaurantProject.Entities.Common;
using System.Security.Cryptography.Pkcs;

namespace RestaurantProject.Entities
{
    public class Chef : BaseEntity
    {
        public string FullName { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public string LinkedinUrl { get; set; }
        public string FacebookUrl { get; set; }

    }
}
