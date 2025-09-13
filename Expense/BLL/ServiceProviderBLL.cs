using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Expense.Common;
using Newtonsoft.Json;

namespace Expense.BLL
{
    public class ServiceProviderBLL
    {
        private readonly IRepository<ServiceProviders> serviceProviderRepository;
        public ServiceProviderBLL(IRepository<ServiceProviders> serviceProviderRepository)
        {
            this.serviceProviderRepository = serviceProviderRepository;
        }

        public async Task<ResponseMessage> CreateServiceProvider(ServiceProviderViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<ServiceProviders>
                    (await serviceProviderRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                ServiceProviders serviceProvider = new ServiceProviders();
                serviceProvider.Id = codeAndId.Id + 1;
                serviceProvider.InstituteId = token.InstituteID;
                serviceProvider.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                serviceProvider.ServiceProvidersNo = codeAndId.No;
                serviceProvider.ServiceProviderName = model.ServiceProviderName;
                serviceProvider.Address = model.Address;
                serviceProvider.EmailNo = model.EmailNo;
                serviceProvider.MobileNo = model.MobileNo;
                serviceProvider.BusinessInformation = model.BusinessInformation;
                serviceProvider.Status = (byte)Status.Active;
                (serviceProvider, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<ServiceProviders>("Create", serviceProvider, token);
                ServiceProviders result = await serviceProviderRepository.AddAsync(serviceProvider);
                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Service Provider Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Service Provider! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateServiceProvider(ServiceProviderViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                ServiceProviders serviceProvider = await serviceProviderRepository.GetAsync((long)model.Id);
                ServiceProviders oldServiceProvider = HistoryDetector.CloneObject<ServiceProviders>(serviceProvider);
                if (serviceProvider != null)
                {
                    serviceProvider.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    serviceProvider.ServiceProviderName = model.ServiceProviderName;
                    serviceProvider.Address = model.Address;
                    serviceProvider.EmailNo = model.EmailNo;
                    serviceProvider.MobileNo = model.MobileNo;
                    serviceProvider.BusinessInformation = model.BusinessInformation;

                    serviceProvider = HistoryDetector.ObjectChangeDetector<ServiceProviders>
                        (oldServiceProvider, serviceProvider, token, out bool isChanges);
                    if (isChanges)
                    {
                        ServiceProviders result = await serviceProviderRepository.UpdateAsync(serviceProvider);
                        response.ResponseObj = result;
                        response.Message = "Service Provider Updated Successfully";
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
                response.Message = "Failed To Update Service Provider Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteServiceProvider(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    ServiceProviders serviceProvider = await serviceProviderRepository.GetAsync(id);
                    if (serviceProvider != null && DataController.IsReturnable(serviceProvider, token))
                    {
                        if (await DeletePreventer.CheckDeletableWithObjectAndPropertyName<ServiceProviders>(serviceProvider))
                        {
                            await serviceProviderRepository.DeleteAsync(serviceProvider);
                            response.Message = "Service Provider Deleted Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                            response.ResponseObj = serviceProvider;
                        }
                        else
                        {
                            response.Message = "You can't delete this record. This record is referenced to another table.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any Service Provider";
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
        public async Task<ResponseMessage> SearchServiceProvider(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = Convert.ToInt64(JsonConvert.DeserializeObject<string>(request.Content));
                if (id > 0)
                {
                    ServiceProviders serviceProvider = await serviceProviderRepository.GetAsync(id);
                    if (serviceProvider != null && DataController.IsReturnable(serviceProvider, token))
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = serviceProvider;
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<ServiceProviders> serviceProviders = await DataController.GetDataList<ServiceProviders>(token);
                    if (serviceProviders.Count > 0)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = serviceProviders;
                    }
                    else
                    {
                        response.Message = "Not found any service provider";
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
        public async Task<ResponseMessage> searchServiceProviderForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<ServiceProviderDetailsViewModel> serviceProviderDetailsViewModels = new List<ServiceProviderDetailsViewModel>();
                (List<ServiceProviders> serviceProviders, long count) = await TableDataProvider.GetTableData2<ServiceProviders>(request.Content, token);
                if (serviceProviders.Count > 0)
                {
                    foreach (ServiceProviders serviceProvider in serviceProviders)
                    {
                        ServiceProviderDetailsViewModel serviceProviderDetailsViewModel =
                            new ServiceProviderDetailsViewModel
                            {
                                Id = serviceProvider.Id,
                                ServiceProviderNo = serviceProvider.ServiceProvidersNo,
                                ServiceProviderName = serviceProvider.ServiceProviderName,
                                EmailNo = serviceProvider.EmailNo,
                                MobileNo = serviceProvider.MobileNo,
                                Address = serviceProvider.Address,
                                InstituteId = serviceProvider.InstituteId,
                                CampusId = serviceProvider.CampusId,
                                Status = serviceProvider.Status,
                                StatusName = Formater.GetEnumValueDescription<Status>(serviceProvider.Status),
                                IsDeletable = await DeletePreventer.CheckDeletableWithObjectAndPropertyName(serviceProvider)
                            };
                        serviceProviderDetailsViewModels.Add(serviceProviderDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = serviceProviderDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, ServiceProviders>(request.Content, "Status", token)
                };
            }
            catch (Exception e)
            {
                response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, HttpRequest httpRequest, string accessToken)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    ServiceProviders serviceProvider = await serviceProviderRepository.GetAsync(id);

                    if (serviceProvider != null && DataController.IsReturnable(serviceProvider, token))
                    {
                        ServiceProviderDetailsViewModel serviceProviderViewModel = new ServiceProviderDetailsViewModel
                        {
                            Id = serviceProvider.Id,
                            ServiceProviderNo = serviceProvider.ServiceProvidersNo,
                            ServiceProviderName = serviceProvider.ServiceProviderName,
                            Address = serviceProvider.Address,
                            EmailNo = serviceProvider.EmailNo,
                            MobileNo = serviceProvider.MobileNo,
                            BusinessInformation = serviceProvider.BusinessInformation,
                            ActionHistory = await HistoryDetector.GetHistory(serviceProvider.ActionHistory, accessToken),
                            StatusName = Formater.GetEnumValueDescription<Status>(serviceProvider.Status)
                        };
                        response.ResponseObj = serviceProviderViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Service Provider";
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
