namespace RestaurantProject.DTOs.BlogDtos
{
    public class ResultBlogDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public List<String> Tags { get; set; }
        public string CreateTime { get; set; }
    }
}
