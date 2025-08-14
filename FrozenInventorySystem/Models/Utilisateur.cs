using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FrozenInventorySystem.Models
{
    [Table("Utilisateurs")]
    public class Utilisateur
    {
        [Key]
        public int UtilisateurID { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; }

        [Required]
        [StringLength(100)]
        [Index(IsUnique = true)]
        public string Login { get; set; }

        [Required]
        [StringLength(255)]
        public string MotDePasseHash { get; set; }

        [Required]
        [StringLength(20)]
        public string TypeCompte { get; set; }

        public bool Actif { get; set; } = true;

        public DateTime DateCreation { get; set; } = DateTime.Now;

        public DateTime? DateModification { get; set; }

        public int? CreePar { get; set; }

        public int? ModifiePar { get; set; }

        [NotMapped]
        public string MotDePasse { get; set; }
    }
}
