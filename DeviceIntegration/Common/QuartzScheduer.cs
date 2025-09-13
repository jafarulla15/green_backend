using BioMetrixCore;
using BioMetrixCore.Utilities;
using Common.EntityModels;
using Common.Repository;
using CommonBLL;
using Quartz;

namespace DeviceIntegration.Common
{
    public class QuartzScheduer : IJob
    {
        private readonly IRepository<BiometricLog> biometricLogRepository;
        private readonly ZkemClient zkemClient;
        private readonly IRepository<BiometricDevice> biometricDeviceRepository;

        public QuartzScheduer(IRepository<BiometricLog> biometricLogRepository, ZkemClient zkemClient,
            IRepository<BiometricDevice> biometricDeviceRepository)
        {
            this.biometricLogRepository = biometricLogRepository;
            this.zkemClient = zkemClient;
            this.biometricDeviceRepository = biometricDeviceRepository;
        }
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                List<BiometricDevice> devices = await biometricDeviceRepository.GetAsync();
                if (devices.Count() > 0)
                {
                    List<BiometricLog> biometricLogs = await biometricLogRepository.GetAsync();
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
                                await biometricLogRepository.AddRangeAsync(lstBiometricLogs);
                        //    List<BiometricUser> lstBiometricUsers = new List<BiometricUser>();
                        //    List<UserInfo> biometricUsers = deviceInterectionHelper.GetAllUserInfo(zkemClient, item.MachineNumber);
                        //    List<BiometricUser> existingUser = await biometricUserRepository.GetAsync();
                        //    long lastUserId = await IdGeneratorForIntegration.GenerateChildClassIdAsync<BiometricUser>(existingUser);
                        //    int j = 1;
                        //    foreach (UserInfo user in biometricUsers)
                        //    {
                        //        if (existingUser.Count > 0)
                        //        {
                        //            if (user.MachineNumber == item.MachineNumber &&
                        //            (existingUser.FindIndex(y => y.PersonId == user.PersonId
                        //            && y.PersonTypeId == user.PersonTypeId && y.FingerIndex == user.FingerIndex) == -1))
                        //            {
                        //                BiometricUser biometricUser = new BiometricUser
                        //                {
                        //                    Id = lastUserId + j,
                        //                    PersonId = user.PersonId,
                        //                    FingerIndex = user.FingerIndex,
                        //                    PersonTypeId = user.PersonTypeId,
                        //                    BiometricUserNo = IdGeneratorForIntegration.GetAutoCode(""),
                        //                    CampusId = item.CampusId,
                        //                    InstituteId = item.InstituteId,
                        //                    Status = user.Status,
                        //                    Password = user.Password,
                        //                    PersonName = user.PersonName,
                        //                    Privelage = user.Privelage,
                        //                    TmpData = user.TmpData,
                        //                    Enabled = user.Enabled,
                        //                    MachineNumber = user.MachineNumber
                        //                };
                        //                j++;
                        //                lstBiometricUsers.Add(biometricUser);
                        //            }
                        //        }
                        //        else
                        //        {
                        //            BiometricUser biometricUser = new BiometricUser
                        //            {
                        //                Id = lastUserId + j,
                        //                PersonId = user.PersonId,
                        //                FingerIndex = user.FingerIndex,
                        //                PersonTypeId = user.PersonTypeId,
                        //                BiometricUserNo = IdGeneratorForIntegration.GetAutoCode(""),
                        //                CampusId = item.CampusId,
                        //                InstituteId = item.InstituteId,
                        //                Status = user.Status,
                        //                Password = user.Password,
                        //                PersonName = user.PersonName,
                        //                Privelage = user.Privelage,
                        //                TmpData = user.TmpData,
                        //                MachineNumber = user.MachineNumber,
                        //                Enabled = user.Enabled,
                        //            };
                        //            j++;
                        //            lstBiometricUsers.Add(biometricUser);
                        //        }
                        //    }
                        //    if (lstBiometricUsers.Count > 0)
                        //        await biometricUserRepository.AddRangeAsync(lstBiometricUsers);
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
        }
    }
}
