namespace RestaurantProject.DTOs.BlogCommentDtos
{
    public class ResultBlogCommentDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }

        public string Email { get; set; }
        public string Description { get; set; }
        public DateTime CommentTime { get; set; }
    }
}
