using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using System.ComponentModel;
using System.Drawing;
using LicenseContext = OfficeOpenXml.LicenseContext;

[ApiController]
[Route("api/[controller]")]
public class ExcelExporterController : ControllerBase
{
    [HttpGet("excel")]
    public IActionResult ExportToExcel()
    {
        // داده‌های نمونه (در واقعیت این داده‌ها از دیتابیس می‌آیند)
        var data = new List<Product>
        {
            new Product { Id = 1, Name = "لپ‌تاپ", Price = 1500, Stock = 10 },
            new Product { Id = 2, Name = "موس", Price = 25, Stock = 50 },
            new Product { Id = 3, Name = "مانیتور", Price = 300, Stock = 15 }
        };

        // تنظیم لایسنس برای استفاده غیرتجاری
        ExcelPackage.License.SetNonCommercialPersonal("MyApp");

        using (var package = new ExcelPackage())
        {
            // ایجاد یک Worksheet
            var worksheet = package.Workbook.Worksheets.Add("Products Report");

            // ۱. افزودن هدرها
            worksheet.Cells[1, 1].Value = "شناسه";
            worksheet.Cells[1, 2].Value = "نام محصول";
            worksheet.Cells[1, 3].Value = "قیمت ($)";
            worksheet.Cells[1, 4].Value = "موجودی";

            // استایل دادن به هدر
            using (var range = worksheet.Cells[1, 1, 1, 4])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
            }

            // ۲. وارد کردن داده‌ها
            for (int i = 0; i < data.Count; i++)
            {
                worksheet.Cells[i + 2, 1].Value = data[i].Id;
                worksheet.Cells[i + 2, 2].Value = data[i].Name;
                worksheet.Cells[i + 2, 3].Value = data[i].Price;
                worksheet.Cells[i + 2, 4].Value = data[i].Stock;
            }

            // تنظیم خودکار عرض ستون‌ها
            worksheet.Cells.AutoFitColumns();

            // تبدیل به آرایه بایت برای ارسال در پاسخ HTTP
            var fileContents = package.GetAsByteArray();

            return File(
                fileContents,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "Products_Report.xlsx"
            );
        }
    }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
}