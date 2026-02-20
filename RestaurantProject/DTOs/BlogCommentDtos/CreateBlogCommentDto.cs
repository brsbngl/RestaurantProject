using System.ComponentModel.DataAnnotations;

namespace RestaurantProject.DTOs.BlogCommentDtos
{
    public class CreateBlogCommentDto
    {
        [Required(ErrorMessage = "İsim ve Soyisim boş bırakılamaz.")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Yorum boş bırakılamaz.")]
        [MinLength(10, ErrorMessage = "Yorum 10 karakterden kısa olamaz.")]
        public string Description { get; set; }

        public string Email { get; set; }
        
    }
}
