using ClosedXML.Excel;

namespace EduShopSeleniumTest.Helpers
{
    public static class ExcelHelper
    {
        public static IEnumerable<object[]> ReadSheet(string filePath, string sheetName)
        {
            using var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheet(sheetName);
            var range =
                worksheet.RangeUsed()
                ?? throw new InvalidOperationException(
                    $"Worksheet '{sheetName}' in '{filePath}' is empty."
                );

            int columnCount = range.ColumnCount();
            int firstColumn = range.FirstColumn().ColumnNumber();
            var rows = range.RowsUsed().Skip(1); // Skip header row

            foreach (var row in rows)
            {
                var cellValues = new object[columnCount];
                bool allEmpty = true;

                for (int i = 0; i < columnCount; i++)
                {
                    string val = row.Cell(firstColumn + i).GetValue<string>().Trim('\r', '\n');
                    cellValues[i] = val;
                    if (!string.IsNullOrEmpty(val))
                    {
                        allEmpty = false;
                    }
                }

                if (!allEmpty)
                {
                    yield return cellValues;
                }
            }
        }
    }
}
