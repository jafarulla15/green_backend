//using Common.EntityModels;
//using Common.Models;
//using Common.Repository;
//using Common.ViewModels;
//using CommonBLL;
//using Examination.Common;
//using Newtonsoft.Json;

//namespace Examination.BLL
//{
//    public class ExaminerDetailsBLL
//    {
//        private readonly IRepository<ExaminerDetails> examinerDetailsRepository;
//        public ExaminerDetailsBLL(IRepository<ExaminerDetails> examinerDetailsRepository)
//        {
//            this.examinerDetailsRepository = examinerDetailsRepository;
//        }
//        public async Task<ResponseMessage> CreateExaminerDetails(ExaminerDetailsViewModel model,
//            ResponseMessage response, UserAuthorization token)
//        {
//            try
//            {
//                long id = await IdGenerator.GenerateChildClassIdAsync<ExaminerDetails>
//                    (await examinerDetailsRepository.GetAsync());
//                ExaminerDetails examinerDetails = new ExaminerDetails();
//                examinerDetails.Id = id + 1;
//                examinerDetails.Status = (byte)Status.Active;
//                (examinerDetails, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ExaminerDetails>("Create", examinerDetails, token);
//                ExaminerDetails result = await examinerDetailsRepository.AddAsync(examinerDetails);
//                if (result != null)
//                {
//                    response.ResponseObj = result;
//                    response.Message = "Examiner Details Created Successfully";
//                    response.StatusCode = (byte)StatusCode.Success;
//                }
//            }
//            catch (Exception e)
//            {
//                response.Message = "Failed To Create Examiner Details! Please try again...";
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> UpdateExaminerDetails(ExaminerDetailsViewModel model,
//            ResponseMessage response, UserAuthorization token)
//        {
//            try
//            {
//                ExaminerDetails examinerDetails = await examinerDetailsRepository.GetAsync((long)model.Id);
//                if (examinerDetails != null)
//                {
//                    ExaminerDetails result = await examinerDetailsRepository.UpdateAsync(examinerDetails);
//                    response.ResponseObj = result;
//                    response.Message = "Examiner Details Updated Successfully";
//                    response.StatusCode = (byte)StatusCode.Success;
//                }
//                else
//                {
//                    response.Message = "Not found any data";
//                    response.StatusCode = (byte)StatusCode.NotFound;
//                }
//            }
//            catch (Exception e)
//            {
//                response.Message = "Failed To Update Examiner Details Please try again...";
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> DeleteExaminerDetails(RequestMessage request, ResponseMessage response,
//            UserAuthorization token)
//        {
//            try
//            {
//                long id = JsonConvert.DeserializeObject<long>(request.Content);
//                if (id > 0)
//                {
//                    ExaminerDetails examinerDetails = await examinerDetailsRepository.GetAsync(id);
//                    if (examinerDetails != null)
//                    {
//                        await examinerDetailsRepository.DeleteAsync(examinerDetails);
//                        response.Message = "Examiner Details Deleted Successfully";
//                        response.StatusCode = (byte)StatusCode.Success;
//                        response.ResponseObj = examinerDetails;
//                    }
//                    else
//                    {
//                        response.Message = "Not found any Examiner Details";
//                        response.StatusCode = (byte)StatusCode.NotFound;
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> SearchExaminerDetails(RequestMessage request,
//            ResponseMessage response, UserAuthorization token)
//        {
//            try
//            {
//                long id = JsonConvert.DeserializeObject<long>(request.Content);
//                if (id > 0)
//                {
//                    ExaminerDetails examinerDetails = await examinerDetailsRepository.GetAsync(id);
//                    if (examinerDetails != null)
//                    {
//                        response.StatusCode = (byte)StatusCode.Success;
//                        response.ResponseObj = examinerDetails;
//                    }
//                    else
//                    {
//                        response.Message = "Not found any data with id: " + id;
//                        response.StatusCode = (byte)StatusCode.NotFound;
//                    }
//                }
//                else
//                {
//                    List<ExaminerDetails> examinerDetails = await DataController.GetDataList<ExaminerDetails>(token);
//                    if (examinerDetails.Count > 0)
//                    {
//                        response.StatusCode = (byte)StatusCode.Success;
//                        response.ResponseObj = examinerDetails;
//                    }
//                    else
//                    {
//                        response.Message = "Not found any examiner";
//                        response.StatusCode = (byte)StatusCode.NotFound;
//                    }
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> searchExaminerDetailsForTable(ResponseMessage response,
//            UserAuthorization token)
//        {
//            try
//            {
//                List<ExaminerDetails> examinerDetails = await examinerDetailsRepository.GetAsync();
//                List<ExaminerDetailsTableDataViewModel> examinerDetailsTableDataViewModels = new List<ExaminerDetailsTableDataViewModel>();

//                if (examinerDetails.Count > 0)
//                {
//                    foreach (ExaminerDetails examinerDetail in examinerDetails)
//                    {
//                        ExaminerDetailsTableDataViewModel examinerDetailsTableDataViewModel = new ExaminerDetailsTableDataViewModel
//                        {
//                            Id = examinerDetail.Id,
//                            Status = examinerDetail.Status
//                        };
//                        examinerDetailsTableDataViewModels.Add(examinerDetailsTableDataViewModel);
//                    }
//                    response.ResponseObj = examinerDetailsTableDataViewModels;
//                    response.StatusCode = (byte)StatusCode.Success;
//                }
//                else
//                {
//                    response.StatusCode = (byte)StatusCode.NotFound;
//                    response.Message = "Not found any Examiner Details";
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
//            ResponseMessage response, UserAuthorization token)
//        {
//            try
//            {
//                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
//                if (id > 0)
//                {
//                    ExaminerDetails examinerDetails = await examinerDetailsRepository.GetAsync(id);

//                    if (examinerDetails != null && DataController.IsReturnable(examinerDetails, token))
//                    {
//                        ExaminerDetailsTableDataViewModel examinerDetailsTableDataViewModel = new ExaminerDetailsTableDataViewModel
//                        {
//                            Id = examinerDetails.Id,
//                            Status = examinerDetails.Status
//                        };
//                        response.ResponseObj = examinerDetailsTableDataViewModel;
//                        response.StatusCode = (byte)StatusCode.Success;
//                    }
//                }
//                else
//                {
//                    response.StatusCode = (byte)StatusCode.NotFound;
//                    response.Message = "Not found any Examiner Details";
//                }
//            }
//            catch (Exception e)
//            {
//                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
//            }
//            return response;
//        }
//    }
//}
