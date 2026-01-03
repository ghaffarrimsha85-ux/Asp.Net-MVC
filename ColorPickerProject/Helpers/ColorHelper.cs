using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using PdfiumViewer;

namespace ColorPickerProject.Helpers
{
    public static class ColorHelper
    {
        // RGB se Hex Code banana
        public static string RGBToHex(int r, int g, int b)
        {
            return $"#{r:X2}{g:X2}{b:X2}";
        }

        // Hex Code se RGB nikalna
        public static (int R, int G, int B) HexToRGB(string hex)
        {
            hex = hex.Replace("#", "");
            int r = Convert.ToInt32(hex.Substring(0, 2), 16);
            int g = Convert.ToInt32(hex.Substring(2, 2), 16);
            int b = Convert.ToInt32(hex.Substring(4, 2), 16);
            return (r, g, b);
        }

        // ✅ UNLIMITED & ACCURATE Color Name Generator
        public static string GenerateColorName(int r, int g, int b)
        {
            // Calculate brightness
            int brightness = (r + g + b) / 3;

            // Calculate saturation
            int max = Math.Max(r, Math.Max(g, b));
            int min = Math.Min(r, Math.Min(g, b));
            double saturation = max == 0 ? 0 : (double)(max - min) / max;

            // ===== GRAYSCALE COLORS (when R≈G≈B) =====
            if (Math.Abs(r - g) < 15 && Math.Abs(g - b) < 15 && Math.Abs(r - b) < 15)
            {
                if (brightness < 20) return "Pure Black";
                if (brightness < 40) return "Charcoal";
                if (brightness < 60) return "Dark Charcoal";
                if (brightness < 80) return "Deep Gray";
                if (brightness < 100) return "Dark Gray";
                if (brightness < 120) return "Dim Gray";
                if (brightness < 140) return "Gray";
                if (brightness < 160) return "Medium Gray";
                if (brightness < 180) return "Light Gray";
                if (brightness < 200) return "Silver Gray";
                if (brightness < 220) return "Pale Gray";
                if (brightness < 235) return "Light Silver";
                return "Pure White";
            }

            // ===== DETERMINE BASE COLOR AND MODIFIERS =====
            string baseColor = "";
            string prefix = "";
            string suffix = "";

            // Brightness modifiers
            if (brightness < 40)
                prefix = "Very Dark ";
            else if (brightness < 70)
                prefix = "Dark ";
            else if (brightness < 100)
                prefix = "Deep ";
            else if (brightness > 220)
                prefix = "Very Light ";
            else if (brightness > 190)
                prefix = "Light ";
            else if (brightness > 160)
                prefix = "Soft ";

            // Saturation modifiers
            if (saturation < 0.1)
                suffix = " Gray";
            else if (saturation < 0.3)
                prefix = "Grayish " + prefix;
            else if (saturation > 0.9)
                prefix = "Vivid " + prefix;
            else if (saturation > 0.7)
                prefix = "Bright " + prefix;

            // ===== IDENTIFY BASE COLOR BY HUE =====

            // RED FAMILY
            if (r > g && r > b)
            {
                int rg_diff = r - g;
                int rb_diff = r - b;

                if (g > b + 30 && rg_diff < 80) // Red-Orange range
                {
                    if (rg_diff < 30)
                        baseColor = "Vermillion";
                    else if (rg_diff < 50)
                        baseColor = "Orange Red";
                    else
                        baseColor = "Coral";
                }
                else if (g > b + 10 && g < r - 20) // Orange tints
                {
                    if (brightness > 180)
                        baseColor = "Peach";
                    else if (brightness > 140)
                        baseColor = "Apricot";
                    else
                        baseColor = "Burnt Orange";
                }
                else if (b > g + 30) // Red-Purple range
                {
                    if (b > g + 60)
                        baseColor = "Magenta";
                    else if (b > g + 40)
                        baseColor = "Rose";
                    else
                        baseColor = "Pink Red";
                }
                else if (b > g && brightness > 180) // Light pinks
                {
                    if (saturation < 0.3)
                        baseColor = "Baby Pink";
                    else if (saturation < 0.5)
                        baseColor = "Pink";
                    else
                        baseColor = "Hot Pink";
                }
                else // Pure reds
                {
                    if (r > 200 && g < 100 && b < 100)
                        baseColor = "Crimson";
                    else if (brightness > 150)
                        baseColor = "Salmon";
                    else if (brightness < 80)
                        baseColor = "Maroon";
                    else
                        baseColor = "Red";
                }
            }
            // GREEN FAMILY
            else if (g > r && g > b)
            {
                int gr_diff = g - r;
                int gb_diff = g - b;

                if (r > b + 30 && gr_diff < 80) // Yellow-Green range
                {
                    if (gr_diff < 30)
                        baseColor = "Chartreuse";
                    else if (gr_diff < 50)
                        baseColor = "Yellow Green";
                    else if (brightness > 180)
                        baseColor = "Lime";
                    else
                        baseColor = "Olive";
                }
                else if (b > r + 30) // Blue-Green range
                {
                    if (b > r + 60)
                        baseColor = "Cyan";
                    else if (b > r + 40)
                        baseColor = "Turquoise";
                    else if (brightness > 150)
                        baseColor = "Mint";
                    else
                        baseColor = "Teal";
                }
                else if (r > b && brightness > 180) // Light yellows
                {
                    baseColor = "Cream";
                }
                else // Pure greens
                {
                    if (g > 200 && r < 100 && b < 100)
                        baseColor = "Emerald";
                    else if (brightness > 180)
                        baseColor = "Jade";
                    else if (brightness < 80)
                        baseColor = "Forest Green";
                    else if (saturation > 0.7)
                        baseColor = "Kelly Green";
                    else
                        baseColor = "Green";
                }
            }
            // BLUE FAMILY
            else if (b > r && b > g)
            {
                int br_diff = b - r;
                int bg_diff = b - g;

                if (r > g + 30 && br_diff < 80) // Blue-Purple range
                {
                    if (br_diff < 30)
                        baseColor = "Violet";
                    else if (br_diff < 50)
                        baseColor = "Indigo";
                    else if (brightness > 180)
                        baseColor = "Lavender";
                    else
                        baseColor = "Purple";
                }
                else if (g > r + 30) // Cyan-Blue range
                {
                    if (g > r + 60)
                        baseColor = "Aqua";
                    else if (brightness > 180)
                        baseColor = "Sky Blue";
                    else
                        baseColor = "Azure";
                }
                else if (r > g && brightness > 180) // Light purples
                {
                    if (saturation < 0.4)
                        baseColor = "Periwinkle";
                    else
                        baseColor = "Lilac";
                }
                else // Pure blues
                {
                    if (b > 200 && r < 100 && g < 100)
                        baseColor = "Cobalt";
                    else if (brightness > 180)
                        baseColor = "Powder Blue";
                    else if (brightness < 80)
                        baseColor = "Navy";
                    else if (saturation > 0.7)
                        baseColor = "Royal Blue";
                    else
                        baseColor = "Blue";
                }
            }
            // EQUAL VALUES (Yellow, Cyan, Magenta, etc.)
            else
            {
                if (r == g && r > b) // Yellow
                {
                    if (brightness > 200)
                        baseColor = "Lemon";
                    else if (brightness > 150)
                        baseColor = "Yellow";
                    else
                        baseColor = "Gold";
                }
                else if (g == b && g > r) // Cyan
                {
                    baseColor = brightness > 150 ? "Cyan" : "Teal";
                }
                else if (r == b && r > g) // Magenta
                {
                    baseColor = brightness > 150 ? "Fuchsia" : "Purple";
                }
            }

            // ===== SPECIAL BROWNS =====
            if (r > 100 && g > 40 && b < 100 && r > g && g > b && saturation > 0.3)
            {
                if (brightness < 70)
                    return "Dark Brown";
                else if (brightness < 100)
                    return "Brown";
                else if (brightness < 140)
                    return "Tan";
                else if (brightness < 180)
                    return "Beige";
                else
                    return "Cream";
            }

            // Clean up double spaces
            string finalName = (prefix + baseColor + suffix).Trim();
            finalName = finalName.Replace("  ", " ");

            // If somehow empty, use RGB values
            if (string.IsNullOrEmpty(finalName))
            {
                finalName = $"Custom-{r}-{g}-{b}";
            }

            return finalName;
        }

