using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColorPickerProject.Models.ViewModels
{
    public class FileColorResultVM
    {
        public string RGB { get; set; }
        public string HexCode { get; set; }
        public bool ExistsInDb { get; set; }
        public string ColorName { get; set; }
    }
}