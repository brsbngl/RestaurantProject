namespace RestaurantProject.Settings
{
    public class DatabaseSettings : IDatabaseSettings
    {
        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public string CategoryCollectionName { get; set; }
        public string ProductCollectionName { get; set; }
        public string AboutCollectionName { get; set; }
        public string NewsletterCollectionName { get; set; }
        public string ChefCollectionName { get; set; }
        public string ContactCollectionName { get; set; }
        public string MessageCollectionName { get; set; }
        public string ReservationCollectionName { get; set; }
        public string TestimonialCollectionName { get; set; }
        public string GalleryCollectionName { get; set; }
        public string BlogCollectionName { get; set; }
        public string BlogCommentCollectionName { get; set; }
    }
}
