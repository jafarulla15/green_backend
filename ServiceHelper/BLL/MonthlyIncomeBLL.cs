using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;

namespace ServiceHelper.BLL
{
    public class MonthlyIncomeBLL
    {
        private readonly IRepository<MonthlyIncome> monthlyIncomeRepository;
        private readonly IRepository<User> userRepository;
        private readonly IRepository<Institute> instituteRepository;
        private readonly IRepository<Campus> campusRepository;
        public MonthlyIncomeBLL(IRepository<MonthlyIncome> monthlyIncomeRepository, IRepository<User> userRepository,
            IRepository<Institute> instituteRepository, IRepository<Campus> campusRepository)
        {
            this.monthlyIncomeRepository = monthlyIncomeRepository;
            this.userRepository = userRepository;
            this.instituteRepository = instituteRepository;
            this.campusRepository = campusRepository;
        }
        public async Task<ResponseMessage> CreateMonthlyIncome(MonthlyIncomeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                CodeAndId codeAndId = await ServiceHelperIdGenerator.GenerateBaseClassIdAsync<MonthlyIncome>
                    (await monthlyIncomeRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                MonthlyIncome monthlyIncome = new MonthlyIncome();
                monthlyIncome.Id = codeAndId.Id + 1;
                monthlyIncome.InstituteId = token.InstituteID;
                monthlyIncome.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                monthlyIncome.MonthlyIncomeNo = codeAndId.No;
                monthlyIncome.IncomeFromRange = model.IncomeFromRange;
                monthlyIncome.IncomeToRange = model.IncomeToRange;
                monthlyIncome.Status = (byte)Status.Active;
                (monthlyIncome, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<MonthlyIncome>("Create", monthlyIncome, token);
                MonthlyIncome result = await monthlyIncomeRepository.AddAsync(monthlyIncome);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Monthly Income Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create Monthly Income! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateMonthlyIncome(MonthlyIncomeViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                MonthlyIncome monthlyIncome = await monthlyIncomeRepository.GetAsync((long)model.Id);
                MonthlyIncome oldMonthlyIncome = ServiceHelperHistoryDetector.CloneObject<MonthlyIncome>(monthlyIncome);
                if (monthlyIncome != null)
                {
                    monthlyIncome.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    monthlyIncome.IncomeFromRange = model.IncomeFromRange;
                    monthlyIncome.IncomeToRange = model.IncomeToRange;

                    monthlyIncome = ServiceHelperHistoryDetector.ObjectChangeDetector<MonthlyIncome>
                        (oldMonthlyIncome, monthlyIncome, token, out bool isChanges);
                    if (isChanges)
                    {
                        MonthlyIncome result = await monthlyIncomeRepository.UpdateAsync(monthlyIncome);
                        response.ResponseObj = result;
                        response.Message = "Monthly Income Updated Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Update Monthly Income Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteMonthlyIncome(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    MonthlyIncome monthlyIncome = await monthlyIncomeRepository.GetAsync(id);
                    if (monthlyIncome != null)
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<MonthlyIncome>
                            (monthlyIncome, "FatherIncome", "MotherIncome"))
                        {
                            await monthlyIncomeRepository.DeleteAsync(monthlyIncome);
                            response.Message = "Monthly Income Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = monthlyIncome;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Monthly Income";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchMonthlyIncome(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    MonthlyIncome monthlyIncome = await monthlyIncomeRepository.GetAsync(id);
                    if (monthlyIncome != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = monthlyIncome;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<MonthlyIncome> monthlyIncomes = await DataController.GetDataList<MonthlyIncome>(token);
                    if (monthlyIncomes.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = monthlyIncomes;
                    }
                    else
                    {
                        response.Message = "Not found any monthly income";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }

        public async Task<ResponseMessage> SearchMonthlyIncomeForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<MonthlyIncome> monthlyIncomes, long count) = await TableDataProvider.GetTableData2<MonthlyIncome>(request.Content, token);
                List<MonthlyIncomeDetailsViewModel> monthlyIncomeDetailsViewModels = new List<MonthlyIncomeDetailsViewModel>();
                if (monthlyIncomes.Count > 0)
                {
                    foreach (MonthlyIncome monthlyIncome in monthlyIncomes)
                    {
                        MonthlyIncomeDetailsViewModel monthlyIncomeDetailsViewModel = new MonthlyIncomeDetailsViewModel
                        {
                            Id = monthlyIncome.Id,
                            MonthlyIncomeNo = monthlyIncome.MonthlyIncomeNo,
                            IncomeFromRange = monthlyIncome.IncomeFromRange,
                            IncomeToRange = monthlyIncome.IncomeToRange,
                            InstituteId = monthlyIncome.InstituteId,
                            InstituteName = monthlyIncome.InstituteId > 0 ? instituteRepository.Get(monthlyIncome.InstituteId).InstituteName : null,
                            CampusName = monthlyIncome.CampusId > 0 ? campusRepository.Get(monthlyIncome.CampusId).CampusName : null,
                            CampusId = monthlyIncome.CampusId,
                            Status = monthlyIncome.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(monthlyIncome.Status),
                            IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(monthlyIncome, "FatherIncome", "MotherIncome")
                        };
                        monthlyIncomeDetailsViewModels.Add(monthlyIncomeDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = monthlyIncomeDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, MonthlyIncome>(request.Content, "Status", token),
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    MonthlyIncome monthlyIncome = await monthlyIncomeRepository.GetAsync(id);

                    if (monthlyIncome != null)
                    {
                        MonthlyIncomeDetailsViewModel monthlyIncomeDetailsViewModel = new MonthlyIncomeDetailsViewModel
                        {
                            Id = monthlyIncome.Id,
                            MonthlyIncomeNo = monthlyIncome.MonthlyIncomeNo,
                            IncomeFromRange = monthlyIncome.IncomeFromRange,
                            IncomeToRange = monthlyIncome.IncomeToRange,
                            ActionHistory = ServiceHelperHistoryDetector.GetHistory(monthlyIncome.ActionHistory, userRepository),
                            StatusName = Formater.GetEnumValueDescription<Status>(monthlyIncome.Status)
                        };
                        response.ResponseObj = monthlyIncomeDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Monthly Income";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public MonthlyIncomeViewModel AsignDataToMonthlyIncomeViewModel(MonthlyIncome monthlyIncome)
        {
            MonthlyIncomeViewModel monthlyIncomeViewModel = new MonthlyIncomeViewModel()
            {
                Id = monthlyIncome.Id,
                InstituteId = monthlyIncome.InstituteId,
                CampusId = monthlyIncome.CampusId,
                MonthlyIncomeNo = monthlyIncome.MonthlyIncomeNo,
                IncomeFromRange = monthlyIncome.IncomeFromRange,
                IncomeToRange = monthlyIncome.IncomeToRange,
                Status = monthlyIncome.Status
            };
            return monthlyIncomeViewModel;
        }
    }
}
