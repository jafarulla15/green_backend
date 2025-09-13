using BioMetrixCore;
using BioMetrixCore.Utilities;
using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using DeviceIntegration.Common;
using DeviceIntegration.DAL.ViewModels;

namespace DeviceIntegration.BLL
{
    public class BiometricLogBLL
    {
        private readonly IRepository<BiometricDevice> biometricDeviceRepository;
        private readonly IRepository<BiometricLog> biometricLogRepository;
        private readonly ZkemClient zkemClient;

        public BiometricLogBLL(IRepository<BiometricDevice> biometricDeviceRepository,
            IRepository<BiometricLog> biometricLogRepository, ZkemClient zkemClient)
        {
            this.biometricDeviceRepository = biometricDeviceRepository;
            this.biometricLogRepository = biometricLogRepository;
            this.zkemClient = zkemClient;
        }
        public async Task<ResponseMessage> SearchBiometricLog(BiometricDeviceLogSearchModel model, RequestMessage request,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                await SaveLogToDatabase(response, token);
                BiometricDevice biometricDevice = await biometricDeviceRepository.GetAsync(model.DeviceId);
                if (biometricDevice != null)
                {
                    List<BiometricLogDetailsViewModel> biometricLogDetailsViewModels = new List<BiometricLogDetailsViewModel>();
                    List<BiometricLog> biometricLogs = await biometricLogRepository.FilterListAsync(x => x.BiometricDeviceId == biometricDevice.BiometricDeviceNo && x.LogDateTime >= model.FormDate && x.LogDateTime <= model.ToDate.Add(new TimeSpan(0, 23, 59, 59)));
                    if (biometricLogs.Count > 0)
                    {
                        foreach (BiometricLog item in biometricLogs)
                        {
                            BiometricLogDetailsViewModel biometricLogDetailsViewModel = new BiometricLogDetailsViewModel
                            {
                                Id = item.Id,
                                DeviceName = biometricDevice.DeviceName,
                                BiometricTypeString = Formater.GetEnumValueDescription<DeviceType>(item.BiometricType),
                                DateString = Formater.FormatDateTimeToString(item.LogDateTime),
                                BiometricLogNo = item.BiometricLogNo,
                                AttendentId = item.AttendentId,
                                //AttendentName = item.AttendentId,
                                AttendentName = "N/A"
                            };
                            biometricLogDetailsViewModels.Add(biometricLogDetailsViewModel);
                        }
                        response.Message = "Log retrive successfully";
                    }
                    else
                    {
                        response.Message = "Not found any data from " + model.FormDate + " - " + model.ToDate;
                    }
                    response.ResponseObj = new { data = biometricLogDetailsViewModels, fromDate = model.FormDate, toDate = model.ToDate };
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchBioLogByIdAndDate(SearchEmployeeBioAttendanceModel model,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                await SaveLogToDatabase(response, token);
                BiometricDevice biometricDevice = await biometricDeviceRepository.GetAsync(model.DeviceId);
                if (biometricDevice != null)
                {
                    List<BiometricLogDetailsViewModel> biometricLogDetailsViewModels = new List<BiometricLogDetailsViewModel>();
                    var firstDayOfMonth = new DateTime(model.BillOfMonth.Year, model.BillOfMonth.Month, 1);
                    var lastDayOfMonth = new DateTime(model.BillOfMonth.Year, model.BillOfMonth.Month, DateTime.DaysInMonth(model.BillOfMonth.Year, model.BillOfMonth.Month));

                    List<BiometricLog> biometricLogs = await biometricLogRepository.FilterListAsync(x => x.BiometricDeviceId == biometricDevice.BiometricDeviceNo
                    && x.LogDateTime >= firstDayOfMonth && x.LogDateTime <= lastDayOfMonth.Add(new TimeSpan(0, 23, 59, 59)) && x.AttendentId == model.Id);

                    response.ResponseObj = biometricLogs;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchBioLogByDate(DateTime date,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<BiometricLog> biometricLogs = await biometricLogRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                && x.LogDateTime.Date == date.Date);

                response.ResponseObj = biometricLogs;

            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SaveLogToDatabase(ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<BiometricDevice> devices = await biometricDeviceRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.Status == (byte)Status.Active);
                if (devices.Count() > 0)
                {
                    int syncedDevice = 0;
                    List<BiometricLog> biometricLogs = await biometricLogRepository.FilterListAsync(x => x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                    && x.Status == (byte)Status.Active);
                    foreach (BiometricDevice item in devices)
                    {
                        bool isConnected = zkemClient.Connect_Net(item.DeviceIPAddress, item.DevicePort);
                        if (isConnected)
                        {
                            DeviceInterectionHelper deviceInterectionHelper = new DeviceInterectionHelper();
                            List<MachineInfo> machinelogInfos = (List<MachineInfo>)deviceInterectionHelper.GetLogData(zkemClient, item.MachineNumber);
                            BiometricLog lastLog = biometricLogs.FindAll(x => x.BiometricDeviceId == item.BiometricDeviceNo).LastOrDefault();
                            if (lastLog != null)
                                machinelogInfos = machinelogInfos.FindAll(x => x.DateOnlyRecord >= lastLog.LogDateTime.Date && x.TimeOnlyRecord > lastLog.LogDateTime);
                            List<BiometricLog> lstBiometricLogs = new List<BiometricLog>();
                            if (machinelogInfos.Count() > 0)
                            {
                                long lastId = await IdGeneratorForIntegration.GenerateChildClassIdAsync<BiometricLog>
                                    (await biometricLogRepository.GetAsync());
                                int i = 1;
                                foreach (MachineInfo logInfo in machinelogInfos)
                                {
                                    BiometricLog biometricLog = new BiometricLog()
                                    {
                                        Id = lastId + i,
                                        BiometricLogNo = IdGeneratorForIntegration.GetAutoCode(""),
                                        InstituteId = item.InstituteId,
                                        CampusId = item.CampusId,
                                        AttendentId = logInfo.IndRegID,
                                        LogDateTime = logInfo.DateOnlyRecord.Date.Add(logInfo.TimeOnlyRecord.TimeOfDay),
                                        BiometricType = item.DeviceType,
                                        BiometricDeviceId = item.BiometricDeviceNo,
                                        Status = (byte)Status.Active
                                    };
                                    lstBiometricLogs.Add(biometricLog);
                                    i++;
                                }
                            }
                            if (lstBiometricLogs.Count > 0)
                            {
                                await biometricLogRepository.AddRangeAsync(lstBiometricLogs);
                            }
                            else
                                response.Message = "The log is already synced!";
                            syncedDevice++;
                        }
                    }
                    string dev1 = syncedDevice > 1 ? " devices" : " device";
                    string dev2 = devices.Count > 1 ? " devices" : " device";
                    response.Message = syncedDevice + dev1 + " synced out of " + devices.Count + dev2;
                }
            }
            catch
            {
                throw;
            }
            return response;
        }
        public async Task<ResponseMessage> SaveExcelLog(ExcelAttendanceLogViewModel model, ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<BiometricLog> lstBiometricLogs = new List<BiometricLog>();
                long lastId = await IdGeneratorForIntegration.GenerateChildClassIdAsync<BiometricLog>
                    (await biometricLogRepository.GetAsync());
                int i = 1;
                foreach (ExcelAttendanceModel item in model.Attendance)
                {                
                    if(item.InTime != null)
                    {
                        BiometricLog inTimelog = new BiometricLog()
                        {
                            Id = lastId + i,
                            BiometricLogNo = IdGeneratorForIntegration.GetAutoCode(""),
                            InstituteId = token.InstituteID,
                            CampusId = token.CampusID,
                            AttendentId = model.AttendantId,
                            LogDateTime = item.Date.Date.Add(Convert.ToDateTime(item.InTime).TimeOfDay.Add(new TimeSpan(6, -6, 0))),
                            BiometricType = 0,
                            BiometricDeviceId = "Excel Sheet",
                            Status = (byte)Status.Active
                        };
                        lstBiometricLogs.Add(inTimelog);
                        i++;
                    }
                    if(item.OutTime != null)
                    {
                        BiometricLog outTimeLog = new BiometricLog()
                        {
                            Id = lastId + i,
                            BiometricLogNo = IdGeneratorForIntegration.GetAutoCode(""),
                            InstituteId = token.InstituteID,
                            CampusId = token.CampusID,
                            AttendentId = model.AttendantId,
                            LogDateTime = item.Date.Date.Add(Convert.ToDateTime(item.OutTime).TimeOfDay.Add(new TimeSpan(6, -6, 0))),
                            BiometricType = 0,
                            BiometricDeviceId = "Excel Sheet",
                            Status = (byte)Status.Active
                        };
                        lstBiometricLogs.Add(outTimeLog);
                        i++;
                    }                    
                }
                if(lstBiometricLogs.Count > 0)
                {
                    var result = await biometricLogRepository.AddRangeAsync(lstBiometricLogs);
                    response.Message = result.Count() +" logs are saved successfully";
                }
                else
                {
                    response.Message = "Faild to saved!";
                }

            }
            catch
            {
                throw;
            }
            return response;
        }
    }
}
