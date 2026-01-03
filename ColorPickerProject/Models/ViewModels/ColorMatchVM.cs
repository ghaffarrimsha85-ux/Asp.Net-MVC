using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ColorPickerProject.Models.ViewModels
{
    public class ColorMatchVM
    {
        public string RGB { get; set; }
        public string HexCode { get; set; }
        public double MatchPercentage { get; set; }
        public string MatchedColorName { get; set; }
    }
}