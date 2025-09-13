using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using HumanResource.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace HumanResource.BLL
{
    public class EmployeeEduQualBLL
    {
        private readonly IRepository<EmployeeEduQual> employeeEduQualRepository;
        private readonly IRepository<Employee> employeeRepository;
        public EmployeeEduQualBLL(IRepository<EmployeeEduQual> employeeEduQualRepository,
            IRepository<Employee> employeeRepository)
        {
            this.employeeEduQualRepository = employeeEduQualRepository;
            this.employeeRepository = employeeRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeEduQual(List<EmployeeEduQualViewModel> models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models != null)
                {
                    long id = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<EmployeeEduQual>
                        (await employeeEduQualRepository.GetAsync()));
                    List<EmployeeEduQual> employeeEduQuals = new List<EmployeeEduQual>();
                    foreach (EmployeeEduQualViewModel model in models)
                    {
                        EmployeeEduQual employeeEduQual = new EmployeeEduQual()
                        {
                            Id = id + 1,
                            BordorUniversity = model.BordorUniversity,
                            EmployeeId = (long)model.EmployeeId,
                            ExamName = model.ExamName,
                            PassingYear = model.PassingYear,
                            RegistrationNo = model.RegistrationNo,
                            Result = model.Result,
                            ResultCgpa = model.ResultCgpa,
                            Gpascale = model.Gpascale,
                            RollNo = model.RollNo,
                            Status = (byte)EmployeeStatus.Drafted,
                            SubjectName = model.SubjectName
                        };
                        id++;
                        employeeEduQuals.Add(employeeEduQual);
                    }
                    if (employeeEduQuals.Count > 0)
                    {
                        List<EmployeeEduQual> result = await employeeEduQualRepository.AddRangeAsync(employeeEduQuals);
                        if (result.Count > 0)
                        {
                            List<EmployeeEduQualViewModel> employeeEduQualViewModels = new List<EmployeeEduQualViewModel>();
                            foreach (var item in result)
                            {
                                employeeEduQualViewModels.Add(AsignDataToEmployeeEduQualViewModel(item));
                            }
                            response.ResponseObj = employeeEduQualViewModels;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Employee Educational qualification! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeEduQuaByEmployeeId(List<EmployeeEduQualViewModel> models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models != null)
                {
                    if (models.Count > 0)
                    {
                        List<EmployeeEduQual> allEduQual = await employeeEduQualRepository.FilterListAsync(x =>
                            x.EmployeeId == models.First().EmployeeId);
                        List<EmployeeEduQual> updateEduQual = new List<EmployeeEduQual>();
                        List<EmployeeEduQual> addEduQual = new List<EmployeeEduQual>();
                        long id = Convert.ToInt64(await IdGenerator.GenerateChildClassIdAsync<EmployeeEduQual>
                            (await employeeEduQualRepository.GetAsync()));
                        foreach (EmployeeEduQualViewModel model in models)
                        {
                            if (model.EduQualId > 0)
                            {
                                long boardId;
                                EmployeeEduQual employeeEduQual = await employeeEduQualRepository.GetAsync(model.EduQualId);
                                if (employeeEduQual != null)
                                {
                                    allEduQual.Remove(employeeEduQual);
                                    employeeEduQual.BordorUniversity = long.TryParse(model.BordorUniversity, out boardId) && boardId == 0 ?
                                        model.OtherBoardUniversity : model.BordorUniversity;
                                    employeeEduQual.EmployeeId = (long)model.EmployeeId;
                                    employeeEduQual.ExamName = model.ExamName;
                                    employeeEduQual.PassingYear = model.PassingYear;
                                    employeeEduQual.RegistrationNo = model.RegistrationNo;
                                    employeeEduQual.Result = model.Result;
                                    employeeEduQual.Gpascale = model.Gpascale;
                                    employeeEduQual.ResultCgpa = model.ResultCgpa;
                                    employeeEduQual.RollNo = model.RollNo;
                                    employeeEduQual.SubjectName = model.SubjectName;
                                    employeeEduQual.UpdatedBy = token.UserID;
                                    employeeEduQual.UpdatedDate = DateTime.UtcNow;
                                    updateEduQual.Add(employeeEduQual);
                                }
                            }
                            else
                            {
                                EmployeeEduQual addDataEduQual = new EmployeeEduQual()
                                {
                                    Id = id + 1,
                                    BordorUniversity = model.BordorUniversity,
                                    EmployeeId = (long)model.EmployeeId,
                                    ExamName = model.ExamName,
                                    PassingYear = model.PassingYear,
                                    RegistrationNo = model.RegistrationNo,
                                    Result = model.Result,
                                    ResultCgpa = model.ResultCgpa,
                                    Gpascale = model.Gpascale,
                                    RollNo = model.RollNo,
                                    Status = (byte)EmployeeStatus.Drafted,
                                    SubjectName = model.SubjectName
                                };
                                addEduQual.Add(addDataEduQual);
                                id++;
                            }
                        }
                        using (var transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            var result = await employeeEduQualRepository.UpdateRangeAsync(updateEduQual);
                            await employeeEduQualRepository.DeleteRangeAsync(allEduQual);
                            result.AddRange(await employeeEduQualRepository.AddRangeAsync(addEduQual));
                            List<EmployeeEduQualViewModel> employeeEduQualViewModels = new List<EmployeeEduQualViewModel>();
                            foreach (var item in result)
                            {
                                employeeEduQualViewModels.Add(AsignDataToEmployeeEduQualViewModel(item));
                            }
                            transactionScope.Complete();
                            response.ResponseObj = employeeEduQualViewModels;
                        }
                    }
                }

            }
            catch (Exception e)
            {
                response.Message = "Failed To Updated Employee Educational Qualification! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeEduQual(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    EmployeeEduQual employeeEduQual = await employeeEduQualRepository.GetAsync(id);
                    if (employeeEduQual != null && DataController.IsReturnable(employeeEduQual, token))
                    {
                        Employee employee = await employeeRepository.GetAsync(employeeEduQual.EmployeeId);
                        if (DataController.IsReturnable(employee, token))
                        {
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = employeeEduQual;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchEmployeeEduQualByEmployeeId(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    Employee employee = await employeeRepository.GetAsync(id);
                    if (employee != null && DataController.IsReturnable(employee, token))
                    {
                        var employeeEduQuals = await employeeEduQualRepository.FilterListAsync(x => x.EmployeeId == id);
                        List<EmployeeEduQualViewModel> employeeEduQualViewModels = new List<EmployeeEduQualViewModel>();
                        foreach (EmployeeEduQual employeeEduQual in employeeEduQuals)
                        {
                            employeeEduQualViewModels.Add(AsignDataToEmployeeEduQualViewModel(employeeEduQual));
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeEduQualViewModels;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public EmployeeEduQualViewModel AsignDataToEmployeeEduQualViewModel(EmployeeEduQual employeeEduQual)
        {
            long boardId;
            EmployeeEduQualViewModel EemployeeEduQualViewModel = new EmployeeEduQualViewModel
            {
                BordorUniversity = long.TryParse(employeeEduQual.BordorUniversity, out boardId) ? employeeEduQual.BordorUniversity : "0",
                EduQualId = employeeEduQual.Id,
                EmployeeId = employeeEduQual.EmployeeId,
                ExamName = employeeEduQual.ExamName,
                PassingYear = employeeEduQual.PassingYear.ToString(),
                RegistrationNo = employeeEduQual.RegistrationNo,
                Result = employeeEduQual.Result,
                Gpascale = employeeEduQual.Gpascale,
                ResultCgpa = employeeEduQual.ResultCgpa,
                RollNo = employeeEduQual.RollNo,
                Status = employeeEduQual.Status,
                SubjectName = employeeEduQual.SubjectName,
                OtherBoardUniversity = employeeEduQual.BordorUniversity
            };
            return EemployeeEduQualViewModel;
        }
    }
}
