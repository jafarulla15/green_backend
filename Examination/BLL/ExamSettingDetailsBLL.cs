using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace Examination.BLL
{
    public class ExamSettingDetailsBLL
    {
        private readonly IRepository<ExamSettingDetails> examSettingDetailsRepository;
        public ExamSettingDetailsBLL(IRepository<ExamSettingDetails> examSettingDetailsRepository)
        {
            this.examSettingDetailsRepository = examSettingDetailsRepository;
        }
        public async Task<ResponseMessage> CreateExamSettingDetails(ExamSettingDetailsViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = await IdGenerator.GenerateChildClassIdAsync<ExamSettingDetails>
                    (await examSettingDetailsRepository.GetAsync());
                ExamSettingDetails examSettingDetails = new ExamSettingDetails()
                {
                    Id = id + 1,
                    ClassSubjectId = model.ClassSubjectId,
                    ExamSettingId = model.ExamSettingId,
                    ObjExamScheduleAndMark = model.ExamScheduleAndMark,
                    FullMark = model.FullMark,
                    Status = (byte)Status.Active
                };
                ExamSettingDetails result = await examSettingDetailsRepository.AddAsync(examSettingDetails);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Exam Setting Details Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Exam Setting Details! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateExamSettingDetails(ExamSettingDetailsViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ExamSettingDetails examSettingDetails = await examSettingDetailsRepository.GetAsync(model.Id);
                if (examSettingDetails != null)
                {
                    examSettingDetails.ObjExamScheduleAndMark = model.ExamScheduleAndMark;
                    examSettingDetails.FullMark = model.FullMark;

                    ExamSettingDetails result = await examSettingDetailsRepository.UpdateAsync(examSettingDetails);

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
                    ExamSettingDetails examSettingDetails = await examSettingDetailsRepository.GetAsync(id);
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
                    IEnumerable<ExamSettingDetails> examSettingDetails = await examSettingDetailsRepository.GetAsync();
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
    }
}
