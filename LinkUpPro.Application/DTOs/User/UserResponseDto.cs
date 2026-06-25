using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LinkUpPro.Application.DTOs.User
{
    public class UserResponseDto
    {
        public bool HasError {get; set;}
        public string? Error {get; set;}
        public string? Message {get; set;}
    }
}