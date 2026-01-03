using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Web;
using System.Web.Mvc;
using ColorPickerProject.Helpers;
using ColorPickerProject.Models;
using ColorPickerProject.Models.ViewModels;
using iText.Kernel.Colors;
using PdfiumViewer;

namespace ColorPickerProject.Controllers
{
    public class ColorController : Controller
    {


        private ColorsDbEntities db = new ColorsDbEntities(); 

      

        // View 1: Color Picker Tool
        public ActionResult ColorPicker()
        {
            return View();
        }

        // View 2: File Upload
        public ActionResult FileUpload()
        {
            return View();
        }

        // GET: All Colors
        public ActionResult AllColors()
        {
            var colors = db.ColorMasters.OrderBy(c => c.ColorName).ToList();
            return View(colors);
        }

        // POST: Delete Color
        [HttpPost]
        public JsonResult DeleteColor(int id)
        {
            var color = db.ColorMasters.Find(id);
            if (color == null)
                return Json(new { success = false, message = "Color not found" });

            db.ColorMasters.Remove(color);
            db.SaveChanges();
            return Json(new { success = true });
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }



        // ✅ FIXED VERSION - Only show matches above 80%
        [HttpPost]
        public JsonResult GetTopMatches(string rgb)
        {
            try
            {
                // Step 1: Log incoming request
                System.Diagnostics.Debug.WriteLine("=================================");
                System.Diagnostics.Debug.WriteLine($"🔍 GetTopMatches called");
                System.Diagnostics.Debug.WriteLine($"📥 Received RGB: '{rgb}'");

                // Step 2: Validate input
                if (string.IsNullOrEmpty(rgb))
                {
                    System.Diagnostics.Debug.WriteLine("❌ RGB is null or empty!");
                    return Json(new
                    {
                        success = false,
                        message = "RGB value is required",
                        matches = new List<object>()
                    }, JsonRequestBehavior.AllowGet);
                }

                // Step 3: Get all colors from database
                var allColors = db.ColorMasters.ToList();
                System.Diagnostics.Debug.WriteLine($"📊 Total colors in database: {allColors.Count}");

                // Step 4: If no colors exist
                if (allColors == null || allColors.Count == 0)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ No colors found in database!");
                    return Json(new
                    {
                        success = true,
                        message = "No colors in database",
                        matches = new List<object>()
                    }, JsonRequestBehavior.AllowGet);
                }

                // Step 5: Calculate similarities
                System.Diagnostics.Debug.WriteLine($"🔄 Calculating similarities for: {rgb}");

                var matchesList = new List<object>();

                foreach (var color in allColors)
                {
                    try
                    {
                        decimal similarity = ColorHelper.CalculateColorSimilarity(rgb, color.RGB);

                        System.Diagnostics.Debug.WriteLine($"   {color.ColorName} ({color.RGB}): {similarity}% match");

                        // ✅ Only add if similarity is 80% or higher
                        if (similarity >= 80)
                        {
                            matchesList.Add(new
                            {
                                ColorId = color.ColorId,
                                ColorName = color.ColorName,
                                RGB = color.RGB,
                                HexCode = color.HexCode,
                                MatchPercentage = similarity
                            });
                            System.Diagnostics.Debug.WriteLine($"   ✅ Added to matches (>= 80%)");
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"   ❌ Rejected (< 80%)");
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"   ❌ Error calculating similarity for {color.ColorName}: {ex.Message}");
                    }
                }

                // Step 6: Sort and take top 2 from filtered results
                var topMatches = matchesList
                    .OrderByDescending(m => ((dynamic)m).MatchPercentage)
                    .Take(2)
                    .ToList();

                System.Diagnostics.Debug.WriteLine($"✅ Total matches >= 80%: {matchesList.Count}");
                System.Diagnostics.Debug.WriteLine($"✅ Returning top {topMatches.Count} matches:");

                foreach (dynamic match in topMatches)
                {
                    System.Diagnostics.Debug.WriteLine($"   - {match.ColorName}: {match.MatchPercentage}%");
                }
                System.Diagnostics.Debug.WriteLine("=================================");

