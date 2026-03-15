using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Mission10Assignment.Data
{
    public class Bowler
    {
        [Key]
        [Column("BowlerID")]
        public int BowlerId { get; set; }

        [Column("BowlerFirstName")]
        public string? FirstName { get; set; }

        [Column("BowlerMiddleInit")]
        public string? MiddleInit { get; set; }

        [Column("BowlerLastName")]
        public string? LastName { get; set; }

        [Column("BowlerAddress")]
        public string? Address { get; set; }

        [Column("BowlerCity")]
        public string? City { get; set; }

        [Column("BowlerState")]
        public string? State { get; set; }

        [Column("BowlerZip")]
        public string? Zip { get; set; }

        [Column("BowlerPhoneNumber")]
        public string? PhoneNumber { get; set; }

        public int? TeamID { get; set; }

        [ForeignKey("TeamID")]
        public Team? Team { get; set; }
    }
}
