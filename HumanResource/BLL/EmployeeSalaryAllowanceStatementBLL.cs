using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;

namespace HumanResource.BLL
{
    public class EmployeeSalaryAllowanceStatementBLL
    {
        private readonly IRepository<Employee> employeeRepository;
        private readonly EmployeeBLL employeeBLL;
        private readonly IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository;
        private readonly IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository;
        private readonly IRepository<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePaymentRepository;

        public EmployeeSalaryAllowanceStatementBLL(IRepository<Employee> employeeRepository, EmployeeBLL employeeBLL,
            IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository,
            IRepository<EmployeeAllowancePayable> employeeAllowancePayableRepository,
            IRepository<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePaymentRepository)
        {
            this.employeeRepository = employeeRepository;
            this.employeeBLL = employeeBLL;
            this.employeeSalaryPayableRepository = employeeSalaryPayableRepository;
            this.employeeAllowancePayableRepository = employeeAllowancePayableRepository;
            this.employeeSalaryAllowancePaymentRepository = employeeSalaryAllowancePaymentRepository;
        }
        public async Task<ResponseMessage> GetEmployeeSalaryStatement(EmployeeSalaryAllowanceStatementSearchVM model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                Employee employee = await employeeRepository.GetAsync(model.Id);
                if (employee != null && DataController.IsReturnable(employee, token))
                {
                    List<EmployeeSalaryPayable> employeeSalaryPayables = await employeeSalaryPayableRepository.FilterListAsync(x =>
                    x.EmployeeId == employee.Id && x.ApplicableFor.Date <= model.ToDate.Date);

                    List<EmployeeAllowancePayable> employeeAllowancePayables = await employeeAllowancePayableRepository.FilterListAsync(x =>
                    x.EmployeeId == employee.Id && x.ApplicableFor.Date <= model.ToDate.Date);

                    List<EmployeeSalaryAllowancePayment> employeeSalaryAllowancePayments = await employeeSalaryAllowancePaymentRepository
                         .FilterListAsync(x => x.EmployeeId == employee.Id && x.PaymentDate.Date <= model.ToDate.Date);

                    EmployeeSalaryAllowanceStatementViewModel salaryAllowanceStatementViewModel = new EmployeeSalaryAllowanceStatementViewModel();
                    List<SalaryAllowanceStatement> salaryAllowanceStatements = new List<SalaryAllowanceStatement>();

                    foreach (EmployeeSalaryPayable employeeSalaryPayable in employeeSalaryPayables)
                    {
                        SalaryAllowanceStatement salaryStatement = new SalaryAllowanceStatement
                        {
                            DateString = Formater.FormatDateddMMyyyy(employeeSalaryPayable.AppliedDate),
                            Date = employeeSalaryPayable.ApplicableFor,
                            Payable = employeeSalaryPayable.PayableAmount,
                            EmployeeId = employeeSalaryPayable.EmployeeId,
                            Paid = 0,
                            Instruments = employeeSalaryPayable.EmployeeSalaryPayableNo,
                            Particulars = "Payable as salary for " + Formater.GetMonthName(employeeSalaryPayable.ApplicableFor)
                            + "-" + employeeSalaryPayable.ApplicableFor.Year,
                        };
                        salaryAllowanceStatements.Add(salaryStatement);
                    }
                    foreach (EmployeeSalaryAllowancePayment employeeSalaryAllowancePayment in employeeSalaryAllowancePayments)
                    {
                        SalaryAllowanceStatement salaryStatement = new SalaryAllowanceStatement
                        {
                            DateString = Formater.FormatDateddMMyyyy(employeeSalaryAllowancePayment.PaymentDate),
                            Date = employeeSalaryAllowancePayment.PaymentDate,
                            Payable = 0,
                            EmployeeId = employeeSalaryAllowancePayment.EmployeeId,
                            Paid = employeeSalaryAllowancePayment.Amount,
                            Instruments = employeeSalaryAllowancePayment.EmployeeSalaryAllowancePaymentNo,
                            Particulars = "Paid as " + (employeeSalaryAllowancePayment.IsSalary ? "salary" : "allowance")
                        };
                        salaryAllowanceStatements.Add(salaryStatement);
                    }
                    RequestMessage requestMessage = new RequestMessage();
                    requestMessage.Content = JsonConvert.SerializeObject(employee.Id);
                    await employeeBLL.SearchDetails(requestMessage, response, token, accessToken);
                    salaryAllowanceStatementViewModel.EmployeeDetails = (EmployeeFullDetailsViewModel)response.ResponseObj;
                    foreach (EmployeeAllowancePayable employeeAllowancePayable in employeeAllowancePayables)
                    {
                        SalaryAllowanceStatement allowanceStatement = new SalaryAllowanceStatement
                        {
                            DateString = Formater.FormatDateddMMyyyy(employeeAllowancePayable.AppliedDate),
                            Date = employeeAllowancePayable.ApplicableFor,
                            Payable = employeeAllowancePayable.Amount,
                            EmployeeId = employeeAllowancePayable.EmployeeId,
                            Paid = 0,
                            Instruments = employeeAllowancePayable.EmployeeAllowancePayableNo,
                            Particulars = "Payable as allowance for " + Formater.GetMonthName(employeeAllowancePayable.ApplicableFor)
                            + "-" + employeeAllowancePayable.ApplicableFor.Year
                        };
                        salaryAllowanceStatements.Add(allowanceStatement);
                    }
                    var beforRecord = salaryAllowanceStatements.Where(x => x.Date.Date < model.FormDate.Date).ToList();
                    salaryAllowanceStatements = salaryAllowanceStatements.Where(x => x.Date.Date >= model.FormDate.Date)
                        .OrderBy(x => x.Date).ToList();
                    if (beforRecord.Count > 0)
                    {
                        SalaryAllowanceStatement allowanceStatement = new SalaryAllowanceStatement
                        {
                            DateString = beforRecord.LastOrDefault().DateString,
                            Date = beforRecord.LastOrDefault().Date,
                            Payable = beforRecord.Sum(x => x.Payable),
                            EmployeeId = beforRecord.FirstOrDefault().EmployeeId,
                            Paid = beforRecord.Sum(x => x.Paid),
                            Instruments = "N/A",
                            Particulars = "B/F",
                            Balance = beforRecord.Sum(x => x.Balance)
                        };
                        salaryAllowanceStatements.Insert(0, allowanceStatement);
                    }
                    if (salaryAllowanceStatements.Count > 0)
                    {
                        List<SalaryAllowanceStatement> result = new List<SalaryAllowanceStatement>();
                        foreach (var item in RunningTotal(salaryAllowanceStatements))
                        {
                            result.Add(item);
                        }
                        salaryAllowanceStatementViewModel.SalaryAllowanceStatements = result;
                    }
                    salaryAllowanceStatementViewModel.TotalPaid = salaryAllowanceStatementViewModel.SalaryAllowanceStatements.Sum(x => x.Paid);
                    salaryAllowanceStatementViewModel.TotalPayable = salaryAllowanceStatementViewModel.SalaryAllowanceStatements.Sum(x => x.Payable);
                    salaryAllowanceStatementViewModel.TotalBalance = salaryAllowanceStatementViewModel.TotalPayable - salaryAllowanceStatementViewModel.TotalPaid;
                    response.ResponseObj = salaryAllowanceStatementViewModel;
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.Failed;
                    response.Message = "Not found any Employee";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public IEnumerable<SalaryAllowanceStatement> RunningTotal(List<SalaryAllowanceStatement> salaryAllowanceStatements)
        {
            decimal runningTotal = 0;
            foreach (var salaryAllowanceStatement in salaryAllowanceStatements)
            {
                runningTotal = runningTotal + Convert.ToDecimal((salaryAllowanceStatement.Payable - salaryAllowanceStatement.Paid));
                salaryAllowanceStatement.Balance = runningTotal;
                yield return salaryAllowanceStatement;
            }
        }
    }
}
