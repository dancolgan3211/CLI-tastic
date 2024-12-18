using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DNC_FE.Models.Interfaces;

namespace DNC_FE
{
    public class AvailableDotNetNewTemplate
    {
        public string TemplateName { get; set; } = string.Empty;
        public string ShortName { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string tags { get; set; } = string.Empty;
        public string DisplayValueForSelection { get; set; } = string.Empty;
    }
}
