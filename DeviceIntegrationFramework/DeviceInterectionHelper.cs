using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BioMetrixCore.Utilities
{
    public class DeviceInterectionHelper
    {
        public ICollection<UserInfo> GetAllUser(ZkemClient objZkeeper, int machineNumber)
        {
            string sdwEnrollNumber = string.Empty, sName = string.Empty, sPassword = string.Empty, sTmpData = string.Empty;
            int iPrivilege = 0, iTmpLength = 0, iFlag = 0, idwFingerIndex;
            bool bEnabled = false;

            ICollection<UserInfo> lstFPTemplates = new List<UserInfo>();

            objZkeeper.ReadAllUserID(machineNumber);
            objZkeeper.ReadAllTemplate(machineNumber);

            while (objZkeeper.SSR_GetAllUserInfo(machineNumber, out sdwEnrollNumber, out sName, out sPassword, out iPrivilege, out bEnabled))
            {
                UserInfo fpInfo = new UserInfo();
                fpInfo.MachineNumber = machineNumber;
                fpInfo.PersonId = Convert.ToInt64(sdwEnrollNumber);
                fpInfo.PersonName = sName;
                fpInfo.TmpData = sTmpData;
                fpInfo.Privelage = (byte)iPrivilege;
                fpInfo.Password = sPassword;
                fpInfo.Enabled = bEnabled;
                fpInfo.Status = bEnabled == true ? (byte)1 : (byte)2;

                lstFPTemplates.Add(fpInfo);
            }
            return lstFPTemplates;
        }
        public List<UserInfo> GetAllUserInfo(ZkemClient objZkeeper, int machineNumber)
        {
            string sdwEnrollNumber = string.Empty, sName = string.Empty, sPassword = string.Empty, sTmpData = string.Empty;
            int iPrivilege = 0, iTmpLength = 0, iFlag = 0, idwFingerIndex;
            bool bEnabled = false;

            List<UserInfo> lstFPTemplates = new List<UserInfo>();

            objZkeeper.ReadAllUserID(machineNumber);
            objZkeeper.ReadAllTemplate(machineNumber);

            while (objZkeeper.SSR_GetAllUserInfo(machineNumber, out sdwEnrollNumber, out sName, out sPassword, out iPrivilege, out bEnabled))
            {
                for (idwFingerIndex = 0; idwFingerIndex < 10; idwFingerIndex++)
                {
                    if (objZkeeper.GetUserTmpExStr(machineNumber, sdwEnrollNumber, idwFingerIndex, out iFlag, out sTmpData, out iTmpLength))
                    {
                        UserInfo fpInfo = new UserInfo();
                        fpInfo.MachineNumber = machineNumber;
                        fpInfo.PersonId = Convert.ToInt64(sdwEnrollNumber);
                        fpInfo.PersonName = sName;
                        fpInfo.FingerIndex = idwFingerIndex;
                        fpInfo.TmpData = sTmpData;
                        fpInfo.Privelage = (byte)iPrivilege;
                        fpInfo.Password = sPassword;
                        fpInfo.Enabled = bEnabled;
                        fpInfo.Status = bEnabled == true ? (byte)1 : (byte)2;
                        lstFPTemplates.Add(fpInfo);
                    }
                }

            }
            return lstFPTemplates;
        }
        public ICollection<MachineInfo> GetLogData(ZkemClient objZkeeper, int machineNumber)
        {
            string dwEnrollNumber1 = "";
            int dwVerifyMode = 0;
            int dwInOutMode = 0;
            int dwYear = 0;
            int dwMonth = 0;
            int dwDay = 0;
            int dwHour = 0;
            int dwMinute = 0;
            int dwSecond = 0;
            int dwWorkCode = 0;

            ICollection<MachineInfo> lstEnrollData = new List<MachineInfo>();

            objZkeeper.ReadAllGLogData(machineNumber);

            while (objZkeeper.SSR_GetGeneralLogData(machineNumber, out dwEnrollNumber1, out dwVerifyMode, out dwInOutMode, out dwYear, out dwMonth, out dwDay, out dwHour, out dwMinute, out dwSecond, ref dwWorkCode))
            {
                string inputDate = new DateTime(dwYear, dwMonth, dwDay, dwHour, dwMinute, dwSecond).ToString();

                MachineInfo objInfo = new MachineInfo();
                objInfo.MachineNumber = machineNumber;
                objInfo.IndRegID = int.Parse(dwEnrollNumber1);
                objInfo.DateTimeRecord = inputDate;

                lstEnrollData.Add(objInfo);
            }

            return lstEnrollData;
        }
        public ICollection<UserIDInfo> GetAllUserID(ZkemClient objZkeeper, int machineNumber)
        {
            int dwEnrollNumber = 0;
            int dwEMachineNumber = 0;
            int dwBackUpNumber = 0;
            int dwMachinePrivelage = 0;
            int dwEnabled = 0;

            ICollection<UserIDInfo> lstUserIDInfo = new List<UserIDInfo>();
            var allId = objZkeeper.ReadAllUserID(102);
            while (objZkeeper.GetAllUserID(machineNumber, ref dwEnrollNumber, ref dwEMachineNumber, ref dwBackUpNumber, ref dwMachinePrivelage, ref dwEnabled))
            {
                UserIDInfo userID = new UserIDInfo();
                userID.BackUpNumber = dwBackUpNumber;
                userID.Enabled = dwEnabled;
                userID.EnrollNumber = dwEnrollNumber;
                userID.MachineNumber = dwEMachineNumber;
                userID.Privelage = dwMachinePrivelage;
                lstUserIDInfo.Add(userID);
            }
            return lstUserIDInfo;
        }
        public bool UserActive(ZkemClient objZkeeper, int machineNumber, string userId)
        {
            return objZkeeper.SSR_EnableUser(machineNumber, userId, true);
        }
        public bool UserDeactive(ZkemClient objZkeeper, int machineNumber, string userId)
        {
            return objZkeeper.SSR_EnableUser(machineNumber, userId, false);
        }
        public bool SetUserInfoToMachine(ZkemClient objZkeeper, int machineNumber, string enrollNo, string userName, string password, int privelage, bool enabled)
        {
            objZkeeper.EnableDevice(machineNumber, false);
            objZkeeper.EnableDevice(machineNumber, true);
            return objZkeeper.SSR_SetUserInfo(machineNumber, enrollNo, userName, password, privelage, enabled);
        }
        public bool SetUserTempDataToMachine(ZkemClient objZkeeper, int machineNumber, string enrollNo, int fingerIndex, int flag, string tempData)
        {
            objZkeeper.EnableDevice(machineNumber, false);
            objZkeeper.EnableDevice(machineNumber, true);
            return objZkeeper.SetUserTmpExStr(machineNumber, enrollNo, fingerIndex, flag, tempData);
            //return objZkeeper.SSR_SetUserTmpStr(machineNumber, enrollNo, fingerIndex, tempData);
        }
        public bool DeleteEnrollData(ZkemClient objZkeeper, int dwMachineNumber, string dwEnrollNumber, int dwBackupNumber)
        {
            return objZkeeper.SSR_DeleteEnrollData(dwMachineNumber, dwEnrollNumber, dwBackupNumber);
        }
        public bool DeleteUserFingerpirnt(ZkemClient objZkeeper, int dwMachineNumber, string dwEnrollNumber, int dwFingerIndex)
        {
            return objZkeeper.SSR_DelUserTmp(dwMachineNumber, dwEnrollNumber, dwFingerIndex);
        }
    }
}
