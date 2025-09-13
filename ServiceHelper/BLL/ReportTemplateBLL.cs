using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using ServiceHelper.Common;

namespace ServiceHelper.BLL
{
    public class ReportTemplateBLL
    {
        private readonly IRepository<ReportTemplate> reportTemplateRepository;
        private readonly IRepository<Campus> campusRepository;
        private readonly IRepository<Institute> instituteRepository;
        public ReportTemplateBLL(IRepository<ReportTemplate> reportTemplateRepository, IRepository<Campus> campusRepository,
            IRepository<Institute> instituteRepository)
        {
            this.reportTemplateRepository = reportTemplateRepository;
            this.campusRepository = campusRepository;
            this.instituteRepository = instituteRepository;
        }
        public async Task<ResponseMessage> CreateReportTemplate(ReportTemplateViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ReportTemplate result = null;
                string message = "";
                if (model.Id > 0)
                {
                    ReportTemplate reportTemplate = await reportTemplateRepository.GetAsync(model.Id);
                    if (reportTemplate != null)
                    {
                        reportTemplate.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                        reportTemplate.ReportId = model.ReportId;
                        reportTemplate.Html = model.Html;
                        reportTemplate.Css = model.Css;

                        result = await reportTemplateRepository.UpdateAsync(reportTemplate);
                        message = "Report Template Updated Successfully";
                    }
                }
                else
                {
                    CodeAndId codeAndId = await ServiceHelperIdGenerator.GenerateBaseClassIdAsync<ReportTemplate>
                        (await reportTemplateRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID);
                    ReportTemplate reportTemplate = new ReportTemplate
                    {
                        Id = codeAndId.Id + 1,
                        InstituteId = token.InstituteID,
                        CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                        Css = model.Css,
                        ReportTemplateNo = codeAndId.No,
                        Html = model.Html,
                        ReportId = model.ReportId,
                        Status = (byte)Status.Active
                    };
                    (reportTemplate, model.ActionName) = ServiceHelperHistoryDetector.DetectChangesOnRowAction<ReportTemplate>("Create", reportTemplate, token);
                    result = await reportTemplateRepository.AddAsync(reportTemplate);
                    message = "Report Template Created Successfully";
                }
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = message;
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create Report Template! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> searchForTable(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<ReportTemplate> reportTemplates, long count) = await TableDataProvider.GetTableData2<ReportTemplate>(request.Content, token);
                List<ReportTemplateDetailsViewModel> reportTemplateDetailsViewModels = new List<ReportTemplateDetailsViewModel>();
                if (reportTemplates.Count > 0)
                {
                    foreach (ReportTemplate reportTemplate in reportTemplates)
                    {
                        ReportTemplateDetailsViewModel reportTemplateDetailsViewModel = new ReportTemplateDetailsViewModel
                        {
                            Id = reportTemplate.Id,
                            CampusName = reportTemplate.CampusId > 0 ? campusRepository.Get(reportTemplate.CampusId).CampusName : "N/A",
                            InstituteName = reportTemplate.InstituteId > 0 ? instituteRepository.Get(reportTemplate.InstituteId).InstituteName : "N/A",
                            Css = reportTemplate.Css,
                            Html = reportTemplate.Html,
                            ReportName = Formater.GetEnumValueDescription<Reports>(reportTemplate.ReportId),
                            StatusName = Formater.GetEnumValueDescription<Status>(reportTemplate.Status),
                            Status = reportTemplate.Status,
                            ReportTemplateNo = reportTemplate.ReportTemplateNo
                        };
                        reportTemplateDetailsViewModels.Add(reportTemplateDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = reportTemplateDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, ReportTemplate>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteReportTemplate(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ReportTemplate reportTemplate = await reportTemplateRepository.GetAsync(id);
                    if (reportTemplate != null && DataController.IsReturnable(reportTemplate, token))
                    {
                        await reportTemplateRepository.DeleteAsync(reportTemplate);
                        response.Message = "Report Template Deleted Succesfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = reportTemplate;
                    }
                    else
                    {
                        response.Message = "Not found any report template";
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
        public async Task<ResponseMessage> SearchReportTemplate(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    ReportTemplate reportTemplate = await reportTemplateRepository.GetAsync(id);
                    if (reportTemplate != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = reportTemplate;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ReportTemplate> reportTemplates = await DataController.GetDataList<ReportTemplate>(token);
                    if (reportTemplates.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = reportTemplates;
                    }
                    else
                    {
                        response.Message = "Not found any Report Template";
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
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestMessage,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                var setting = new { id = 0, isUpdate = false };
                dynamic msg = JsonConvert.DeserializeObject(requestMessage.Content, setting.GetType());
                List<Object> list = new List<object>();

                var keys = Enum.GetValues(typeof(Reports));

                foreach (var key in keys)
                {
                    long id = (int)key;
                    ReportTemplate reportTemplate = await reportTemplateRepository.FilterOneAsync(x =>
                        x.ReportId == id && x.Status == (byte)Status.Active);
                    if (reportTemplate == null || (msg.isUpdate && reportTemplate.Id == msg.id))
                    {
                        var item = new { id = id, name = Formater.GetEnumValueDescription<Reports>((int)key) };
                        list.Add(item);
                    }
                }
                ReportTemplate upData = null;
                if (msg.id > 0)
                {
                    upData = await reportTemplateRepository.GetAsync((long)msg.id);
                }
                response.ResponseObj = new { reports = list, upData = upData };
            }
            catch (Exception e)
            {

            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ReportTemplate reportTemplate = await reportTemplateRepository.GetAsync(id);

                    if (reportTemplate != null)
                    {
                        ReportTemplateDetailsViewModel reportTemplateDetailsViewModel = new ReportTemplateDetailsViewModel
                        {
                            Id = reportTemplate.Id,
                            ReportTemplateNo = reportTemplate.ReportTemplateNo,
                            Css = reportTemplate.Css,
                            Html = reportTemplate.Html
                        };
                        response.ResponseObj = reportTemplateDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Report Template";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
    }
}
