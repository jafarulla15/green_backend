using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using Newtonsoft.Json;
using System.Transactions;

namespace Examination.BLL
{
    public class ExamineSettingDetailsBLL
    {
        private readonly IRepository<Examiner> examinerRepository;
        private readonly IRepository<ExamineSettingDetails> examineSettingDetailsRepository;

        public ExamineSettingDetailsBLL(IRepository<Examiner> examinerRepository, IRepository<ExamineSettingDetails> examineSettingDetailsRepository)
        {
            this.examinerRepository = examinerRepository;
            this.examineSettingDetailsRepository = examineSettingDetailsRepository;
        }
        public async Task<ResponseMessage> CreateExamineSettingDetails(List<ExamineSettingDetailsViewModel> models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models.Count > 0)
                {
                    long id = await IdGenerator.GenerateChildClassIdAsync<ExamineSettingDetails>
                        (await examineSettingDetailsRepository.GetAsync());
                    List<ExamineSettingDetails> examineSettingDetails = new List<ExamineSettingDetails>();
                    List<ExamineSettingDetails> examineSettingDetailsToUpdate = new List<ExamineSettingDetails>();
                    foreach (ExamineSettingDetailsViewModel model in models)
                    {
                        if (model.Id > 0)
                        {
                            ExamineSettingDetails itemToUpdate = await examineSettingDetailsRepository.GetAsync(model.Id);
                            itemToUpdate.ClassSettingId = model.ClassNameId;
                            itemToUpdate.ExaminerId = model.ExaminerId;
                            itemToUpdate.ClassSubjectId = model.ClassSubjectId;
                            itemToUpdate.ExaminerTypeId = model.ExaminerTypeId;
                            examineSettingDetailsToUpdate.Add(itemToUpdate);
                        }
                        else
                        {
                            ExamineSettingDetails examSettingDetails = new ExamineSettingDetails()
                            {
                                Id = id + 1,
                                ClassSubjectId = model.ClassSubjectId,
                                ExamineSettingId = model.ExamineSettingId,
                                ClassSettingId = model.ClassNameId,
                                ExaminerId = model.ExaminerId,
                                ExaminerTypeId = model.ExaminerTypeId,
                                Status = (byte)Status.Active
                            };
                            id++;
                            examineSettingDetails.Add(examSettingDetails);
                        }
                    }
                    using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        List<ExamineSettingDetails> result = await
                            examineSettingDetailsRepository.AddRangeAsync(examineSettingDetails);
                        List<ExamineSettingDetails> result2 = await
                            examineSettingDetailsRepository.UpdateRangeAsync(examineSettingDetailsToUpdate);
                        if (result.Count() > 0 || result2.Count > 0)
                        {
                            transaction.Complete();
                            response.ResponseObj = result;
                            response.Message = "Examine Setting Details Created Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Exam Setting Details! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamineSettingDetails(ExamineSettingDetailsViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ExamineSettingDetails examSettingDetails = await examineSettingDetailsRepository.GetAsync((long)model.Id);
                if (examSettingDetails != null)
                {
                    examSettingDetails.ExaminerId = model.ExaminerId;
                    examSettingDetails.ClassSubjectId = model.ClassSubjectId;

                    ExamineSettingDetails result = await examineSettingDetailsRepository.UpdateAsync(examSettingDetails);

                    response.ResponseObj = result;
                    response.Message = "Exam Setting Details Updated Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.Message = "Not found any data";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Update Exam Setting Details Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchExamSettingDetails(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ExamineSettingDetails examSettingDetails = await examineSettingDetailsRepository.GetAsync(id);
                    if (examSettingDetails != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examSettingDetails;

                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    IEnumerable<ExamineSettingDetails> examSettingDetails = await examineSettingDetailsRepository.GetAsync();
                    if (examSettingDetails != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = examSettingDetails;
                    }
                    else
                    {
                        response.Message = "Not found any Exam Setting details";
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
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                ExamineSettingDetailsViewModel searchOption =
                    JsonConvert.DeserializeObject<ExamineSettingDetailsViewModel>(requestMessage.Content);
                List<Object> examinerType = new List<object>();
                var keys = Enum.GetValues(typeof(ExaminerType));
                foreach (var key in keys)
                {
                    Object listItem = new { name = Formater.GetEnumValueDescription<ExaminerType>((int)key), id = (int)key };
                    examinerType.Add(listItem);
                }
                List<Examiner> examiners = await examinerRepository.FilterListAsync(x =>
                x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                List<ExaminerTableDataViewModel> examinerTableDataViewModels = new List<ExaminerTableDataViewModel>();
                List<Employee> employees = await ApiHelper.ApiPostAsync<List<Employee>>("0", "Employee/search", accessToken);
                foreach (var item in examiners)
                {
                    ExaminerTableDataViewModel examinerTableDataViewModel = new ExaminerTableDataViewModel()
                    {
                        Id = item.Id,
                        ExaminerName = item.Name
                    };
                    examinerTableDataViewModels.Add(examinerTableDataViewModel);
                }
                List<ClassSubjectViewModel> classSubjectViewModels = new List<ClassSubjectViewModel>();

                List<ClassSubjectViewModel> classSubjects = await ApiHelper.ApiPostAsync<List<ClassSubjectViewModel>>("0", "ClassSubject/search", accessToken);
                classSubjects = classSubjects.FindAll(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.ClassSettingId == searchOption.ClassNameId && x.Status == (byte)Status.Active);
                foreach (var item in classSubjects)
                {
                    ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel()
                    {
                        Id = item.Id,
                        SubjectId = item.SubjectId,
                        SubjectName = item.SubjectName,
                        SubjectCode = item.SubjectCode
                    };
                    classSubjectViewModels.Add(classSubjectViewModel);
                }
                List<ExamineSettingDetails> examineSettingDetails = await examineSettingDetailsRepository.FilterListAsync(x =>
                x.ExamineSettingId == searchOption.ExamineSettingId && x.ClassSettingId == searchOption.ClassNameId);

                if (examineSettingDetails.Count > 0)
                {
                    List<ExamineSettingDetailsUpdateViewModel> examines = new List<ExamineSettingDetailsUpdateViewModel>();
                    foreach (var subject in classSubjectViewModels)
                    {
                        List<ExamineSettingDetails> details = examineSettingDetails.Where(x => x.ClassSubjectId == subject.SubjectId).ToList();
                        ExamineSettingDetailsUpdateViewModel examineSettingDetailsUpdateViewModel = new ExamineSettingDetailsUpdateViewModel()
                        {
                            ClassSubject = subject,
                            Examiners = examinerTableDataViewModels,
                            ExamineSettingDetails = details
                        };
                        examines.Add(examineSettingDetailsUpdateViewModel);
                    }
                    response.ResponseObj = new
                    {
                        UpdatedData = examines,
                        examiners = examinerTableDataViewModels,
                        examinerType = examinerType
                    };
                }
                else
                {
                    response.ResponseObj = new
                    {
                        classSubjects = classSubjectViewModels,
                        examiners = examinerTableDataViewModels,
                        examinerType = examinerType
                    };
                }
            }
            catch (Exception e)
            {

            }
            return response;
        }
    }
}
