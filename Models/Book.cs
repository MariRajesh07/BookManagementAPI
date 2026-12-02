using System.ComponentModel.DataAnnotations.Schema;

namespace BookManagementAPI.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string AuthorFirstName { get; set; } = string.Empty;
        public string AuthorLastName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int PublicationYear { get; set; }
        public string? PublisherLocation { get; set; }
        public string? Edition { get; set; }
        public string? ContainerTitle { get; set; } = string.Empty;
        public string? PageRange { get; set; } = string.Empty;
        [NotMapped]
        public string MlaCitation
        {
            get
            {
                var author = $"{AuthorLastName}, {AuthorFirstName}.";

                var sourceTitle = $"“{Title}.”";

                var container = string.IsNullOrWhiteSpace(ContainerTitle)
                    ? string.Empty
                    : $" {ContainerTitle},";

                var publisher = string.IsNullOrWhiteSpace(Publisher)
                    ? string.Empty
                    : $" {Publisher},";

                var year = PublicationYear > 0
                    ? $" {PublicationYear}"
                    : string.Empty;

                var pages = string.IsNullOrWhiteSpace(PageRange)
                    ? string.Empty
                    : $", pp. {PageRange}";

                return $"{author} {sourceTitle}{container}{publisher}{year}{pages}.";
            }
        }
        [NotMapped]
        public string ChicagoCitation
        {
            get
            {
                var author = $"{AuthorLastName}, {AuthorFirstName}.";

                var title = $"*{Title}*.";

                var edition = string.IsNullOrWhiteSpace(Edition) ||
                              Edition.Equals("1st", StringComparison.OrdinalIgnoreCase)
                    ? string.Empty
                    : $" {Edition} ed.";

                var publisherLocation = string.IsNullOrWhiteSpace(PublisherLocation)
                    ? string.Empty
                    : $"{PublisherLocation}: ";

                var publisher = $"{publisherLocation}{Publisher}, {PublicationYear}.";

                return $"{author} {title}{edition} {publisher}";
            }
        }
    }
}
