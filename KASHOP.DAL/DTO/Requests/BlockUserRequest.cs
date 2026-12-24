using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace KASHOP.DAL.DTO.Requests
{
    public class BlockUserRequest
    {
       [Range (1, 3650)]
        public int? DurationInDays { get; set; }
        public string Reason { get; set; }
    }
}