                // Step 7: Return result
                return Json(new
                {
                    success = true,
                    message = topMatches.Count > 0 ? "Matches found" : "No matches above 80%",
                    matches = topMatches
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("=================================");
                System.Diagnostics.Debug.WriteLine($"❌ EXCEPTION in GetTopMatches:");
                System.Diagnostics.Debug.WriteLine($"   Message: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"   StackTrace: {ex.StackTrace}");
                System.Diagnostics.Debug.WriteLine("=================================");

                return Json(new
                {
                    success = false,
                    message = "Error: " + ex.Message,
                    matches = new List<object>()
                }, JsonRequestBehavior.AllowGet);
            }
        }

        // ✅ FIXED SaveColor method with JsonRequestBehavior
        [HttpPost]
        public JsonResult SaveColor(string rgb, string hexCode)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"💾 SaveColor called - RGB: {rgb}, Hex: {hexCode}");

                if (string.IsNullOrEmpty(rgb) || string.IsNullOrEmpty(hexCode))
                {
                    return Json(new { success = false, message = "RGB and Hex values are required" }, JsonRequestBehavior.AllowGet);
                }

                // Check if exact color already exists
                var existingColor = db.ColorMasters
                    .FirstOrDefault(c => c.RGB == rgb && c.HexCode == hexCode);

                if (existingColor != null)
                {
                    System.Diagnostics.Debug.WriteLine($"⚠️ Color already exists: {existingColor.ColorName}");
                    return Json(new { success = false, message = "This color already exists in database!" }, JsonRequestBehavior.AllowGet);
                }

                // Parse RGB for color name generation
                var rgbValues = ColorHelper.ParseRGB(rgb);

                // Create new color with automatic name generation
                var newColor = new ColorMaster
                {
                    ColorName = ColorHelper.GenerateColorName(rgbValues.R, rgbValues.G, rgbValues.B),
                    RGB = rgb,
                    HexCode = hexCode,
                    CreatedDate = DateTime.Now
                };

                db.ColorMasters.Add(newColor);
                db.SaveChanges();

                System.Diagnostics.Debug.WriteLine($"✅ Color saved: {newColor.ColorName} (ID: {newColor.ColorId})");

