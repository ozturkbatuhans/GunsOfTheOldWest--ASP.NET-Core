using System.ComponentModel.DataAnnotations;

namespace GunsOfTheOldWest.Models
{
    public class WinnerModel
    {
        [Required(ErrorMessage = "Voornaam is verplicht")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Familienaam is verplicht")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email is verplicht")]
        [EmailAddress(ErrorMessage = "Geen geldig emailadres")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Telefoonnummer is verplicht")]
        public string Phone { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}
