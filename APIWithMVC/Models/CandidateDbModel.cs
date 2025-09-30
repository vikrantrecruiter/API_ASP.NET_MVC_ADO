using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace APIWithMVC.Models
{
    public class CandidateDbModel
    {
        public int Id { get; set; }

        [Display]
        [Required]
        public string Name { get; set; }

        [Display]
        [Required]
        public string Email { get; set; }   
    }
}