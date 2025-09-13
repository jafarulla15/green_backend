using BioMetrixCore;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using DeviceIntegration.Common;
using DeviceIntegration.DAL.Models;
using DeviceIntegration.DAL.ViewModels;
using Newtonsoft.Json;

namespace DeviceIntegration.BLL
{
    public class BiometricDeviceBLL
    {
        private readonly ZkemClient zkemClient;
        private readonly IRepository<BiometricDevice> bioMetricDeviceRepository;
        public BiometricDeviceBLL(ZkemClient zkemClient, IRepository<BiometricDevice> bioMetricDeviceRepository)
        {
            this.zkemClient = zkemClient;
            this.bioMetricDeviceRepository = bioMetricDeviceRepository;
        }
        public async Task<ResponseMessage> CreateBioMetricDevice(BiometricDeviceViewModel model,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                CodeAndId codeAndId = await IdGenerator.GenerateBaseClassIdAsync<BiometricDevice>
                    (await bioMetricDeviceRepository.GetAsync(), model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    model.InstituteId > 0 ? (long)model.InstituteId : token.InstituteID, accessToken);
                BiometricDevice bioMetricDevice = new BiometricDevice()
                {
                    Id = codeAndId.Id + 1,
                    InstituteId = token.InstituteID,
                    CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID,
                    BiometricDeviceNo = codeAndId.No,
                    DeviceName = model.DeviceName,
                    DeviceIPAddress = model.DeviceIPAddress,
                    DeviceMenufacturer = model.DeviceMenufacturer,
                    DevicePort = model.DevicePort,
                    DeviceModel = model.DeviceModel,
                    DeviceType = model.DeviceType,
                    MachineNumber = model.MachineNumber,
                    CommunicationKey = model.CommunicationKey,
                    DeviceFeature = JsonConvert.SerializeObject(model.DeviceFeature),
                    Status = (byte)Status.Active
                };
                (bioMetricDevice, model.ActionName) = HistoryDetector.DetectChangesOnRowAction<BiometricDevice>("Create", bioMetricDevice, token);
                BiometricDevice result = await bioMetricDeviceRepository.AddAsync(bioMetricDevice);

                if (result != null)
                {
                    response.ResponseObj = result;
                    response.Message = "Biometric Device Created Successfully";
                    response.StatusCode = (byte)StatusCode.Success;
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed To Create Biometric Device! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateBioMetricDevice(BiometricDeviceViewModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                BiometricDevice bioMetricDevice = await bioMetricDeviceRepository.GetAsync((long)model.Id);
                BiometricDevice oldBioMetricDevice = HistoryDetector.CloneObject<BiometricDevice>(bioMetricDevice);
                if (bioMetricDevice != null)
                {
                    bool isChanges = false;
                    bioMetricDevice.CampusId = model.CampusId > 0 ? (long)model.CampusId : token.CampusID;
                    bioMetricDevice.DeviceName = model.DeviceName;
                    bioMetricDevice.DeviceIPAddress = model.DeviceIPAddress;
                    bioMetricDevice.DeviceMenufacturer = model.DeviceMenufacturer;
                    bioMetricDevice.DevicePort = model.DevicePort;
                    bioMetricDevice.DeviceModel = model.DeviceModel;
                    bioMetricDevice.DeviceType = model.DeviceType;
                    bioMetricDevice.MachineNumber = model.MachineNumber;
                    bioMetricDevice.CommunicationKey = model.CommunicationKey;
                    bioMetricDevice.DeviceFeature = JsonConvert.SerializeObject(model.DeviceFeature);

                    bioMetricDevice = HistoryDetector.ObjectChangeDetector<BiometricDevice>
                        (oldBioMetricDevice, bioMetricDevice, token, out isChanges);
                    if (isChanges)
                    {
                        BiometricDevice result = await bioMetricDeviceRepository.UpdateAsync(bioMetricDevice);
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
            catch (Exception e)
            {
                response.Message = "Failed To Update Biometric Device Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> DeleteBioMetricDevice(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    BiometricDevice bioMetricDevice = await bioMetricDeviceRepository.GetAsync(id);
                    if (bioMetricDevice != null && DataController.IsReturnable(bioMetricDevice, token))
                    {
                        await bioMetricDeviceRepository.DeleteAsync(bioMetricDevice);
                        response.Message = "Biometric Device Deleted Successfully";
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = bioMetricDevice;
                    }
                    else
                    {
                        response.Message = "Not found any Biometric Device";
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
        public async Task<ResponseMessage> SearchBioMetricDevice(RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(request.Content);
                if (id > 0)
                {
                    BiometricDevice bioMetricDevice = await bioMetricDeviceRepository.GetAsync(id);
                    if (bioMetricDevice != null)
                    {
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = assaignDataToViewModel(bioMetricDevice);
                    }
                    else
                    {
                        response.Message = "Not found any data with id: " + id;
                        response.StatusCode = (byte)StatusCode.NotFound;
                    }
                }
                else
                {
                    List<BiometricDevice> bioMetricDevices = await DataController.GetDataList<BiometricDevice>(token);
                    if (bioMetricDevices.Count > 0)
                    {
                        List<BiometricDeviceDetailsViewModel> model = new List<BiometricDeviceDetailsViewModel>();
                        foreach (BiometricDevice item in bioMetricDevices)
                        {
                            model.Add(assaignDataToViewModel(item));
                        }
                        response.StatusCode = (byte)StatusCode.Success;
                        response.ResponseObj = model;
                    }
                    else
                    {
                        response.Message = "Not found any Biometric Device";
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

        public async Task<ResponseMessage> searchBioMetricDeviceForTable(RequestMessage request, ResponseMessage response,
            UserAuthorization token)
        {
            try
            {
                List<BiometricDeviceDetailsViewModel> biometricDeviceDetailsViewModels = new List<BiometricDeviceDetailsViewModel>();
                (List<BiometricDevice> bioMetricDevices, long count) = await TableDataProvider.GetTableData2<BiometricDevice>(request.Content, token);
                if (bioMetricDevices.Count > 0)
                {
                    List<ListedDeviceType> listedDeviceTypes = DeviceStaticTableData.GetDeviceTypeList();
                    List<ListedManufacturer> listedManufacturers = DeviceStaticTableData.GetListedManufacturer();
                    List<ListedDeviceModel> listedDeviceModels = DeviceStaticTableData.GetListedDeviceModels();
                    foreach (BiometricDevice bioMetricDevice in bioMetricDevices)
                    {
                        BiometricDeviceDetailsViewModel biometricDeviceDetailsViewModel = new BiometricDeviceDetailsViewModel
                        {
                            Id = bioMetricDevice.Id,
                            InstituteId = bioMetricDevice.InstituteId,
                            CampusId = bioMetricDevice.CampusId,
                            BiometricDeviceNo = bioMetricDevice.BiometricDeviceNo,
                            DeviceName = bioMetricDevice.DeviceName,
                            DeviceIPAddress = bioMetricDevice.DeviceIPAddress + ": " + bioMetricDevice.DevicePort,
                            DevicePort = bioMetricDevice.DevicePort,
                            DeviceModel = bioMetricDevice.DeviceModel,
                            DeviceMenufacturer = bioMetricDevice.DeviceMenufacturer,
                            DeviceType = bioMetricDevice.DeviceType,
                            DeviceTypeName = listedDeviceTypes.Find(x => x.Id == bioMetricDevice.DeviceType).DeviceTypeName,
                            ManufacturerName = listedManufacturers.Find(x => x.Id == bioMetricDevice.DeviceMenufacturer).ManufacturerName
                                + "-" + listedDeviceModels.Find(x => x.Id == bioMetricDevice.DeviceModel).DeviceModelName,
                            MachineNumber = bioMetricDevice.MachineNumber,
                            ConnentionStatus = GetConnectionStatus(bioMetricDevice),
                            Status = bioMetricDevice.Status,
                            Actions = HistoryDetector.GetActionPerformer(bioMetricDevice.ActionHistory),
                            StatusName = Formater.GetEnumValueDescription<Status>(bioMetricDevice.Status)
                        };
                        biometricDeviceDetailsViewModels.Add(biometricDeviceDetailsViewModel);
                    }
                }
                response.ResponseObj = new
                {
                    data = biometricDeviceDetailsViewModels,
                    numberOfRow = count,
                    statusVal = TableDataProvider.GetAllStatusWithValue<Status, BiometricDevice>(request.Content, "Status", token)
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
                if (id > 0 && token.UserRoles.Count > 0)
                {
                    BiometricDevice bioMetricDevice = await bioMetricDeviceRepository.GetAsync(id);

                    if (bioMetricDevice != null)
                    {
                        BiometricDeviceDetailsViewModel classNameViewModel = new BiometricDeviceDetailsViewModel
                        {
                            Id = bioMetricDevice.Id,
                            InstituteId = bioMetricDevice.InstituteId,
                            CampusId = bioMetricDevice.CampusId,
                            BiometricDeviceNo = bioMetricDevice.BiometricDeviceNo,
                            DeviceName = bioMetricDevice.DeviceName,
                            DeviceIPAddress = bioMetricDevice.DeviceIPAddress,
                            DevicePort = bioMetricDevice.DevicePort,
                            DeviceModel = bioMetricDevice.DeviceModel,
                            DeviceMenufacturer = bioMetricDevice.DeviceMenufacturer,
                            DeviceType = bioMetricDevice.DeviceType,
                            DeviceTypeName = Formater.GetEnumValueDescription<DeviceType>(bioMetricDevice.DeviceType),
                            MachineNumber = bioMetricDevice.MachineNumber,
                            CommunicationKey = bioMetricDevice.CommunicationKey,
                            DeviceFeature = JsonConvert.DeserializeObject<string[]>(bioMetricDevice.DeviceFeature),
                            Status = bioMetricDevice.Status,
                            StatusName = Formater.GetEnumValueDescription<Status>(bioMetricDevice.Status),
                            ActionHistory = await HistoryDetector.GetHistory(bioMetricDevice.ActionHistory, accessToken),
                        };
                        response.ResponseObj = classNameViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found any Biometric Device";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public BiometricDeviceDetailsViewModel assaignDataToViewModel(BiometricDevice bioMetricDevice)
        {
            BiometricDeviceDetailsViewModel biometricDeviceDetailsViewModel = new BiometricDeviceDetailsViewModel
            {
                Id = bioMetricDevice.Id,
                InstituteId = bioMetricDevice.InstituteId,
                CampusId = bioMetricDevice.CampusId,
                BiometricDeviceNo = bioMetricDevice.BiometricDeviceNo,
                DeviceName = bioMetricDevice.DeviceName,
                DeviceIPAddress = bioMetricDevice.DeviceIPAddress,
                DevicePort = bioMetricDevice.DevicePort,
                DeviceModel = bioMetricDevice.DeviceModel,
                DeviceMenufacturer = bioMetricDevice.DeviceMenufacturer,
                DeviceType = bioMetricDevice.DeviceType,
                DeviceTypeName = Formater.GetEnumValueDescription<DeviceType>(bioMetricDevice.DeviceType),
                MachineNumber = bioMetricDevice.MachineNumber,
                CommunicationKey = bioMetricDevice.CommunicationKey,
                DeviceFeature = JsonConvert.DeserializeObject<string[]>(bioMetricDevice.DeviceFeature),
                Status = bioMetricDevice.Status,
                //DeviceFeatureString = Formater.GetEnumValueDescriptionByArrayOfVlaue<BioDeviceFeatureEnum>(JsonConvert.DeserializeObject<string[]>(bioMetricDevice.DeviceFeature)),
                StatusName = Formater.GetEnumValueDescription<Status>(bioMetricDevice.Status)
            };
            return biometricDeviceDetailsViewModel;
        }
        public async Task<ResponseMessage> SearchAddData(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                BioDeviceAddDataViewModel bioDeviceAddDataViewModel = new BioDeviceAddDataViewModel();
                bioDeviceAddDataViewModel.BiometricDevices = await bioMetricDeviceRepository.GetAsync();
                bioDeviceAddDataViewModel.ListedDeviceTypes = DeviceStaticTableData.GetDeviceTypeList();
                bioDeviceAddDataViewModel.ListedDeviceModels = DeviceStaticTableData.GetListedDeviceModels();
                bioDeviceAddDataViewModel.ListedManufacturers = DeviceStaticTableData.GetListedManufacturer();

                response.ResponseObj = bioDeviceAddDataViewModel;
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public ResponseMessage CheckDeviceStatus(BiometricDeviceViewModel model,
           ResponseMessage response, UserAuthorization token)
        {
            try
            {
                //DeviceInterectionHelper uSBFingerHelper = new DeviceInterectionHelper();
                //uSBFingerHelper.InitializeComponent();
                bool isConnect = false;
                //Zkteco manufacturer id 1;
                if (model.DeviceMenufacturer == 1)
                {
                    isConnect = zkemClient.Connect_Net(model.DeviceIPAddress, model.DevicePort);
                }
                if (isConnect == true)
                {
                    zkemClient.Disconnect();
                    response.Message = "Device is Connected!";
                }
                else
                    response.Message = "Device is not Connected!";
            }
            catch (Exception e)
            {
                response.Message = "Failed to perform this operation!";
            }
            return response;
        }
        public string GetConnectionStatus(BiometricDevice device)
        {
            string conStatus = String.Empty;
            bool isConnect = false;
            if (device.DeviceMenufacturer == 1)
            {
                isConnect = zkemClient.Connect_Net(device.DeviceIPAddress, device.DevicePort);
            }
            if (isConnect == true)
            {
                conStatus = "Connected";
                zkemClient.Disconnect();
            }
            else
                conStatus = "Not-Connected";
            return conStatus;
        }
    }
}
