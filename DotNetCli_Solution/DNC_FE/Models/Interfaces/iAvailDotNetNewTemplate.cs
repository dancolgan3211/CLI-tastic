using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DNC_FE.Models.Interfaces
{
    public interface iAvailDotNetNewTemplate
    {
        List<AvailableDotNetNewTemplate> GetAllDotNetNewTemplates();
        List<string> GetDotNetVersions();
    }
}
