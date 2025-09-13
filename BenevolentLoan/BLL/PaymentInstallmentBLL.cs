using BenevolentLoan.Common;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace BenevolentLoan.BLL
{
    public class PaymentInstallmentBLL
    {
        private readonly IRepository<PaymentInstallment> installmentRepository;
        public PaymentInstallmentBLL(IRepository<PaymentInstallment> installmentRepository)
        {
            this.installmentRepository = installmentRepository;
        }
        public async Task<ResponseMessage> CreateInstallment(PaymentInstallmentViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<PaymentInstallment>
                    (await installmentRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                PaymentInstallment paymentInstallment = new PaymentInstallment()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    PaymentInstallmentNo = codeAndId.No,
                    ClientTypeId = model.ClientTypeId,
                    ClientId = model.ClientId,
                    ClientName = model.ClientName,
                    PayableId = model.PayableId,
                    TotalPayble = model.TotalPayble,
                    Installment = model.Installment,
                    Status = (byte)Status.Active
                };
                (paymentInstallment, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<PaymentInstallment>("Create", paymentInstallment, token);
                PaymentInstallment result = await installmentRepository.AddAsync(paymentInstallment);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Payment Installment Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
                response.Message = "Failed To Create Payment Installment! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateInstallment(PaymentInstallmentViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                PaymentInstallment paymentInstallment = await installmentRepository.GetAsync((long)model.Id);
                PaymentInstallment oldInstallment = HistoryDetector.CloneObject<PaymentInstallment>(paymentInstallment);
                if (paymentInstallment != null)
                {
                    bool isChanges = false;
                    paymentInstallment.ClientTypeId = model.ClientTypeId;
                    paymentInstallment.ClientName = model.ClientName;
                    paymentInstallment.ClientId = model.ClientId;
                    paymentInstallment.PayableId = model.PayableId;
                    paymentInstallment.TotalPayble = model.TotalPayble;
                    paymentInstallment.Installment = model.Installment;
                    paymentInstallment = HistoryDetector.ObjectChangeDetector<PaymentInstallment>
                        (oldInstallment, paymentInstallment, token, out isChanges);
                    if (isChanges)
                    {
                        PaymentInstallment result = await installmentRepository.UpdateAsync(paymentInstallment);
                        response.ResponseObj = result;
                        response.Message = "Payment Installment Updated Successfully";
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
                response.Message = "Failed To Update Payment Installment Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteInstallment(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    PaymentInstallment paymentInstallment = await installmentRepository.GetAsync(id);
                    if (paymentInstallment != null && DataController.IsReturnable(paymentInstallment, token))
                    {
                        await installmentRepository.DeleteAsync(paymentInstallment);
                        response.Message = "Payment Installment Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = paymentInstallment;
                    }
                    else
                    {
                        response.Message = "Not found any PaymentInstallment";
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
        public async Task<ResponseMessage> SearchInstallment(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    PaymentInstallment paymentInstallment = await installmentRepository.GetAsync(id);
                    if (paymentInstallment != null && DataController.IsReturnable(paymentInstallment, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = paymentInstallment;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<PaymentInstallment> paymentInstallments = await DataController.GetDataList<PaymentInstallment>(token);
                    if (paymentInstallments.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = paymentInstallments;
                    }
                    else
                    {
                        response.Message = "Not found any Payment Installment";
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

        public async Task<ResponseMessage> searchInstallmentForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                (List<PaymentInstallment> paymentInstallments, long count) = await TableDataProvider.GetTableData2<PaymentInstallment>(request.Content, token);
                if (paymentInstallments.Count > 0)
                {
                    List<InstallmentDetailsViewModel> installmentDetailsViewModels = new List<InstallmentDetailsViewModel>();

                    foreach (PaymentInstallment paymentInstallment in paymentInstallments)
                    {
                        List<InstallmentModel> installments = JsonConvert.DeserializeObject<List<InstallmentModel>>(paymentInstallment.Installment);
                        InstallmentDetailsViewModel installmentDetailsViewModel = new InstallmentDetailsViewModel
                        {
                            Id = paymentInstallment.Id,
                            InstituteId = paymentInstallment.InstituteId,
                            CampusId = paymentInstallment.CampusId,
                            PaymentInstallmentNo = paymentInstallment.PaymentInstallmentNo,
                            ClientName = paymentInstallment.ClientName,
                            TotalPayble = paymentInstallment.TotalPayble,
                            Status = paymentInstallment.Status,
                            InstallmentQty = installments.Count,
                            StatusName = Formater.GetEnumValueDescription<Status>(paymentInstallment.Status)
                        };
                        installmentDetailsViewModels.Add(installmentDetailsViewModel);
                    }
                    response.ResponseObj = new
                    {
                        data = installmentDetailsViewModels,
                        numberOfRow = count,
                        statusVal = TableDataProvider.GetAllStatusWithValue<Status, PaymentInstallment>(request.Content, "Status", token)
                    };
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Payment Installment";
                }
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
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
                    PaymentInstallment paymentInstallment = await installmentRepository.GetAsync(id);

                    if (paymentInstallment != null)
                    {
                        List<InstallmentModel> installments = JsonConvert.DeserializeObject<List<InstallmentModel>>(paymentInstallment.Installment);
                        InstallmentDetailsViewModel installmentDetailsViewModel = new InstallmentDetailsViewModel
                        {
                            Id = paymentInstallment.Id,
                            InstituteId = paymentInstallment.InstituteId,
                            CampusId = paymentInstallment.CampusId,
                            PaymentInstallmentNo = paymentInstallment.PaymentInstallmentNo,
                            ClientName = paymentInstallment.ClientName,
                            TotalPayble = paymentInstallment.TotalPayble,
                            ClientTypeName = Formater.GetEnumValueDescription<Status>(paymentInstallment.ClientTypeId),
                            Status = paymentInstallment.Status,
                            InstallmentQty = installments.Count,
                            ActionHistory = await HistoryDetector.GetHistory(paymentInstallment.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(paymentInstallment.Status)
                        };
                        response.ResponseObj = installmentDetailsViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Payment Installment";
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
