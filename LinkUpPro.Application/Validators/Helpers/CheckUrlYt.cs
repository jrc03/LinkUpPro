using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LinkUpPro.Application.Validators.Helpers
{
    public static class CheckUrlYt
    {
        public static bool BeValidYouTubeUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            var pattern = @"^(https?\:\/\/)?(www\.)?(youtube\.com\/(watch\?v=|embed\/)|youtu\.be\/)[\w\-]{11}$";
            return Regex.IsMatch(url, pattern);
        }
    }
}