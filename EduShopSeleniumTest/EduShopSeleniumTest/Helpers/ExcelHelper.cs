using ClosedXML.Excel;
using Microsoft.VisualStudio.TestTools.UnitTesting; 
namespace EduShopSeleniumTest.Helpers
{
    public static class ExcelHelper
    {
        public static IEnumerable<object[]> ReadSheet(string filePath, string sheetName)
        {
            using var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheet(sheetName);
            var rows = worksheet.RangeUsed().RowsUsed().Skip(1); // Skip header row

            foreach (var row in rows)
            {
                var cellValues = row.Cells().Select(c => (object)c.GetValue<string>().Trim()).ToArray();
                yield return cellValues;
            }
        }
    }
}

