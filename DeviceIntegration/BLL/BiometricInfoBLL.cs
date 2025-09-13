using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using DeviceIntegration.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace DeviceIntegration.BLL
{
    public class BiometricInfoBLL
    {
        private readonly IRepository<BiometricInfo> biometricInfoRepository;
        private readonly IRepository<BiometricInfoDetails> biometricInfoDetailsRepository;

        public BiometricInfoBLL(IRepository<BiometricInfo> biometricInfoRepository, IRepository<BiometricInfoDetails> biometricInfoDetailsRepository)
        {
            this.biometricInfoRepository = biometricInfoRepository;
            this.biometricInfoDetailsRepository = biometricInfoDetailsRepository;
        }
        public async Task<ResponseMessage> CreateBiometricInfo(BiometricInfoViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<BiometricInfo>
                    (await biometricInfoRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                BiometricInfo biometricInfo = new BiometricInfo()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    BiometricInfoNo = codeAndId.No,
                    PersonTypeId = model.PersonTypeId,
                    PersonId = model.PersonId,
                    PersonName = model.PersonName,
                    CardNumber = model.CardNumber,
                    Password = model.Password,
                    Status = (byte)Status.Active
                };
                (biometricInfo, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<BiometricInfo>("Create", biometricInfo, token);
                BiometricInfo result = null;
                using (TransactionScope scope = new TransactionScope())
                {
                    result = await biometricInfoRepository.AddAsync(biometricInfo);
                    if (result != null && model.InfoDetails != null)
                    {
                        int i = 1;
                        List<BiometricInfoDetails> biometricInfoDetails = new List<BiometricInfoDetails>();
                        long detailsId = await IdGenerator.GenerateChildClassIdAsync(await biometricInfoDetailsRepository.GetAsync());
                        foreach (BiometricIinfoDetailsModel details in model.InfoDetails)
                        {
                            BiometricInfoDetails infoDetails = new BiometricInfoDetails()
                            {
                                Id = detailsId + i,
                                BiometricInfoId = result.Id,
                                FingerIndex = details.FingerIndex,
                                TempData = details.TempData
                            };
                            biometricInfoDetails.Add(infoDetails);
                            i++;
                        }
                    }
                    scope.Complete();
                    if (result != null)
                    {
                        response.ResponseObj = result;
                        response.Message = "Biometric Info Created Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Biometric Info! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateBiometricInfo(BiometricInfoViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                BiometricInfo biometricInfo = await biometricInfoRepository.GetAsync((long)model.Id);
                BiometricInfo oldBiometricInfo = HistoryDetector.CloneObject<BiometricInfo>(biometricInfo);
                if (biometricInfo != null)
                {
                    bool isChanges = false;
                    biometricInfo.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    biometricInfo.PersonTypeId = model.PersonTypeId;
                    biometricInfo.PersonId = model.PersonId;
                    biometricInfo.Password = model.Password;
                    biometricInfo.PersonName = model.PersonName;
                    biometricInfo.CardNumber = model.CardNumber;

                    biometricInfo = HistoryDetector.ObjectChangeDetector<BiometricInfo>
                        (oldBiometricInfo, biometricInfo, token, out isChanges);
                    if (isChanges)
                    {
                        BiometricInfo result = await biometricInfoRepository.UpdateAsync(biometricInfo);
                        response.ResponseObj = result;
                        response.Message = "Biometric Info Updated Successfully";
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
                response.Message = "Failed To Update Biometric Info Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteBiometricInfo(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    BiometricInfo biometricInfo = await biometricInfoRepository.GetAsync(id);
                    if (biometricInfo != null && DataController.IsReturnable(biometricInfo, token))
                    {
                        await biometricInfoRepository.DeleteAsync(biometricInfo);
                        response.Message = "Biometric Info Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = biometricInfo;
                    }
                    else
                    {
                        response.Message = "Not found any  Biometric Info";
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
        public async Task<ResponseMessage> SearchBiometricInfo(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    BiometricInfo biometricInfo = await biometricInfoRepository.GetAsync(id);
                    if (biometricInfo != null && DataController.IsReturnable(biometricInfo, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = biometricInfo;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<BiometricInfo> employeeBiometrics = await DataController.GetDataList<BiometricInfo>(token);
                    if (employeeBiometrics.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = employeeBiometrics;
                    }
                    else
                    {
                        response.Message = "Not found any Biometric Info";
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

        public async Task<ResponseMessage> searchBiometricInfoForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<BiometricInfo> biometricInfos, long count) = await TableDataProvider.GetTableData2<BiometricInfo>(request.Content, token);
                if (biometricInfos.Count > 0)
                {
                    List<BiometricInfoDetailsViewModel> biometricInfoDetailsViewModels = new List<BiometricInfoDetailsViewModel>();

                    foreach (BiometricInfo biometricInfo in biometricInfos)
                    {
                        BiometricInfoDetailsViewModel biometricInfoDetailsViewModel = new BiometricInfoDetailsViewModel
                        {
                            Id = biometricInfo.Id,
                            BiometricInfoNo = biometricInfo.BiometricInfoNo,
                            PersonId = biometricInfo.PersonId,
                            PersonName = biometricInfo.PersonName,
                            PersonTypeId = biometricInfo.PersonTypeId,
                            CardNumber = biometricInfo.CardNumber,
                            Status = biometricInfo.Status,
                            InstituteId = biometricInfo.InstituteId,
                            CampusId = biometricInfo.CampusId,
                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(biometricInfo.PersonTypeId),
                            Actions = HistoryDetector.GetActionPerformer(biometricInfo.ActionHistory),
                            StatusName = Formater.GetEnumValueDescription<Status>(biometricInfo.Status)
                        };
                        biometricInfoDetailsViewModels.Add(biometricInfoDetailsViewModel);
                    }
                    response.ResponseObj = new
                    {
                        data = biometricInfoDetailsViewModels,
                        numberOfRow = count,
                        statusVal = TableDataProvider.GetAllStatusWithValue<Status, BiometricInfo>(request.Content, "Status", token),
                        personTypeVal = TableDataProvider.GetAllStatusWithValue<PersonType, BiometricInfo>(request.Content, "PersonTypeId", token)
                    };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Biometric Info";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    BiometricInfo biometricInfo = await biometricInfoRepository.GetAsync(id);

                    if (biometricInfo != null)
                    {
                        BiometricInfoDetailsViewModel classNameViewModel = new BiometricInfoDetailsViewModel
                        {
                            Id = biometricInfo.Id,
                            BiometricInfoNo = biometricInfo.BiometricInfoNo,
                            PersonId = biometricInfo.PersonId,
                            PersonName = biometricInfo.PersonName,
                            PersonTypeId = biometricInfo.PersonTypeId,
                            CardNumber = biometricInfo.CardNumber,
                            Status = biometricInfo.Status,
                            InstituteId = biometricInfo.InstituteId,
                            CampusId = biometricInfo.CampusId,
                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(biometricInfo.PersonTypeId),
                            StatusName = Formater.GetEnumValueDescription<Status>(biometricInfo.Status),
                            ActionHistory = await HistoryDetector.GetHistory(biometricInfo.ActionHistory, accessToken),
                        };
                        response.ResponseObj = classNameViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Biometric Info";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GetAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                byte typeId = JsonConvert.DeserializeObject<byte>(requestObject.Content);
                if (typeId > 0)
                {
                    List<PersonViewModel> personViewModels = new List<PersonViewModel>();
                    switch (typeId)
                    {
                        case (byte)PersonType.Employee:
                            {
                                List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                                foreach (Employee employee in employees)
                                {
                                    PersonViewModel personViewModel = new PersonViewModel
                                    {
                                        Id = employee.Id,
                                        Name = employee.EmployeeName
                                    };
                                    personViewModels.Add(personViewModel);
                                }
                                break;
                            }
                        case (byte)PersonType.Student:
                            {
                                List<Student> students = await ApiHelper.ApiPostAsync<List<Student>>("0", "Student/search", accessToken);
                                foreach (Student student in students)
                                {
                                    PersonViewModel personViewModel = new PersonViewModel
                                    {
                                        Id = student.Id,
                                        Name = student.StudentName
                                    };
                                    personViewModels.Add(personViewModel);
                                }
                                break;
                            }
                        default:
                            break;
                    }
                    response.ResponseObj = personViewModels;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Person";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
