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

        [StringLength(maximumLength:64, MinimumLength =4)]
        public string Name { get; set; }

        [StringLength(maximumLength: 1024, MinimumLength = 10)]
        public string Comments { get; set; }
        public DateTime? CompletionDate { get; set; }



        //Key Étrangères
        [ForeignKey("Project")]
        public int ProjectId { get; set; }


        // Navegation
        public Project? Project { get; set; }
    }
}