                return Json(new
                {
                    success = true,
                    message = "Color saved successfully!",
                    colorName = newColor.ColorName,
                    colorId = newColor.ColorId
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ ERROR: {ex.Message}");
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }



      
        // POST: Extract Colors from uploaded file
        [HttpPost]
        public JsonResult ExtractColors(HttpPostedFileBase file)
        {
            try
            {
                if (file == null || file.ContentLength == 0)
                {
                    return Json(new { success = false, message = "No file uploaded" });
                }

                System.Diagnostics.Debug.WriteLine($"📁 File: {file.FileName}, Size: {file.ContentLength}");

                var ext = Path.GetExtension(file.FileName).ToLower();
                List<object> extractedColors = new List<object>();

                if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp")
                {
                    extractedColors = ExtractColorsFromImage(file);
                }
                else if (ext == ".pdf")
                {
                    extractedColors = ExtractColorsFromPdf(file);
                }
                else
                {
                    return Json(new { success = false, message = "Unsupported file format" });
                }

                System.Diagnostics.Debug.WriteLine($"✅ Total colors extracted: {extractedColors.Count}");

                return Json(new
                {
                    success = true,
                    totalColors = extractedColors.Count,
                    colors = extractedColors
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error: {ex.Message}");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Extract colors from IMAGE
        private List<object> ExtractColorsFromImage(HttpPostedFileBase file)
        {
            var colorFrequency = new Dictionary<string, int>();

            using (var img = Image.FromStream(file.InputStream))
            using (var bmp = new Bitmap(img))
            {
                System.Diagnostics.Debug.WriteLine($"Image: {bmp.Width}x{bmp.Height} pixels");

                // Sample every pixel (for small images) or skip pixels (for large images)
                int step = 1;
                if (bmp.Width * bmp.Height > 500000) step = 3;
                else if (bmp.Width * bmp.Height > 100000) step = 2;

                for (int y = 0; y < bmp.Height; y += step)
                {
                    for (int x = 0; x < bmp.Width; x += step)
                    {
                        var pixel = bmp.GetPixel(x, y);

                        // ✅ Skip completely transparent pixels
                        if (pixel.A < 128) continue;

                        // ✅ Skip pure white and very light colors
                        if (pixel.R >= 250 && pixel.G >= 250 && pixel.B >= 250) continue;

                        string rgb = $"{pixel.R},{pixel.G},{pixel.B}";

                        if (!colorFrequency.ContainsKey(rgb))
                            colorFrequency[rgb] = 0;
                        colorFrequency[rgb]++;
                    }
                }
            }

            System.Diagnostics.Debug.WriteLine($"Found {colorFrequency.Count} raw colors");

            // ✅ Remove noise - colors with very low frequency
            int totalPixels = colorFrequency.Sum(c => c.Value);
            int minFrequency = Math.Max(10, totalPixels / 1000); // at least 0.1% of pixels

            var significantColors = colorFrequency
                .Where(c => c.Value >= minFrequency)
                .ToDictionary(c => c.Key, c => c.Value);

            System.Diagnostics.Debug.WriteLine($"After noise removal: {significantColors.Count} colors (min frequency: {minFrequency})");

            // ✅ Group similar colors MORE AGGRESSIVELY
            var groupedColors = GroupSimilarColors(significantColors, threshold: 30);
            System.Diagnostics.Debug.WriteLine($"After grouping: {groupedColors.Count} distinct colors");

            // ✅ Process and match with database
            return ProcessAndMatchColors(groupedColors);
        }

        // Extract colors from PDF
        private List<object> ExtractColorsFromPdf(HttpPostedFileBase file)
        {
            var colorFrequency = new Dictionary<string, int>();

            using (var pdf = PdfDocument.Load(file.InputStream))
            {
                System.Diagnostics.Debug.WriteLine($"PDF: {pdf.PageCount} pages");

                int pagesToProcess = Math.Min(5, pdf.PageCount);

                for (int pageNum = 0; pageNum < pagesToProcess; pageNum++)
                {
                    using (var img = pdf.Render(pageNum, 200, 200, true))
                    using (var bmp = new Bitmap(img))
                    {
                        int step = 2;

                        for (int y = 0; y < bmp.Height; y += step)
                        {
                            for (int x = 0; x < bmp.Width; x += step)
                            {
                                var pixel = bmp.GetPixel(x, y);

                                // ✅ Skip white background
                                if (pixel.R >= 250 && pixel.G >= 250 && pixel.B >= 250) continue;

                                string rgb = $"{pixel.R},{pixel.G},{pixel.B}";

                                if (!colorFrequency.ContainsKey(rgb))
                                    colorFrequency[rgb] = 0;
                                colorFrequency[rgb]++;
                            }
                        }
                    }
                }
            }

            System.Diagnostics.Debug.WriteLine($"Found {colorFrequency.Count} raw colors from PDF");

            // ✅ Remove noise - colors with very low frequency
            int totalPixels = colorFrequency.Sum(c => c.Value);
            int minFrequency = Math.Max(10, totalPixels / 1000); // at least 0.1% of pixels

            var significantColors = colorFrequency
                .Where(c => c.Value >= minFrequency)
                .ToDictionary(c => c.Key, c => c.Value);

            System.Diagnostics.Debug.WriteLine($"After noise removal: {significantColors.Count} colors (min frequency: {minFrequency})");

            // ✅ Group similar colors MORE AGGRESSIVELY
            var groupedColors = GroupSimilarColors(significantColors, threshold: 30);
            System.Diagnostics.Debug.WriteLine($"After grouping: {groupedColors.Count} distinct colors");

            // ✅ Process and match with database
            return ProcessAndMatchColors(groupedColors);
        }

        // ✅ Group similar colors together (RGB difference < threshold)
        private Dictionary<string, int> GroupSimilarColors(Dictionary<string, int> colors, int threshold)
        {
            var grouped = new Dictionary<string, int>();
            var processed = new HashSet<string>();

            // Sort by frequency (most common first)
            foreach (var color in colors.OrderByDescending(c => c.Value))
            {
                if (processed.Contains(color.Key))
                    continue;

                var rgb1 = ColorHelper.ParseRGB(color.Key);
                int totalCount = color.Value;

                // Find all similar colors
                foreach (var other in colors)
                {
                    if (other.Key == color.Key || processed.Contains(other.Key))
                        continue;

                    var rgb2 = ColorHelper.ParseRGB(other.Key);

                    // Calculate difference
                    int diff = Math.Abs(rgb1.R - rgb2.R) +
                               Math.Abs(rgb1.G - rgb2.G) +
                               Math.Abs(rgb1.B - rgb2.B);

                    // If similar, merge
                    if (diff <= threshold * 3)
                    {
                        totalCount += other.Value;
                        processed.Add(other.Key);
                    }
                }

                grouped[color.Key] = totalCount;
                processed.Add(color.Key);
            }

            return grouped;
        }

        // ✅ Process colors and match with database
        private List<object> ProcessAndMatchColors(Dictionary<string, int> colors)
        {
            var result = new List<object>();

            if (colors.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ No colors to process!");
                return result;
            }

            // Get database colors for matching
            var dbColors = db.ColorMasters.ToList();
            System.Diagnostics.Debug.WriteLine($"Database has {dbColors.Count} colors");

            // Take top 15 most frequent colors (reduced from 30)
            var topColors = colors.OrderByDescending(c => c.Value).Take(15);

            foreach (var colorEntry in topColors)
            {
                try
                {
                    var rgb = ColorHelper.ParseRGB(colorEntry.Key);
                    string rgbStr = ColorHelper.FormatRGB(rgb.R, rgb.G, rgb.B);
                    string hex = ColorHelper.RGBToHex(rgb.R, rgb.G, rgb.B);
                    string name = ColorHelper.GenerateColorName(rgb.R, rgb.G, rgb.B);

                    System.Diagnostics.Debug.WriteLine($"Processing: {name} ({rgbStr})");

                    // Find best match in database
                    ColorMaster bestMatch = null;
                    decimal bestSimilarity = 0;

                    if (dbColors.Count > 0)
                    {
                        foreach (var dbColor in dbColors)
                        {
                            decimal similarity = ColorHelper.CalculateColorSimilarity(rgbStr, dbColor.RGB);
                            if (similarity > bestSimilarity)
                            {
                                bestSimilarity = similarity;
                                bestMatch = dbColor;
                            }
                        }
                    }

                    // ✅ Determine match type
                    if (bestMatch != null && bestSimilarity >= 99.5m)
                    {
                        // 100% Match
                        System.Diagnostics.Debug.WriteLine($"  ✓ 100% Match: {bestMatch.ColorName}");
                        result.Add(new
                        {
                            ColorName = name,
                            RGB = rgbStr,
                            HexCode = hex,
                            IsInDatabase = true,
                            MatchPercentage = 100m,
                            MatchedColorName = bestMatch.ColorName,
                            MatchedColorId = bestMatch.ColorId,
                            ShowSaveButton = false
                        });
                    }
                    else if (bestMatch != null && bestSimilarity >= 80)
                    {
                        // 80-99% Match
                        System.Diagnostics.Debug.WriteLine($"  ≈ {bestSimilarity}% Match: {bestMatch.ColorName}");
                        result.Add(new
                        {
                            ColorName = name,
                            RGB = rgbStr,
                            HexCode = hex,
                            IsInDatabase = false,
                            MatchPercentage = Math.Round(bestSimilarity, 2),
                            MatchedColorName = bestMatch.ColorName,
                            MatchedColorId = bestMatch.ColorId,
                            ShowSaveButton = true
                        });
                    }
                    else
                    {
                        // <80% Match
                        System.Diagnostics.Debug.WriteLine($"  ✗ No match");
                        result.Add(new
                        {
                            ColorName = name,
                            RGB = rgbStr,
                            HexCode = hex,
                            IsInDatabase = false,
                            MatchPercentage = 0m,
                            MatchedColorName = (string)null,
                            MatchedColorId = (int?)null,
                            ShowSaveButton = true
                        });
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error processing color: {ex.Message}");
                }
            }

            System.Diagnostics.Debug.WriteLine($"✅ Final: {result.Count} colors ready to display");
            return result;
        }

        [HttpPost]
        public JsonResult TestExtraction(HttpPostedFileBase file)
        {
            var uniqueColors = new Dictionary<string, int>();

            using (var img = Image.FromStream(file.InputStream))
            using (var bmp = new Bitmap(img))
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    for (int x = 0; x < bmp.Width; x++)
                    {
                        var pixel = bmp.GetPixel(x, y);

                        // Skip white
                        if (pixel.R >= 240 && pixel.G >= 240 && pixel.B >= 240) continue;

                        string rgb = $"{pixel.R},{pixel.G},{pixel.B}";

                        if (!uniqueColors.ContainsKey(rgb))
                            uniqueColors[rgb] = 0;
                        uniqueColors[rgb]++;
                    }
                }
            }

            return Json(new
            {
                totalUnique = uniqueColors.Count,
                colors = uniqueColors.Keys.Take(20).ToList()
            });
        }

    }
}
















