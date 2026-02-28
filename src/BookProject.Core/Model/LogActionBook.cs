using Abp.Domain.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookProject.Model
{
    public class LogActionBook:Entity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LogId { get; set; }
        
        public int userID {  get; set; }
        public string nameUser { get; set; }

        public string roleUser {  get; set; }
        public string nameActionLog {  get; set; }
        public string nameTable { get; set; }

        [Required]
        public DateTime createLog { get; set; }

        public string DataJson { get; set; }

    }
}
