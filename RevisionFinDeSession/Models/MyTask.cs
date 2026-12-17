using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RevisionFinDeSession.Models
{
    public class MyTask
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "VideValidation")]
        [StringLength(64, MinimumLength =4, ErrorMessage = "LongueurValidation")]
        public string Name { get; set; }

        [Required(ErrorMessage = "VideValidation")]
        [StringLength(1024, MinimumLength = 10, ErrorMessage = "LongueurValidation")]
        public string Comments { get; set; }

        public DateTime? CompletionDate { get; set; }



        //Key Étrangères
        [ForeignKey("Project")]
        public int ProjectId { get; set; }


        // Navegation
        public Project? Project { get; set; }
    }
}