        // Do colors ke beech difference calculate karna (0-100%)
        public static decimal CalculateColorSimilarity(string rgb1, string rgb2)
        {
            var color1 = ParseRGB(rgb1);
            var color2 = ParseRGB(rgb2);

            // Euclidean distance formula
            double distance = Math.Sqrt(
                Math.Pow(color1.R - color2.R, 2) +
                Math.Pow(color1.G - color2.G, 2) +
                Math.Pow(color1.B - color2.B, 2)
            );

            // Maximum distance 441.67 ho sakta hai (0,0,0 se 255,255,255)
            double maxDistance = Math.Sqrt(3 * Math.Pow(255, 2));
            double similarity = (1 - (distance / maxDistance)) * 100;

            return Math.Round((decimal)similarity, 2);
        }

        // RGB string parse karna "255,128,64" format se
        public static (int R, int G, int B) ParseRGB(string rgb)
        {
            if (string.IsNullOrWhiteSpace(rgb))
                throw new ArgumentException("RGB string is empty");

            rgb = rgb.Trim();

            // Handle format: "rgb(205, 205, 205)"
            if (rgb.StartsWith("rgb(", StringComparison.OrdinalIgnoreCase) && rgb.EndsWith(")"))
            {
                rgb = rgb.Substring(4, rgb.Length - 5); // remove "rgb(" and ")"
            }

            var parts = rgb.Split(',');

            if (parts.Length != 3)
                throw new ArgumentException("RGB string does not have 3 components: " + rgb);

            try
            {
                int r = int.Parse(parts[0].Trim());
                int g = int.Parse(parts[1].Trim());
                int b = int.Parse(parts[2].Trim());

                // Clamp values to 0-255
                r = Math.Max(0, Math.Min(255, r));
                g = Math.Max(0, Math.Min(255, g));
                b = Math.Max(0, Math.Min(255, b));

                return (r, g, b);
            }
            catch
            {
                throw new ArgumentException("RGB string contains invalid numbers: " + rgb);
            }
        }

        // RGB string format mein return karna
        public static string FormatRGB(int r, int g, int b)
        {
            return $"{r},{g},{b}";
        }
    }


}
