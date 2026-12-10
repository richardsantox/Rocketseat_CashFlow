using CashFlow.Domain.Enums;
using CashFlow.Domain.Reports;
using CashFlow.Domain.Repositories.Expenses;
using ClosedXML.Excel;

namespace CashFlow.Application.UseCases.Expenses.Reports.Excel;

public class GenerateExpensesReportExcelUseCase : IGenerateExpensesReportExcelUseCase
{
    private const string CURRENCY_SYMBOL = "€";
    private readonly IExpenseReadOnlyRespository _expenseRepository;

    public GenerateExpensesReportExcelUseCase(IExpenseReadOnlyRespository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    public async Task<byte[]> Exceute(DateOnly month)
    {
        var expenses = await _expenseRepository.FilterByMonth(month);

        if (expenses.Count == 0)
            return [];

        using var workbook = new XLWorkbook();

        workbook.Author = "Richard S."; 
        workbook.Style.Font.FontSize = 12;
        workbook.Style.Font.FontName = "Times New Roman";

        var worksheet = workbook.Worksheets.Add($"Relatório {month.ToString("Y")}");

        InsertHeader(worksheet);

        var raw = 2;
        foreach (var expense in expenses)
        {
            worksheet.Cell($"A{raw}").Value = expense.Title;
            worksheet.Cell($"B{raw}").Value = expense.Date;
            worksheet.Cell($"C{raw}").Value = ConvertPaymentTypeToString(expense.PaymentType);

            worksheet.Cell($"D{raw}").Value = expense.Amount;
            worksheet.Cell($"D{raw}").Style.NumberFormat.Format = $"- {CURRENCY_SYMBOL} #,##0.00";

            worksheet.Cell($"E{raw}").Value = expense.Description;

            raw++;
        }

        worksheet.Columns().AdjustToContents();

        var file = new MemoryStream();
        workbook.SaveAs(file);

        return file.ToArray();
    }

    private void InsertHeader(IXLWorksheet worksheet)
    {
        worksheet.Cell("A1").Value = ResourceReportGenarationMessages.TITLE;
        worksheet.Cell("B1").Value = ResourceReportGenarationMessages.DATE;
        worksheet.Cell("C1").Value = ResourceReportGenarationMessages.PAYMENT_TYPE;
        worksheet.Cell("D1").Value = ResourceReportGenarationMessages.AMOUNT;
        worksheet.Cell("E1").Value = ResourceReportGenarationMessages.DESCRIPTION;

        worksheet.Cells("A1:E1").Style.Font.Bold = true;
        worksheet.Cells("A1:E1").Style.Fill.BackgroundColor = XLColor.FromHtml("#F5C2B6");

        worksheet.Cell("A1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        worksheet.Cell("B1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        worksheet.Cell("C1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        worksheet.Cell("E1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        worksheet.Cell("D1").Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
    }

    private string ConvertPaymentTypeToString(PaymentType paymentType)
    {
        return paymentType switch
        {
            PaymentType.Cash => ResourceReportGenarationMessages.CASH,
            PaymentType.DebitCard => ResourceReportGenarationMessages.DEBIT_CARD,
            PaymentType.CreditCard => ResourceReportGenarationMessages.CREDIT_CARD,
            PaymentType.EletronicTransfer => ResourceReportGenarationMessages.ELETRONIC_TRANSFER,
            _ => throw new ArgumentOutOfRangeException(nameof(paymentType), paymentType, null)
        };
    }
}
