using BioMetrixCore;
using BioMetrixCore.Utilities;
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
    public class BiometricDeviceCommunicationBLL
    {
        private readonly ZkemClient zkemClient;
        private readonly IRepository<BiometricDeviceCommunication> bioDeviceComRepository;
        private readonly IRepository<BiometricInfoDetails> biometricInfoDetailsRepository;
        private readonly IRepository<BiometricInfo> biometricInforepository;
        private readonly IRepository<BiometricDevice> biometricDeviceRepository;
        private readonly BiometricDeviceBLL biometricDeviceBLL;

        public BiometricDeviceCommunicationBLL(ZkemClient zkemClient, IRepository<BiometricDeviceCommunication> bioDeviceComRepository,
            IRepository<BiometricInfoDetails> biometricInfoDetailsRepository, IRepository<BiometricInfo> biometricInforepository,
            IRepository<BiometricDevice> biometricDeviceRepository, BiometricDeviceBLL biometricDeviceBLL)
        {
            this.zkemClient = zkemClient;
            this.bioDeviceComRepository = bioDeviceComRepository;
            this.biometricInfoDetailsRepository = biometricInfoDetailsRepository;
            this.biometricInforepository = biometricInforepository;
            this.biometricDeviceRepository = biometricDeviceRepository;
            this.biometricDeviceBLL = biometricDeviceBLL;
        }
        public async Task<ResponseMessage> CreateBiometricDeviceCommunication(BiometricDeviceCommunicationViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<BiometricDeviceCommunication>
                    (await bioDeviceComRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);

                BiometricDeviceCommunication bioDeviceCommunication = new BiometricDeviceCommunication()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    BiometricDeviceCommunicationNo = codeAndId.No,
                    BiometricInfoId = model.BiometricInfoId,
                    FeatureSent = model.FeatureSent,
                    IndexSent = model.IndexSent,
                    DeviceDetails = JsonConvert.SerializeObject(model.DeviceDetails),
                    Status = (byte)Status.Active
                };
                (bioDeviceCommunication, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<BiometricDeviceCommunication>("Create", bioDeviceCommunication, token);
                bool isInfoSave = false;
                bool isTempSave = false;
                using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                {
                    BiometricDeviceCommunication result = await bioDeviceComRepository.AddAsync(bioDeviceCommunication);
                    if (result != null)
                    {
                        BiometricInfo biometricInfo = await biometricInforepository.GetAsync(model.BiometricInfoId);
                        List<BiometricInfoDetails> biometricInfoDetails = await biometricInfoDetailsRepository.FilterListAsync(x => x.BiometricInfoId == model.BiometricInfoId);

                        DeviceInterectionHelper deviceInterectionHelper = new DeviceInterectionHelper();
                        if (model.DeviceDetails.Count > 0)
                        {
                            foreach (var device in model.DeviceDetails)
                            {
                                BiometricDevice biometricDevice = await biometricDeviceRepository.GetAsync(device.Id);
                                if (biometricDevice != null)
                                {
                                    bool isConnected = zkemClient.Connect_Net(biometricDevice.DeviceIPAddress, biometricDevice.DevicePort);
                                    if (isConnected == true)
                                    {
                                        isInfoSave = deviceInterectionHelper.SetUserInfoToMachine(zkemClient, biometricDevice.MachineNumber, result.Id.ToString(), biometricInfo.PersonName, biometricInfo.Password, device.Privilege, device.IsEnable);
                                        string[] deviceFeatures = JsonConvert.DeserializeObject<string[]>(biometricDevice.DeviceFeature);
                                        if (deviceFeatures.Contains("2") && model.IndexSent != null)
                                        {
                                            List<byte> indexes = JsonConvert.DeserializeObject<List<byte>>(model.IndexSent);
                                            foreach (byte index in indexes)
                                            {
                                                BiometricInfoDetails details = biometricInfoDetails.Find(x => x.BiometricInfoId == model.BiometricInfoId && x.FingerIndex == index);
                                                if (details != null)
                                                {
                                                    isTempSave = deviceInterectionHelper.SetUserTempDataToMachine(zkemClient, biometricDevice.MachineNumber, result.Id.ToString(), details.FingerIndex, device.Privilege, details.TempData);
                                                }
                                            }
                                        }
                                        zkemClient.Disconnect();
                                    }
                                }
                            }
                        }
                        if (isInfoSave)
                            scope.Complete();
                    }
                    if (result != null && isInfoSave == true)
                    {
                        response.ResponseObj = result;
                        response.Message = "Biometric Device Communication Created Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.ResponseObj = model;
                        response.Message = "Faild to send data to this machine!";
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Biometric Device Communication! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateBiometricDeviceCommunication(BiometricDeviceCommunicationViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                BiometricDeviceCommunication biometricDeviceCommunication = await bioDeviceComRepository.GetAsync(model.Id);
                BiometricDeviceCommunication oldBiometricDeviceCommunication = HistoryDetector.CloneObject<BiometricDeviceCommunication>(biometricDeviceCommunication);
                if (biometricDeviceCommunication != null)
                {
                    bool isChanges = false;

                    biometricDeviceCommunication.FeatureSent = model.FeatureSent;
                    biometricDeviceCommunication.IndexSent = model.IndexSent;
                    biometricDeviceCommunication.DeviceDetails = JsonConvert.SerializeObject(model.DeviceDetails);

                    biometricDeviceCommunication = HistoryDetector.ObjectChangeDetector<BiometricDeviceCommunication>
                        (oldBiometricDeviceCommunication, biometricDeviceCommunication, token, out isChanges);
                    if (isChanges)
                    {
                        bool isInfoSave = false;
                        bool isTempSave = false;
                        using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            BiometricDeviceCommunication result = await bioDeviceComRepository.UpdateAsync(biometricDeviceCommunication);
                            if (result != null)
                            {
                                BiometricInfo biometricInfo = await biometricInforepository.GetAsync(model.BiometricInfoId);
                                List<BiometricInfoDetails> biometricInfoDetails = await biometricInfoDetailsRepository.FilterListAsync(x => x.BiometricInfoId == model.BiometricInfoId);

                                DeviceInterectionHelper deviceInterectionHelper = new DeviceInterectionHelper();
                                if (model.DeviceDetails.Count > 0)
                                {
                                    foreach (var device in model.DeviceDetails)
                                    {
                                        BiometricDevice biometricDevice = await biometricDeviceRepository.GetAsync(device.Id);
                                        if (biometricDevice != null)
                                        {
                                            bool isConnected = zkemClient.Connect_Net(biometricDevice.DeviceIPAddress, biometricDevice.DevicePort);
                                            if (isConnected == true)
                                            {
                                                //List<DeviceDetailsViewModel> deviceDetails = JsonConvert.DeserializeObject<List<DeviceDetailsViewModel>>(oldBiometricDeviceCommunication.DeviceDetails);
                                                //if (!deviceDetails.Select(x => x.Id).Contains(device.Id))
                                                isInfoSave = deviceInterectionHelper.SetUserInfoToMachine(zkemClient, biometricDevice.MachineNumber, result.Id.ToString(), biometricInfo.PersonName, biometricInfo.Password, device.Privilege, device.IsEnable);
                                                string[] deviceFeatures = JsonConvert.DeserializeObject<string[]>(biometricDevice.DeviceFeature);
                                                if (deviceFeatures.Contains("2") && model.IndexSent != null)
                                                {
                                                    List<byte> indexes = JsonConvert.DeserializeObject<List<byte>>(model.IndexSent);
                                                    foreach (byte index in indexes)
                                                    {
                                                        BiometricInfoDetails details = biometricInfoDetails.Find(x => x.BiometricInfoId == model.BiometricInfoId && x.FingerIndex == index);
                                                        if (details != null)
                                                        {
                                                            isTempSave = deviceInterectionHelper.SetUserTempDataToMachine(zkemClient, biometricDevice.MachineNumber, result.Id.ToString(), details.FingerIndex, device.Privilege, details.TempData);
                                                        }
                                                    }
                                                }
                                            }
                                            zkemClient.Disconnect();
                                        }
                                    }
                                    if (result != null && isInfoSave == true)
                                    {
                                        response.ResponseObj = result;
                                        response.Message = "Biometric Device Communication update Successfully";
                                        response.StatusCode = (byte)StatusCode.Success;
                                    }
                                    else
                                    {
                                        response.ResponseObj = model;
                                        response.Message = "Faild to send data to this machine!";
                                        response.StatusCode = (byte)StatusCode.Success;
                                    }
                                }
                                if (result != null)
                                    scope.Complete();
                            }
                            response.ResponseObj = result;
                            response.Message = "Biometric Device Updated Successfully";
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                    else
                    {
                        response.Message = "Not found any data";
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To update Biometric Device Communication! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> SearchBiometricDeviceCommunication(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    BiometricDeviceCommunication biometricDeviceCommunication = await bioDeviceComRepository.GetAsync(id);
                    if (biometricDeviceCommunication != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = await assaignDataToViewModel(biometricDeviceCommunication);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<BiometricDeviceCommunication> biometricDeviceCommunications = await DataController.GetDataList<BiometricDeviceCommunication>(token);
                    if (biometricDeviceCommunications.Count > 0)
                    {
                        List<BiometricDeviceCommunicationViewModel> model = new List<BiometricDeviceCommunicationViewModel>();
                        foreach (BiometricDeviceCommunication item in biometricDeviceCommunications)
                        {
                            model.Add(await assaignDataToViewModel(item));
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = model;
                    }
                    else
                    {
                        response.Message = "Not found any Biometric Device Communication";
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
        public async Task<ResponseMessage> DeleteBiometricDeviceCommunication(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    BiometricDeviceCommunication model = await bioDeviceComRepository.GetAsync(id);
                    if (model != null)
                    {
                        using (TransactionScope scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            BiometricDeviceCommunication result = await bioDeviceComRepository.DeleteAsync(model);
                            DeviceInterectionHelper deviceInterectionHelper = new DeviceInterectionHelper();
                            List<DeviceDetailsViewModel> devices = JsonConvert.DeserializeObject<List<DeviceDetailsViewModel>>(model.DeviceDetails);
                            foreach (DeviceDetailsViewModel device in devices)
                            {
                                bool isDeleted = false;
                                BiometricDevice biometricDevice = await biometricDeviceRepository.GetAsync(device.Id);
                                if (biometricDevice != null)
                                {
                                    bool isConnected = zkemClient.Connect_Net(biometricDevice.DeviceIPAddress, biometricDevice.DevicePort);
                                    if (isConnected == true)
                                    {
                                        zkemClient.Disconnect();
                                    }
                                    if (isDeleted == true)
                                    {
                                        response.ResponseObj = model;
                                        response.Message = "Biometric Device Communication update Successfully";
                                        response.StatusCode = (byte)StatusCode.Success;
                                    }
                                    else
                                    {
                                        response.ResponseObj = model;
                                        response.Message = "Faild to send data to this machine!";
                                        response.StatusCode = (byte)StatusCode.Success;
                                    }
                                }
                            }
                            if (result != null)
                                scope.Complete();
                        }
                        response.Message = "Biometric Device Communication Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = model;
                    }
                    else
                    {
                        response.Message = "Not found any Biometric Device Communication";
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
        public async Task<ResponseMessage> searchBiometricDeviceCommunicationForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<BiometricDeviceCommunicationViewModel> biometricEnrollmentViewModels = new List<BiometricDeviceCommunicationViewModel>();
                (List<BiometricDeviceCommunication> biometricDeviceCommunications, long count) = await TableDataProvider.GetTableData2<BiometricDeviceCommunication>(request.Content, token);
                if (biometricDeviceCommunications.Count > 0)
                {
                    foreach (BiometricDeviceCommunication biometricDeviceCommunication in biometricDeviceCommunications)
                    {
                        biometricEnrollmentViewModels.Add(await assaignDataToViewModel(biometricDeviceCommunication));
                    }
                }
                response.ResponseObj = new
                {
                    data = biometricEnrollmentViewModels,
                    numberOfRow = biometricEnrollmentViewModels.Count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, BiometricDeviceCommunication>(request.Content, "Status", token)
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
                    BiometricDeviceCommunication model = await bioDeviceComRepository.GetAsync(id);
                    List<DeviceDetailsViewModel> deviceDetails = JsonConvert.DeserializeObject<List<DeviceDetailsViewModel>>(model.DeviceDetails);
                    BiometricInfo biometricInfo = await biometricInforepository.GetAsync(model.BiometricInfoId);
                    if (model != null)
                    {
                        BioDeviceCommunicationDetailsViewModel viewModel = new BioDeviceCommunicationDetailsViewModel
                        {
                            Id = model.Id,
                            BiometricDeviceCommunicationNo = model.BiometricDeviceCommunicationNo,
                            InstituteId = model.InstituteId,
                            CampusId = model.CampusId,
                            BiometricInfoId = model.BiometricInfoId,
                            PersonDetails = GetPersonDetailsOfDevice(model.DeviceDetails),
                            IndexSent = model.IndexSent,
                            FeatureSent = GetDeviceFeature(model.FeatureSent),
                            Status = model.Status,
                            PersonName = biometricInfo.PersonName,
                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(biometricInfo.PersonTypeId),
                            StatusName = Formater.GetEnumValueDescription<Status>(model.Status),
                            ActionHistory = await HistoryDetector.GetHistory(model.ActionHistory, accessToken),
                        };
                        response.ResponseObj = viewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Biometric Device Communication";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<BiometricDeviceCommunicationViewModel> assaignDataToViewModel(BiometricDeviceCommunication model)
        {
            List<DeviceDetailsViewModel> deviceDetails = JsonConvert.DeserializeObject<List<DeviceDetailsViewModel>>(model.DeviceDetails);
            BiometricInfo biometricInfo = await biometricInforepository.GetAsync(model.BiometricInfoId);
            BiometricDeviceCommunicationViewModel viewModel = new BiometricDeviceCommunicationViewModel
            {
                Id = model.Id,
                BiometricDeviceCommunicationNo = model.BiometricDeviceCommunicationNo,
                InstituteId = model.InstituteId,
                CampusId = model.CampusId,
                BiometricInfoId = model.BiometricInfoId,
                DeviceDetails = JsonConvert.DeserializeObject<List<DeviceDetailsViewModel>>(model.DeviceDetails),
                IndexSent = model.IndexSent,
                FeatureSent = model.FeatureSent,
                Status = model.Status,
                PersonName = biometricInfo.PersonName,
                EnableString = deviceDetails.Find(x => x.IsEnable == true) != null ? "Enabled" : "Disabled",
                PersonTypeName = Formater.GetEnumValueDescription<PersonType>(biometricInfo.PersonTypeId),
                StatusName = Formater.GetEnumValueDescription<Status>(model.Status)
            };
            return viewModel;
        }
        public List<PersonDetailsOfDeviceViewModel> GetPersonDetailsOfDevice(string model)
        {
            List<DeviceDetailsViewModel> deviceDetails = JsonConvert.DeserializeObject<List<DeviceDetailsViewModel>>(model);

            List<PersonDetailsOfDeviceViewModel> viewModels = new List<PersonDetailsOfDeviceViewModel>();
            foreach (DeviceDetailsViewModel item in deviceDetails)
            {
                PersonDetailsOfDeviceViewModel personDetails = new PersonDetailsOfDeviceViewModel()
                {
                    Id = item.Id,
                    Name = item.Name,
                    Privilege = Formater.GetEnumValueDescriptionIncludeZero<PrivilegeType>(item.Privilege),
                    IsEnable = item.IsEnable == true ? "Enabled" : "Disabled"
                };
                viewModels.Add(personDetails);
            }
            return viewModels;
        }
        public string GetDeviceFeature(string model)
        {
            string freatureString = String.Empty;
            List<string> ids = JsonConvert.DeserializeObject<List<string>>(model);

            List<PersonDetailsOfDeviceViewModel> viewModels = new List<PersonDetailsOfDeviceViewModel>();
            foreach (string id in ids)
            {
                freatureString += Formater.GetEnumValueDescription<BioDeviceFeatureEnum>(Convert.ToByte(id)) + ", ";
            }
            freatureString = freatureString.Substring(0, freatureString.Length - 2);
            return freatureString;
        }
        public async Task<ResponseMessage> SaveAddData(RequestMessage request,
           ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<BiometricDeviceDetailsViewModel> deviceDetailsViewModels = new List<BiometricDeviceDetailsViewModel>();
                List<BiometricDevice> biometricDevices = await biometricDeviceRepository.GetAsync();
                foreach (BiometricDevice biometricDevice in biometricDevices)
                {
                    BiometricDeviceDetailsViewModel biometricDeviceDetailsViewModel = new BiometricDeviceDetailsViewModel
                    {
                        Id = biometricDevice.Id,
                        InstituteId = biometricDevice.InstituteId,
                        CampusId = biometricDevice.CampusId,
                        BiometricDeviceNo = biometricDevice.BiometricDeviceNo,
                        DeviceName = biometricDevice.DeviceName,
                        DeviceIPAddress = biometricDevice.DeviceIPAddress,
                        DevicePort = biometricDevice.DevicePort,
                        DeviceModel = biometricDevice.DeviceModel,
                        DeviceMenufacturer = biometricDevice.DeviceMenufacturer,
                        DeviceType = biometricDevice.DeviceType,
                        DeviceTypeName = Formater.GetEnumValueDescription<DeviceType>(biometricDevice.DeviceType),
                        MachineNumber = biometricDevice.MachineNumber,
                        CommunicationKey = biometricDevice.CommunicationKey,
                        DeviceFeature = JsonConvert.DeserializeObject<string[]>(biometricDevice.DeviceFeature),
                        Status = biometricDevice.Status,
                        StatusName = Formater.GetEnumValueDescription<Status>(biometricDevice.Status)
                    };
                    deviceDetailsViewModels.Add(biometricDeviceDetailsViewModel);
                };
                List<BiometricDeviceCommunication> biometricDeviceCommunications = await bioDeviceComRepository.GetAsync();
                List<BiometricInfo> biometricInfos = await biometricInforepository.FilterListAsync(x => x.InstituteId == token.InstituteID &&
                x.CampusId == token.CampusID && !biometricDeviceCommunications.Select(y => y.BiometricInfoId).Contains(x.Id));

                response.ResponseObj = new { biometricDevices = deviceDetailsViewModels, biometricInfos };
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                if (id > 0)
                {
                    BiometricDeviceCommunication model = await bioDeviceComRepository.GetAsync(id);
                    if (model != null)
                    {
                        List<BiometricDeviceDetailsViewModel> deviceDetailsViewModels = new List<BiometricDeviceDetailsViewModel>();
                        List<BiometricDevice> biometricDevices = await DataController.GetDataList<BiometricDevice>(token);
                        foreach (BiometricDevice biometricDevice in biometricDevices)
                        {
                            BiometricDeviceDetailsViewModel biometricDeviceDetailsViewModel = new BiometricDeviceDetailsViewModel
                            {
                                Id = biometricDevice.Id,
                                DeviceName = biometricDevice.DeviceName,
                                DeviceFeature = JsonConvert.DeserializeObject<string[]>(biometricDevice.DeviceFeature),
                            };
                            deviceDetailsViewModels.Add(biometricDeviceDetailsViewModel);
                        };
                        List<DeviceDetailsViewModel> deviceDetails = JsonConvert.DeserializeObject<List<DeviceDetailsViewModel>>(model.DeviceDetails);
                        BiometricInfo biometricInfo = await biometricInforepository.GetAsync(model.BiometricInfoId);
                        List<BiometricInfoDetails> biometricInfoDetails = await biometricInfoDetailsRepository.FilterListAsync(x => x.BiometricInfoId == model.BiometricInfoId);
                        PersonDetailsAddDataViewModel personDetails = new PersonDetailsAddDataViewModel()
                        {
                            BiometricInfoId = model.Id,
                            PersonName = biometricInfo.PersonName,
                            PersonTypeName = Formater.GetEnumValueDescription<PersonType>(biometricInfo.PersonTypeId),
                            FathersName = "******",
                            Email = "******",
                            MobileNo = "******",
                            FingerIndex = biometricInfoDetails.Select(x => x.FingerIndex).ToList(),
                            SaveFeature = JsonConvert.DeserializeObject<List<byte>>(model.FeatureSent),
                            SaveIndex = JsonConvert.DeserializeObject<List<byte>>(model.IndexSent)
                        };
                        personDetails.DeviceId = deviceDetails.Select(x => x.Id).ToArray();
                        response.ResponseObj = new { personDetails, biometricDevices = deviceDetailsViewModels };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any data";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> GetPersonDetailsData(RequestMessage request,
           ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                var data = new { personInfoId = 0, personTypeId = 0 };
                dynamic searchKey = JsonConvert.DeserializeObject(request.Content, data.GetType());
                byte typeId = (byte)searchKey.personTypeId;
                long personInfoId = (long)searchKey.personInfoId;
                if (typeId > 0)
                {
                    BiometricInfo biometricInfo = await biometricInforepository.FilterOneAsync(x => x.PersonTypeId == typeId && x.Id == personInfoId);

                    PersonDetailsAddDataViewModel personDetails = new PersonDetailsAddDataViewModel();
                    if (biometricInfo != null)
                    {
                        List<BiometricInfoDetails> biometricInfoDetails = await biometricInfoDetailsRepository.FilterListAsync(x => x.BiometricInfoId == personInfoId);
                        switch (typeId)
                        {
                            case (byte)PersonType.Employee:
                                {
                                    Employee employee = await ApiHelper.ApiPostAsync<Employee>(biometricInfo.PersonId.ToString(), "Employee/search", accessToken);
                                    if (employee != null)
                                    {
                                        personDetails.BiometricInfoId = biometricInfo.Id;
                                        personDetails.PersonName = biometricInfo.PersonName;
                                        //personDetails.FathersName = employee.;
                                        personDetails.Email = employee.Email;
                                        personDetails.MobileNo = employee.MobileNo;
                                    }
                                    break;
                                }
                            case (byte)PersonType.Student:
                                {
                                    Student student = await ApiHelper.ApiPostAsync<Student>(biometricInfo.PersonId.ToString(), "Student/search", accessToken);
                                    if (student != null)
                                    {
                                        personDetails.BiometricInfoId = biometricInfo.Id;
                                        personDetails.PersonName = student.StudentName;
                                        //personDetails.FathersName = student.f;
                                        personDetails.Email = student.Email;
                                        personDetails.MobileNo = student.MobileNo;
                                    }
                                    break;
                                }
                            default:
                                break;
                        }
                        personDetails.FingerIndex = biometricInfoDetails.Select(x => x.FingerIndex).ToList();
                    }
                    response.ResponseObj = personDetails;
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Person Details";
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