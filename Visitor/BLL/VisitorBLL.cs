using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;
using Visitor.Common;

namespace Visitor.BLL
{
    public class VisitorBLL
    {
        private readonly IRepository<Visitors> visitorRepository;
        public VisitorBLL(IRepository<Visitors> visitorRepository)
        {
            this.visitorRepository = visitorRepository;
        }
        public async Task<ResponseMessage> CreateVisitor(VisitorViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<Visitors>
                    (await visitorRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                Visitors visitor = new Visitors();
                visitor.Id = codeAndId.Id + 1;
                visitor.InstituteId = token.InstituteID;
                visitor.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                visitor.VisitorsNo = codeAndId.No;
                visitor.Name = model.Name;
                visitor.FatherName = model.FatherName;
                visitor.MobileNo = model.MobileNo;
                visitor.Address = model.Address;
                visitor.NidNumber = model.NidNumber;
                visitor.BirthCertificateNo = model.BirthCertificateNo;
                visitor.DateOfBirth = model.DateOfBirth;
                visitor.Picture = model.FileName != null && model.File != null ? FileUploader.UploadFileToCDrive(model.File, "VisitorImages", model.FileName) : null;
                visitor.NIDOrBCImage = model.DocFile != null && model.DocFileName != null ? FileUploader.UploadFileToCDrive(model.DocFile, "VisitorImages", model.DocFileName) : null;
                visitor.Status = (byte)VisitorStatus.Saved;
                (visitor, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Visitors>("Create", visitor, token);
                Visitors result = await visitorRepository.AddAsync(visitor);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Visitor Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Visitor! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateVisitor(VisitorViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                Visitors visitor = await visitorRepository.GetAsync((long)model.Id);
                Visitors oldVisitor = HistoryDetector.CloneObject<Visitors>(visitor);
                if (visitor != null)
                {
                    bool isChanges = false;

                    visitor.Status = model.Status > 0 ? (byte)model.Status : visitor.Status;
                    if (!String.IsNullOrEmpty(model.ActionName))
                    {
                        isChanges = true;
                        (visitor, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<Visitors>(model.ActionName, visitor, token);
                    }
                    else
                    {
                        visitor.Name = model.Name;
                        visitor.FatherName = model.FatherName;
                        visitor.MobileNo = model.MobileNo;
                        visitor.Address = model.Address;
                        visitor.NidNumber = model.NidNumber;
                        visitor.BirthCertificateNo = model.BirthCertificateNo;
                        visitor.DateOfBirth = model.DateOfBirth;
                        visitor.Picture = model.FileName != null && model.File != null ? FileUploader.UploadFileToCDrive(model.File, "VisitorImages", model.FileName) : null;
                        visitor.NIDOrBCImage = model.DocFile != null && model.DocFileName != null ? FileUploader.UploadFileToCDrive(model.DocFile, "VisitorImages", model.DocFileName) : null;

                        HistoryDetector.ObjectChangeDetector<Visitors>(oldVisitor, visitor, token, out isChanges);
                    }
                    if (isChanges)
                    {
                        Visitors result = await visitorRepository.UpdateAsync(visitor);
                        response.ResponseObj = AssaingVisitorToViewModel(result);
                        response.Message = "Visitor Updated Successfully";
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
                response.Message = "Failed To Update Visitor Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchVisitor(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    Visitors visitor = await visitorRepository.GetAsync(id);
                    if (visitor != null && DataController.IsReturnable(visitor, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        VisitorDetailsViewModel visitorDetailsViewModel = new VisitorDetailsViewModel
                        {
                            Id = visitor.Id,
                            Name = visitor.Name,
                            FatherName = visitor.FatherName,
                            MobileNo = visitor.MobileNo,
                            Address = visitor.Address,
                            NidNumber = visitor.NidNumber,
                            BirthCertificateNo = visitor.BirthCertificateNo,
                            DateOfBirth = visitor.DateOfBirth,
                            Status = visitor.Status,
                            File = ImageConverter.ConvertToBase64FormCDrive("VisitorImages", visitor.Picture),
                            FileName = visitor.Picture,
                            DocFile = visitor.NIDOrBCImage != null ? ImageConverter.ConvertToBase64FormCDrive("VisitorImages", visitor.NIDOrBCImage) : null,
                            DocFileName = visitor.NIDOrBCImage
                        };
                        response.ResponseObj = visitorDetailsViewModel;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<Visitors> visitors = await DataController.GetDataList<Visitors>(token);
                    if (visitors.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = visitors;
                    }
                    else
                    {
                        response.Message = "Not found any Visitor";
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
        public async Task<ResponseMessage> DeleteVisitor(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    Visitors visitor = await visitorRepository.GetAsync(id);
                    if (visitor != null)
                    {
                        await visitorRepository.DeleteAsync(visitor);
                        response.Message = "Visitor Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = visitor;
                    }
                    else
                    {
                        response.Message = "Not found any visitor";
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
        public async Task<ResponseMessage> SearchVisitorForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<VisitorDetailsViewModel> visitorDetailsViewModels = new List<VisitorDetailsViewModel>();
                (List<Visitors> visitors, long count) = await TableDataProvider.GetTableData2<Visitors>(request.Content, token);
                if (visitors.Count > 0)
                {
                    foreach (Visitors visitor in visitors)
                    {
                        VisitorDetailsViewModel visitorDetailsViewModel = new VisitorDetailsViewModel
                        {
                            Id = visitor.Id,
                            VisitorsNo = visitor.VisitorsNo,
                            Name = visitor.Name,
                            MobileNo = visitor.MobileNo,
                            Status = visitor.Status,
                            DateOfBirth = visitor.DateOfBirth,
                            DateOfBirthString = Formater.FormatDateddMMyyyy(visitor.DateOfBirth),
                            NidNumber = visitor.NidNumber,
                            BirthCertificateNo = visitor.BirthCertificateNo,
                            StatusName = Formater.GetEnumValueDescription<VisitorStatus>(visitor.Status),
                            Actions = HistoryDetector.GetActionPerformer(visitor.ActionHistory),
                            CreatedBy = visitor.ObjActionHistory.CreatedBy
                        };
                        visitorDetailsViewModels.Add(visitorDetailsViewModel);
                    }
                    response.StatusCode = (byte)StatusCode.Success;
                }
                response.ResponseObj = new
                {
                    data = visitorDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<VisitorStatus, Visitors>(request.Content, "Status", token)
                };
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
                if (id > 0)
                {
                    Visitors visitor = await visitorRepository.GetAsync(id);

                    if (visitor != null && DataController.IsReturnable(visitor, token))
                    {
                        VisitorDetailsViewModel visitorDetailsViewModel = new VisitorDetailsViewModel
                        {
                            Id = visitor.Id,
                            VisitorsNo = visitor.VisitorsNo,
                            Name = visitor.Name,
                            MobileNo = visitor.MobileNo,
                            FatherName = visitor.FatherName,
                            DateOfBirth = visitor.DateOfBirth,
                            NidNumber = visitor.NidNumber,
                            BirthCertificateNo = visitor.BirthCertificateNo,
                            Status = visitor.Status,
                            ActionHistory = await HistoryDetector.GetHistory(visitor.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<VisitorStatus>(visitor.Status)
                        };
                        response.ResponseObj = visitorDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Visitor";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public VisitorDetailsViewModel AssaingVisitorToViewModel(Visitors visitor)
        {
            VisitorDetailsViewModel visitorDetailsViewModel = new VisitorDetailsViewModel
            {
                Id = visitor.Id,
                VisitorsNo = visitor.VisitorsNo,
                Name = visitor.Name,
                MobileNo = visitor.MobileNo,
                FatherName = visitor.FatherName,
                DateOfBirth = visitor.DateOfBirth,
                NidNumber = visitor.NidNumber,
                BirthCertificateNo = visitor.BirthCertificateNo,
                Status = visitor.Status,
                StatusName = Formater.GetEnumValueDescription<VisitorStatus>(visitor.Status),
                Actions = HistoryDetector.GetActionPerformer(visitor.ActionHistory),
                CreatedBy = visitor.ObjActionHistory.CreatedBy,
                PictureView = ImageConverter.ConvertToBase64FormCDrive("VisitorImages", visitor.Picture),
                DocPreview = ImageConverter.ConvertToBase64FormCDrive("VisitorImages", visitor.NIDOrBCImage)
            };
            return visitorDetailsViewModel;
        }
    }
}
