using CashFlow.Communication.Requests;

namespace CashFlow.Application.UseCases.Expenses.Update;

public interface IUpdateExepenseUseCase
{
    Task Execute(long id, RequestExpensesJson request);
}
