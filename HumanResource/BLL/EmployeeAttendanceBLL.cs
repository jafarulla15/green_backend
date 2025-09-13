using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using CommonService.Functions;
using HumanResource.Common;
using Newtonsoft.Json;
using System.Transactions;

namespace HumanResource.BLL
{
    public class EmployeeAttendanceBLL
    {
        private readonly IRepository<Employee> employeeRepository;
        private readonly IRepository<EmployeeAvailedLeave> employeeAvailedLeaveRepository;
        private readonly IRepository<Designation> designationRepository;
        private readonly IRepository<EmployeeAttendance> employeeAttendanceRepository;
        private readonly IRepository<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNameRepository;
        private readonly IRepository<EmployeeLeaveApplication> employeeLeaveApplicationRepository;
        private readonly IRepository<EmployeeAcquiredLeave> employeeAcquiredLeaveRepository;
        private readonly IRepository<EmployeeAttendanceDetails> employeeAttendanceDetailsRepository;
        private readonly IRepository<EmployeeType> employeeTypeRepository;
        private readonly IRepository<EmployeeSalarySetting> employeeSalarySettingRepository;
        private readonly IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository;
        private readonly IRepository<EmployeeProvidentFundSetting> employeeProvidentFundSettingRepository;
        private readonly IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository;
        private readonly IRepository<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetailsRepository;
        private readonly IRepository<EmployeeAttendanceTimeSchedule> empAttTimeScheduleRepository;

        public EmployeeAttendanceBLL(IRepository<Employee> employeeRepository, IRepository<EmployeeAvailedLeave> employeeAvailedLeaveRepository,
            IRepository<EmployeeAttendance> employeeAttendanceRepository, IRepository<EmployeeAcquiredLeaveName> employeeAcquiredLeaveNameRepository,
            IRepository<EmployeeLeaveApplication> employeeLeaveApplicationRepository, IRepository<EmployeeAcquiredLeave> employeeAcquiredLeaveRepository,
            IRepository<EmployeeAttendanceDetails> employeeAttendanceDetailsRepository, IRepository<EmployeeType> employeeTypeRepository,
            IRepository<EmployeeSalarySetting> employeeSalarySettingRepository, IRepository<EmployeeAllowanceSetting> employeeAllowanceSettingRepository,
            IRepository<EmployeeProvidentFundSetting> employeeProvidentFundSettingRepository, IRepository<EmployeeSalaryPayable> employeeSalaryPayableRepository,
            IRepository<EmployeeAllowanceSettingDetails> employeeAllowanceSettingDetailsRepository, IRepository<EmployeeAttendanceTimeSchedule> empAttTimeScheduleRepository,
            IRepository<Designation> designationRepository)
        {
            this.employeeRepository = employeeRepository;
            this.employeeAvailedLeaveRepository = employeeAvailedLeaveRepository;
            this.designationRepository = designationRepository;
            this.employeeAttendanceRepository = employeeAttendanceRepository;
            this.employeeAcquiredLeaveNameRepository = employeeAcquiredLeaveNameRepository;
            this.employeeLeaveApplicationRepository = employeeLeaveApplicationRepository;
            this.employeeAcquiredLeaveRepository = employeeAcquiredLeaveRepository;
            this.employeeAttendanceDetailsRepository = employeeAttendanceDetailsRepository;
            this.employeeTypeRepository = employeeTypeRepository;
            this.employeeSalarySettingRepository = employeeSalarySettingRepository;
            this.employeeAllowanceSettingRepository = employeeAllowanceSettingRepository;
            this.employeeProvidentFundSettingRepository = employeeProvidentFundSettingRepository;
            this.employeeSalaryPayableRepository = employeeSalaryPayableRepository;
            this.employeeAllowanceSettingDetailsRepository = employeeAllowanceSettingDetailsRepository;
            this.empAttTimeScheduleRepository = empAttTimeScheduleRepository;
        }
        public async Task<ResponseMessage> CreateEmployeeAttendence(EmployeeAttendenceSheet models,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                if (models.Employees != null)
                {
                    using (TransactionScope transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                    {
                        //CodeAndId availedLeaveId = await IdGenerator.GenerateBaseClassIdAsync<EmployeeAvailedLeave>
                        // (await employeeAvailedLeaveRepository.GetAsync(), token.CampusID, token.InstituteID, accessToken);
                        //List<HolidaySetting> holidaySettings = new List<HolidaySetting>();
                        //List<HolidaySetting> holidaySettingsData = await ApiHelper.ApiPostAsync<List<HolidaySetting>>("0", "HolidaySetting/search", accessToken);
                        //AcademicYear academicYear = await DataController.GetCampusDataIfHasElseInstituteData<AcademicYear>(
                        //    x => x.StartDate.Date <= DateTime.UtcNow.Date && x.EndDate >= DateTime.UtcNow.Date, token);
                        List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
                        AcademicYear academicYear = academicYears.FindAll(x => x.StartDate.Date <= models.AttendenceDate.Date
                           && x.EndDate >= models.AttendenceDate.Date).FirstOrDefault();
                        long AcademicYearId = academicYear.Id;
                        //long i = 1;
                        //DateTime currentDate = models.AttendenceDate;
                        //DateTime lastDateOfSetting = models.AttendenceDate;
                        List<EmployeeAttendance> employeeAttendances = new List<EmployeeAttendance>();
                        //EmployeeAttendanceTimeSchedule timeSchedule = await empAttTimeScheduleRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID
                        //&& x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
                        //do
                        //{
                        //    List<HolidaySetting> availabledHolidaySetting = holidaySettingsData.Where(x =>
                        //    JsonConvert.DeserializeObject<List<int>>(x.ApplicableFor).Contains(1)
                        //    && !holidaySettings.Select(x2 => x2.Id).Contains(x.Id) &&
                        //    x.LeaveFromDate.Date <= currentDate.AddDays(i).Date
                        //    && x.LeaveToDate.Date >= currentDate.AddDays(i).Date
                        //    && x.AcademicYearId == AcademicYearId && x.Status == (byte)Status.Active).ToList();
                        //    if (availabledHolidaySetting.Count > 0)
                        //    {
                        //        holidaySettings.AddRange(availabledHolidaySetting);
                        //        lastDateOfSetting = holidaySettings.OrderBy(x => x.LeaveToDate).LastOrDefault().LeaveToDate;
                        //    }
                        //    currentDate = currentDate.AddDays(1);
                        //} while (currentDate <= lastDateOfSetting);
                        CodeAndId employeeAttendancesCodeAndId = await IdGenerator.GenerateBaseClassIdAsync(await employeeAttendanceRepository.GetAsync(),
                            models.CampusId > 0 ? (long)models.CampusId : token.CampusID,
                            models.InstituteId > 0 ? (long)models.InstituteId : token.InstituteID, accessToken);
                        long detailsId = await IdGenerator.GenerateChildClassIdAsync<EmployeeAttendanceDetails>
                                (await employeeAttendanceDetailsRepository.GetAsync());
                        byte dayType = 0;
                        List<HolidaySetting> holidaySettingsData = await ApiHelper.ApiPostAsync<List<HolidaySetting>>("0", "HolidaySetting/search", accessToken);
                        HolidaySetting availabledHoliday = holidaySettingsData.Where(x => JsonConvert.DeserializeObject<List<int>>(x.ApplicableFor).Contains(1)
                        && x.LeaveFromDate.Date <= models.AttendenceDate.Date && x.LeaveToDate.Date >= models.AttendenceDate.Date
                        && x.AcademicYearId == academicYear.Id && x.Status == (byte)Status.Active).FirstOrDefault();
                        if (availabledHoliday != null)
                            dayType = availabledHoliday.DayTypeId;
                        else
                            dayType = (byte)DayType.WorkingDay;
                        EmployeeAttendance employeeAttendance = new EmployeeAttendance()
                        {
                            Id = employeeAttendancesCodeAndId.Id + 1,
                            CampusId = token.CampusID,
                            InstituteId = token.InstituteID,
                            EmployeeAttendanceNo = employeeAttendancesCodeAndId.No,
                            ShiftSectionId = null,
                            Status = (byte)Status.Active,
                            AcademicYearId = AcademicYearId,
                            DayTypeId = dayType,
                            Date = AppHelper.GetDateWithTimeSpan(models.AttendenceDate)
                        };
                        HistoryDetector.DetectChangesOnRowAction<EmployeeAttendance>("Create", employeeAttendance, token);
                        employeeAttendances.Add(employeeAttendance);
                        List<EmployeeAttendanceDetails> lstEmployeeAttendanceDetails = new List<EmployeeAttendanceDetails>();
                        foreach (EmpployeeWithAttendanceStatus model in models.Employees)
                        {
                            EmployeeAttendanceDetails employeeAttendanceDetails = new EmployeeAttendanceDetails
                            {
                                EmployeeAttendenceId = employeeAttendance.Id,
                                EmployeeId = (long)model.Id,
                                Id = detailsId + 1,
                                InTime = model.Attendance != false ? model.InTime : new TimeSpan(0, 0, 0, 0),
                                OutTime = model.Attendance != false ? model.OutTime : new TimeSpan(0, 0, 0, 0),
                                StatusId = model.StatusId,
                                TypeId = model.TypeId
                            };
                            detailsId++;
                            lstEmployeeAttendanceDetails.Add(employeeAttendanceDetails);
                            //if (model.IsInLeave)
                            //{
                            //    EmployeeLeaveApplication employeeLeaveApplication = await employeeLeaveApplicationRepository.FilterOneAsync(x =>
                            //        x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                            //        && x.EmployeeId == model.Id && x.LeaveNameId == model.LeaveNameId
                            //        && x.Status == (byte)LeaveApplicationStatus.Approved
                            //        && models.AttendenceDate.Date >= ((DateTime)x.ApprovedForm).Date
                            //        && models.AttendenceDate.Date <= ((DateTime)x.ApprovedTo).Date);

                            //    if (employeeLeaveApplication != null)
                            //    {
                            //        EmployeeAvailedLeave oldAvailedLeave = await employeeAvailedLeaveRepository.FilterOneAsync(x =>
                            //            x.InstituteId == token.InstituteID && x.CampusId == token.CampusID
                            //            && x.EmployeeId == model.Id && x.LeaveNameId == model.LeaveNameId
                            //            && x.AvailedTo.AddDays(1).Date == models.AttendenceDate.Date);
                            //        if (oldAvailedLeave != null)
                            //        {
                            //            oldAvailedLeave.AvailedTo = models.AttendenceDate;
                            //            await employeeAvailedLeaveRepository.UpdateAsync(oldAvailedLeave);
                            //        }
                            //        else
                            //        {
                            //            EmployeeAvailedLeave employeeAvailedLeave = new EmployeeAvailedLeave
                            //            {
                            //                Id = availedLeaveId.Id + 1,
                            //                EmployeeAvailedLeaveNo = availedLeaveId.No,
                            //                InstituteId = token.InstituteID,
                            //                CampusId = token.CampusID,
                            //                LeaveNameId = (long)model.LeaveNameId,
                            //                EmployeeId = (long)model.Id,
                            //                AvailedFrom = models.AttendenceDate,
                            //                AvailedTo = models.AttendenceDate,
                            //                Status = (byte)Status.Active
                            //            };
                            //            availedLeaveId.Id++;
                            //            await employeeAvailedLeaveRepository.AddAsync(employeeAvailedLeave);
                            //        }
                            //    }

                            //    employeeAttendanceDetails.TypeId = (byte)AttendanceStatus.Late;
                            //    employeeAttendanceDetails.StatusId = (byte)AttendanceStatus.Leave;
                            //}
                            //else
                            //{
                            //    //employeeAttendanceDetails.TypeId = model.Attendance ? (byte)Attendance.Present : (byte)Attendance.NotPresent;
                            //    //employeeAttendanceDetails.StatusId = model.Attendance ? (byte)Attendance.Present : (byte)Attendance.Absent;
                            //    byte typeId = GetAttendanceStatus(timeSchedule, model.Attendance, model.InTime, model.OutTime, false, false);
                            //    employeeAttendanceDetails.TypeId = typeId;
                            //    employeeAttendanceDetails.StatusId = typeId == (byte)AttendanceStatus.Late || typeId == (byte)AttendanceStatus.Absent ? (byte)AttendanceStatus.Present : (byte)AttendanceStatus.Absent;

                            //}
                            //lstEmployeeAttendanceDetails.Add(employeeAttendanceDetails);
                        }
                        //if (holidaySettings.Count > 0)
                        //{
                        //    holidaySettings = holidaySettings.OrderBy(x => x.DayTypeId).ToList();
                        //    foreach (HolidaySetting holidaySetting in holidaySettings)
                        //    {
                        //        DateTime attendanceDate = holidaySetting.LeaveFromDate;
                        //        while (attendanceDate.Date <= holidaySetting.LeaveToDate.Date)
                        //        {
                        //            EmployeeAttendance ifAlreadyCreated = employeeAttendances.FirstOrDefault(x => x.Date.Date == attendanceDate.Date);
                        //            if (ifAlreadyCreated == null)
                        //            {
                        //                employeeAttendancesCodeAndId = await IdGenerator.GenerateBaseClassIdAsync(employeeAttendances, models.CampusId > 0 ?
                        //                    (long)models.CampusId : token.CampusID, models.InstituteId > 0 ? (long)models.InstituteId : token.InstituteID, accessToken);

                        //                EmployeeAttendance holidayEmployeeAttendance = new EmployeeAttendance()
                        //                {
                        //                    Id = employeeAttendancesCodeAndId.Id + 1,
                        //                    CampusId = token.CampusID,
                        //                    InstituteId = token.InstituteID,
                        //                    EmployeeAttendanceNo = employeeAttendancesCodeAndId.No,
                        //                    ShiftSectionId = null,
                        //                    Status = (byte)Status.Active,
                        //                    AcademicYearId = AcademicYearId,
                        //                    DayTypeId = holidaySetting.DayTypeId,
                        //                    Date = attendanceDate
                        //                };
                        //                (holidayEmployeeAttendance, models.ActionName) = HistoryDetector.DetectChangesOnRowAction<EmployeeAttendance>("Create", holidayEmployeeAttendance, token);
                        //                employeeAttendances.Add(holidayEmployeeAttendance);
                        //                foreach (EmpployeeWithAttendanceStatus model in models.Employees)
                        //                {
                        //                    if (model.TerminateDate != null && ((DateTime)model.TerminateDate).Date < attendanceDate.Date)
                        //                    {
                        //                        continue;
                        //                    }
                        //                    EmployeeAttendanceDetails employeeAttendanceDetails = new EmployeeAttendanceDetails
                        //                    {
                        //                        Id = detailsId + 1,
                        //                        EmployeeAttendenceId = holidayEmployeeAttendance.Id,
                        //                        StatusId = (byte)AttendanceStatus.Present,
                        //                        TypeId = (byte)AttendanceStatus.Late,
                        //                        EmployeeId = (long)model.Id
                        //                    };
                        //                    detailsId++;
                        //                    if (model.Attendance || model.IsInLeave)
                        //                    {
                        //                        employeeAttendanceDetails.StatusId = (byte)AttendanceStatus.Present;
                        //                        employeeAttendanceDetails.TypeId = (byte)AttendanceStatus.Late;
                        //                    }
                        //                    else
                        //                    {
                        //                        employeeAttendanceDetails.StatusId = (byte)AttendanceStatus.Absent;
                        //                        employeeAttendanceDetails.TypeId = (byte)AttendanceStatus.Late;
                        //                    }
                        //                    lstEmployeeAttendanceDetails.Add(employeeAttendanceDetails);
                        //                }
                        //            }
                        //            attendanceDate = attendanceDate.AddDays(1);
                        //        }
                        //    }
                        //}
                        if (lstEmployeeAttendanceDetails.Count > 0)
                        {
                            List<EmployeeAttendanceDetails> result = await employeeAttendanceDetailsRepository.AddRangeAsync(lstEmployeeAttendanceDetails);
                            List<EmployeeAttendance> employeeAttendanceResult = await employeeAttendanceRepository.AddRangeAsync(employeeAttendances);
                            if (result.Count > 0 && employeeAttendanceResult.Count > 0)
                            {
                                transaction.Complete();
                                response.Message = "Employee attendence created successfully.";
                                response.ResponseObj = result;
                                response.StatusCode = (byte)StatusCode.Success;
                            }
                        }
                        else
                        {
                            response.Message = "Employee attendence created failed.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to add employee attendence! Please try again...";
            }
            return response;
        }
        public async Task<ResponseMessage> UpdateEmployeeAttendence(EmployeeAttendenceSheet models,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                if (models != null)
                {
                    List<EmployeeAttendanceDetails> lstEmployeeAttendanceDetails = new List<EmployeeAttendanceDetails>();
                    List<EmployeeAttendanceDetails> addLstEmployeeAttendanceDetails = new List<EmployeeAttendanceDetails>();
                    List<HolidaySetting> holidaySettings = new List<HolidaySetting>();
                    List<HolidaySetting> holidaySettingsData = await DataController.GetDataList<HolidaySetting>(token);
                    EmployeeAttendance employeeAttendance = await employeeAttendanceRepository.GetAsync(models.Id);
                    var oldEmployeeAttendance = HistoryDetector.CloneObject<EmployeeAttendance>(employeeAttendance);

                    if (employeeAttendance != null)
                    {
                        bool isChanges = false;
                        DateTime currentDate = models.AttendenceDate;
                        DateTime lastDateOfSetting = models.AttendenceDate;
                        if (employeeAttendance.DayTypeId == (byte)DayType.WorkingDay)
                        {
                            do
                            {
                                List<HolidaySetting> availabledHolidaySetting = holidaySettingsData.Where(x =>
                                JsonConvert.DeserializeObject<List<int>>(x.ApplicableFor).Contains(1)
                                && !holidaySettings.Select(x2 => x2.Id).Contains(x.Id) &&
                                x.LeaveFromDate.Date <= models.AttendenceDate.AddDays(1).Date
                                && x.LeaveToDate.Date >= models.AttendenceDate.AddDays(1).Date
                                && x.AcademicYearId == employeeAttendance.AcademicYearId && x.Status == (byte)Status.Active).ToList();
                                if (availabledHolidaySetting.Count > 0)
                                {
                                    holidaySettings.AddRange(availabledHolidaySetting);
                                    lastDateOfSetting = holidaySettings.OrderBy(x => x.LeaveToDate).LastOrDefault().LeaveToDate;
                                }
                                currentDate = currentDate.AddDays(1);
                            } while (currentDate <= lastDateOfSetting);
                        }
                        else
                        {
                            HolidaySetting holidaySetting = holidaySettingsData.FirstOrDefault(x =>
                                        JsonConvert.DeserializeObject<List<int>>(x.ApplicableFor).Contains(1)
                                        && (x.LeaveFromDate).Date <= models.AttendenceDate.Date
                                        && (x.LeaveToDate).Date >= models.AttendenceDate.Date
                                        && x.AcademicYearId == models.AcademicYearId && x.Status == (byte)Status.Active);
                            holidaySettings.Add(holidaySetting);
                        }
                        HistoryDetector.ObjectChangeDetector<EmployeeAttendance>
                            (oldEmployeeAttendance, employeeAttendance, token, out isChanges);
                        long employeeAttendanceDetailsId = 0;
                        foreach (EmpployeeWithAttendanceStatus model in models.Employees)
                        {
                            if (!model.IsInLeave)
                            {
                                if (employeeAttendance.DayTypeId != (byte)DayType.WorkingDay)
                                {
                                    EmployeeAttendanceDetails employeeAttendanceDetails = await employeeAttendanceDetailsRepository.GetAsync(model.EmployeeAttendanceDetailsId);
                                    EmployeeAttendance attendance = await employeeAttendanceRepository.FilterOneAsync(x =>
                                        x.Date.Date == models.AttendenceDate.AddDays(-1).Date && x.InstituteId == token.InstituteID && x.CampusId == token.CampusID);
                                    EmployeeAttendanceDetails oldEmployeeAttendanceDetails = await employeeAttendanceDetailsRepository.FilterOneAsync(x =>
                                    x.EmployeeId == model.Id && attendance.Id == x.EmployeeAttendenceId);

                                    if (model.Attendance)
                                    {
                                        employeeAttendanceDetails.StatusId = (byte)AttendanceStatus.Overday;
                                        employeeAttendanceDetails.TypeId = oldEmployeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present ?
                                            (byte)AttendanceStatus.Present : (byte)AttendanceStatus.Late;
                                    }
                                    else
                                    {
                                        employeeAttendanceDetails.StatusId = oldEmployeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present ?
                                            (byte)AttendanceStatus.Present : (byte)AttendanceStatus.Absent;
                                        employeeAttendanceDetails.TypeId = (byte)AttendanceStatus.Late;
                                    }
                                    lstEmployeeAttendanceDetails.Add(employeeAttendanceDetails);
                                }
                                else
                                {
                                    EmployeeAttendance oldAttendance = await employeeAttendanceRepository.FilterOneAsync(x =>
                                                x.Date.Date == models.AttendenceDate.Date && x.InstituteId == token.InstituteID
                                                && x.CampusId == token.CampusID);
                                    EmployeeAttendanceDetails employeeAttendanceDetails = await employeeAttendanceDetailsRepository.FilterOneAsync(x =>
                                        x.EmployeeId == model.Id && oldAttendance.Id == x.EmployeeAttendenceId);
                                    if (employeeAttendanceDetails != null)
                                    {
                                        employeeAttendanceDetails.TypeId = model.Attendance ? (byte)AttendanceStatus.Present : (byte)AttendanceStatus.Late;
                                        employeeAttendanceDetails.StatusId = model.Attendance ? (byte)AttendanceStatus.Present : (byte)AttendanceStatus.Absent;
                                        lstEmployeeAttendanceDetails.Add(employeeAttendanceDetails);
                                    }
                                    else if (!(model.EmployeeAttendanceDetailsId > 0))
                                    {
                                        employeeAttendanceDetailsId = await IdGenerator.GenerateChildClassIdAsync<EmployeeAttendanceDetails>
                                            (await employeeAttendanceDetailsRepository.GetAsync());
                                        EmployeeAttendanceDetails addEmployeeAttendanceDetails = new EmployeeAttendanceDetails
                                        {
                                            EmployeeAttendenceId = employeeAttendance.Id,
                                            EmployeeId = (long)model.Id,
                                            Id = employeeAttendanceDetailsId + 1,
                                            TypeId = model.Attendance ? (byte)AttendanceStatus.Present : (byte)AttendanceStatus.Late,
                                            StatusId = model.Attendance ? (byte)AttendanceStatus.Present : (byte)AttendanceStatus.Absent
                                        };
                                        employeeAttendanceDetailsId++;
                                        addLstEmployeeAttendanceDetails.Add(addEmployeeAttendanceDetails);
                                    }
                                    holidaySettings = holidaySettings.OrderBy(x => x.DayTypeId).ToList();
                                    foreach (HolidaySetting holidaySetting in holidaySettings)
                                    {
                                        DateTime attendanceDate = holidaySetting.LeaveFromDate;
                                        while (attendanceDate.Date <= holidaySetting.LeaveToDate.Date)
                                        {
                                            EmployeeAttendance attendance = await employeeAttendanceRepository.FilterOneAsync(x =>
                                                x.Date.Date == attendanceDate.Date && x.InstituteId == token.InstituteID
                                                && x.CampusId == token.CampusID);
                                            EmployeeAttendanceDetails oldEmployeeAttendanceDetails = await employeeAttendanceDetailsRepository.FilterOneAsync(x =>
                                                x.EmployeeId == model.Id && attendance.Id == x.EmployeeAttendenceId);
                                            if (oldEmployeeAttendanceDetails != null)
                                            {
                                                EmployeeAttendanceDetails ifAlreadyUpdated = lstEmployeeAttendanceDetails.FirstOrDefault(x => x.Id == oldEmployeeAttendanceDetails.Id);
                                                if (ifAlreadyUpdated == null)
                                                {
                                                    oldEmployeeAttendanceDetails.TypeId = (byte)AttendanceStatus.Late;
                                                    oldEmployeeAttendanceDetails.StatusId = model.Attendance ? (byte)AttendanceStatus.Present : (byte)AttendanceStatus.Absent;
                                                    lstEmployeeAttendanceDetails.Add(oldEmployeeAttendanceDetails);
                                                }
                                            }
                                            else
                                            {
                                                EmployeeAttendanceDetails addEmployeeAttendanceDetails = new EmployeeAttendanceDetails
                                                {
                                                    EmployeeAttendenceId = attendance.Id,
                                                    EmployeeId = (long)model.Id,
                                                    Id = employeeAttendanceDetailsId + 1,
                                                    TypeId = (byte)AttendanceStatus.Late,
                                                    StatusId = model.Attendance ? (byte)AttendanceStatus.Present : (byte)AttendanceStatus.Absent
                                                };
                                                employeeAttendanceDetailsId++;
                                                addLstEmployeeAttendanceDetails.Add(addEmployeeAttendanceDetails);
                                            }
                                            attendanceDate = attendanceDate.AddDays(1);
                                        }
                                    }
                                }
                            }
                        }
                        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                        {
                            EmployeeAttendance result = null;
                            if (isChanges)
                                await employeeAttendanceRepository.UpdateAsync(employeeAttendance);

                            await employeeAttendanceDetailsRepository.UpdateRangeAsync(lstEmployeeAttendanceDetails);
                            await employeeAttendanceDetailsRepository.AddRangeAsync(addLstEmployeeAttendanceDetails);
                            transaction.Complete();
                            response.Message = "Employee attendence update successfully.";
                            response.ResponseObj = result;
                            response.StatusCode = (byte)StatusCode.Success;
                        }
                    }
                    else
                    {
                        response.Message = "Employee attendence update failed.";
                        response.StatusCode = (byte)StatusCode.Failed;
                    }
                }
            }
            catch (Exception e)
            {
                response.Message = "Failed to Update employee attendence! Please try again...";
            }
            return response;
        }
        public async Task<EmployeeAttendenceSheet> GenerateAttendenceSheet(DateTime date, byte attType, UserAuthorization token, ResponseMessage response, string accessToken)
        {
            try
            {
                EmployeeAddDataViewModel model = await ApiHelper.ApiPostAsync<EmployeeAddDataViewModel>("0", "Campuses/logInfoSearch", accessToken);
                EmployeeAttendenceSheet employeeAttendenceSheet = new EmployeeAttendenceSheet()
                {
                    CampusName = model.Campus.CampusName,
                    InstituteName = model.Institute.InstituteName,
                    AttendenceDateString = Formater.FormatDateddMMyyyy(date) + '-' + Formater.GetDayName(date),
                    AttendenceDate = date
                };
                List<Employee> employees = await DataController.GetDataList<Employee>(token);
                employees = employees.Where(x => x.JoiningDate.Date <= date.Date &&
                (x.TerminationDate != null ? ((DateTime)x.TerminationDate).Date >= date.Date :
                x.ObjActionHistory.SuspendedDate != null ? ((DateTime)x.ObjActionHistory.SuspendedDate).Date >= date.Date :
                x.Status == (byte)EmployeeStatus.Approved)).ToList();
                if (employees.Count > 0)
                {
                    if (attType == 1)
                    {
                        List<EmpployeeWithAttendanceStatus> empployeesWithAttendanceStatus = await GetEmployeeAttendanceSheet(employees, date, accessToken);

                        employeeAttendenceSheet.Employees = empployeesWithAttendanceStatus;

                        return employeeAttendenceSheet;
                    }
                    else if (attType == 2)
                    {
                        List<EmpployeeWithAttendanceStatus> empployeesWithAttendanceStatus = await GetEmployeeBioAttendanceSheet(employees, date, token, accessToken);

                        employeeAttendenceSheet.Employees = empployeesWithAttendanceStatus;

                        return employeeAttendenceSheet;
                    }

                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return null;
        }
        public async Task<ResponseMessage> SearchEmployeeAttendanceByDate(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                DateTime date = JsonConvert.DeserializeObject<DateTime>(requestObject.Content);
                EmployeeAttendance employeeAttendance = await employeeAttendanceRepository.FilterOneAsync(x => x.Date.Date == date
                    && x.CampusId == token.CampusID && x.InstituteId == token.InstituteID);
                EmployeeAddDataViewModel model = await ApiHelper.ApiPostAsync<EmployeeAddDataViewModel>("0", "Campuses/logInfoSearch", accessToken);
                if (employeeAttendance != null)
                {
                    EmployeeAttendenceSheet employeeAttendenceSheet = new EmployeeAttendenceSheet()
                    {
                        Id = employeeAttendance.Id,
                        CampusName = model.Campus.CampusName,
                        InstituteName = model.Institute.InstituteName,
                        AttendenceDateString = Formater.FormatDateddMMyyyy(employeeAttendance.Date) + '-' + Formater.GetDayName(date),
                        AttendenceDate = employeeAttendance.Date,
                        AcademicYearId = employeeAttendance.AcademicYearId
                    };
                    List<EmpployeeWithAttendanceStatus> empployeesWithAttendanceStatus = new List<EmpployeeWithAttendanceStatus>();
                    List<EmployeeAttendanceDetails> lstEmployeeAttendanceDetails = await employeeAttendanceDetailsRepository.FilterListAsync
                        (x => x.EmployeeAttendenceId == employeeAttendance.Id);
                    foreach (EmployeeAttendanceDetails employeeAttendanceDetails in lstEmployeeAttendanceDetails)
                    {
                        Employee employee = await employeeRepository.GetAsync(employeeAttendanceDetails.EmployeeId);
                        EmpployeeWithAttendanceStatus empployeeWithAttendanceStatus = new EmpployeeWithAttendanceStatus
                        {
                            DesignationId = employee.DesignationId,
                            DesignationName = designationRepository.Get(employee.DesignationId).DesignationName,
                            Email = employee.Email,
                            Id = employee.Id,
                            EmployeeName = employee.EmployeeName,
                            EmployeeNo = employee.EmployeeNo,
                            InstituteId = employee.InstituteId,
                            EmployeeAttendanceDetailsId = employeeAttendanceDetails.Id,
                            InTime = employeeAttendanceDetails.InTime,
                            OutTime = employeeAttendanceDetails.OutTime
                        };
                        if ((employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present &&
                        employeeAttendanceDetails.TypeId == (byte)AttendanceStatus.Present) ||
                            employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Overday)
                        {
                            empployeeWithAttendanceStatus.Attendance = true;
                        };
                        EmployeeLeaveApplication employeeLeaveApplication = await employeeLeaveApplicationRepository.FilterOneAsync(x =>
                            x.EmployeeId == employee.Id && x.Status == (byte)LeaveApplicationStatus.Approved
                            && ((DateTime)x.ApprovedForm).Date <= employeeAttendance.Date.Date && ((DateTime)x.ApprovedTo).Date >= employeeAttendance.Date.Date);

                        if (employeeLeaveApplication != null)
                        {
                            empployeeWithAttendanceStatus.IsInLeave = true;
                            var aquiredLeaveName = await employeeAcquiredLeaveNameRepository.GetAsync(employeeLeaveApplication.LeaveNameId);
                            empployeeWithAttendanceStatus.LeaveName = aquiredLeaveName.Name;
                            empployeeWithAttendanceStatus.LeaveNameId = employeeLeaveApplication.LeaveNameId;
                            empployeeWithAttendanceStatus.LeaveSequence = aquiredLeaveName.Sequence;
                        };
                        empployeesWithAttendanceStatus.Add(empployeeWithAttendanceStatus);
                    }
                    List<Employee> employees = await DataController.GetDataList<Employee>(token);
                    employees = employees.Where(x => x.JoiningDate.Date <= employeeAttendance.Date.Date &&
                        !lstEmployeeAttendanceDetails.Select(x2 => x2.EmployeeId).Contains(x.Id) && x.Status == (byte)EmployeeStatus.Approved).ToList();
                    empployeesWithAttendanceStatus.AddRange(await GetEmployeeAttendanceSheet(employees, employeeAttendance.Date, accessToken));
                    employeeAttendenceSheet.Employees = empployeesWithAttendanceStatus;
                    response.StatusCode = (byte)StatusCode.Success;
                    response.ResponseObj = employeeAttendenceSheet;
                }

                else
                {
                    response.Message = "Sorry! Not found any employee";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> searchEmployeeAttendanceForTable(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                (List<EmployeeAttendance> employeeAttendances, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<EmployeeAttendance>("Date", requestObject.Content, token);
                if (employeeAttendances.Count > 0)
                {
                    List<EmpployeeAttendanceDetailsViewModel> empployeeAttendanceDetailsViewModels = new List<EmpployeeAttendanceDetailsViewModel>();

                    List<HolidaySetting> holidaySettingsData = await DataController.GetDataList<HolidaySetting>(token);
                    foreach (EmployeeAttendance employeeAttendance in employeeAttendances)
                    {
                        List<EmployeeAttendanceDetails> employeeAttendanceDetails = await employeeAttendanceDetailsRepository.FilterListAsync(
                            x => x.EmployeeAttendenceId == employeeAttendance.Id);
                        EmpployeeAttendanceDetailsViewModel empployeeAttendanceDetailsViewModel = new EmpployeeAttendanceDetailsViewModel
                        {
                            Id = employeeAttendance.Id,
                            DateString = Formater.FormatDateddMMyyyy(employeeAttendance.Date)
                            + " - " + Formater.GetDayShortName(employeeAttendance.Date),
                            Date = employeeAttendance.Date,
                            EmployeeCount = employeeAttendanceDetails.Count(),
                            DayTypeName = Formater.GetEnumValueDescription<DayType>(employeeAttendance.DayTypeId)
                        };
                        HolidaySetting holidaySetting = holidaySettingsData.Where(x => (x.LeaveFromDate).Date
                                <= employeeAttendance.Date.Date
                                && JsonConvert.DeserializeObject<int[]>(x.ApplicableFor).Contains(1)
                                && (x.LeaveToDate).Date >= employeeAttendance.Date.Date
                                && x.AcademicYearId == employeeAttendance.AcademicYearId && x.Status == (byte)Status.Active)
                                .FirstOrDefault();
                        AttendanceSummery attendanceSummery = new AttendanceSummery
                        {
                            Absent = employeeAttendanceDetails.Where(x => x.StatusId == (byte)AttendanceStatus.Absent).Count(),
                            Present = employeeAttendanceDetails.Where(x => x.StatusId == (byte)AttendanceStatus.Present).Count(),
                            Leave = employeeAttendanceDetails.Where(x => x.StatusId == (byte)AttendanceStatus.Leave).Count()
                        };
                        if (holidaySetting == null)
                        {
                            attendanceSummery.IsWeekend = false;
                        }
                        else
                        {
                            attendanceSummery.Present = employeeAttendanceDetails.Where(x => x.StatusId == (byte)AttendanceStatus.Overday).Count();
                            attendanceSummery.Leave = employeeAttendanceDetails.Where(x => x.StatusId == (byte)AttendanceStatus.Present).Count();
                            attendanceSummery.IsWeekend = true;
                        }
                        empployeeAttendanceDetailsViewModel.AttendanceSummery = attendanceSummery;
                        empployeeAttendanceDetailsViewModels.Add(empployeeAttendanceDetailsViewModel);
                    }
                    response.ResponseObj = new { data = empployeeAttendanceDetailsViewModels, monthYearSelector };
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found employee attendence.";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> SearchDetails(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                List<EmployeeAttendance> data = await DataController.GetDataList<EmployeeAttendance>(token);
                if (data.Count() > 0)
                {
                    var employeeAttendances = data.Where(x => Convert.ToDateTime(x.Date).Date
                        == Convert.ToDateTime(JsonConvert.DeserializeObject<DateTime>(requestObject.Content)).Date);
                    List<EmpployeeWithAttendanceStatus> empployeesWithAttendanceStatus = new List<EmpployeeWithAttendanceStatus>();
                    foreach (EmployeeAttendance employeeAttendance in employeeAttendances)
                    {
                        List<EmployeeAttendanceDetails> employeeAttendanceDetails = await employeeAttendanceDetailsRepository.FilterListAsync(
                                x => employeeAttendance.Id == x.EmployeeAttendenceId);
                        foreach (EmployeeAttendanceDetails item in employeeAttendanceDetails)
                        {
                            Employee employee = await employeeRepository.GetAsync(item.EmployeeId);
                            if (employee != null)
                            {
                                Designation designation = await designationRepository.GetAsync(employee.DesignationId);
                                EmpployeeWithAttendanceStatus empployeeWithAttendanceStatus = new EmpployeeWithAttendanceStatus
                                {
                                    EmployeeAttendanceDetailsId = item.Id,
                                    CampusId = employee.CampusId,
                                    DesignationId = employee.DesignationId,
                                    DesignationName = designation.DesignationName,
                                    Email = employee.Email,
                                    Id = employee.Id,
                                    EmployeeName = employee.EmployeeName,
                                    EmployeeNo = employee.EmployeeNo,
                                    EmployeeTypeName = employeeTypeRepository.Get(designation.EmployeeTypeId).Name,
                                    EmployeeTypeId = designation.EmployeeTypeId,
                                    InstituteId = employee.InstituteId,
                                    MobileNo = employee.MobileNo,
                                    AttendanceStatus = Formater.GetEnumValueDescription<AttendanceStatus>(item.StatusId),
                                    Status = item.StatusId,
                                    InTimeString = Formater.FormatTime12Hour(item.InTime),
                                    OutTimeString = Formater.FormatTime12Hour(item.OutTime)
                                };
                                empployeesWithAttendanceStatus.Add(empployeeWithAttendanceStatus);
                            }
                        }
                    }
                    response.ResponseObj = empployeesWithAttendanceStatus.OrderBy(e => e.EmployeeTypeId).ToList();
                    response.StatusCode = (byte)StatusCode.Success;
                }
                else
                {
                    response.Message = "Sorry! Not found any employee";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> Delete(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token)
        {
            try
            {
                long id = JsonConvert.DeserializeObject<long>(requestObject.Content);
                EmployeeAttendance employeeAttendance = await employeeAttendanceRepository.GetAsync(id);
                if (employeeAttendance != null && DataController.IsReturnable(employeeAttendance, token))
                {
                    await employeeAttendanceRepository.DeleteAsync(employeeAttendance);

                    List<EmployeeAttendanceDetails> lstEmployeeAllowanceSettingDetails = await employeeAttendanceDetailsRepository
                            .FilterListAsync(x => x.EmployeeAttendenceId == employeeAttendance.Id);
                    await employeeAttendanceDetailsRepository.DeleteRangeAsync(lstEmployeeAllowanceSettingDetails);
                    response.StatusCode = (byte)StatusCode.Success;
                    response.Message = "Employee attendances deleted successfully";
                    response.ResponseObj = employeeAttendance;
                }
                else
                {
                    response.Message = "Sorry! Not found any employee";
                    response.StatusCode = (byte)StatusCode.NotFound;
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> AttendanceSummery(RequestMessage requestObject, ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                (List<EmployeeAttendance> data, MonthYearSelector monthYearSelector) =
                    await DataController.GetFilteredDataWithMonthAndYears<EmployeeAttendance>("Date", requestObject.Content, token);

                List<EmployeeAttendanceDetails> lstEmployeeAttendanceDetails = await employeeAttendanceDetailsRepository
                    .FilterListAsync(x => data.Select(id => id.Id).Contains(x.EmployeeAttendenceId));
                var employeeAttendances = lstEmployeeAttendanceDetails.GroupBy(x => x.EmployeeId).ToList();
                if (data.Count > 0)
                {
                    EmpployeeAttendanceSummeryViewModel empployeeAttendanceSummeryViewModel = new EmpployeeAttendanceSummeryViewModel
                    {
                        GovernmentHoliday = data.Where(x => x.DayTypeId == (byte)DayType.GovernmentHoliday).ToList().Count(),
                        InternalHoliday = data.Where(x => x.DayTypeId == (byte)DayType.InternalHoliday).ToList().Count(),
                        NationalHoliday = data.Where(x => x.DayTypeId == (byte)DayType.NationalHoliday).ToList().Count(),
                        Weekend = data.Where(x => x.DayTypeId == (byte)DayType.Weekend).ToList().Count()
                    };

                    double totalDaysOfMonth = DateTime.DaysInMonth(data.FirstOrDefault().Date.Year, data.FirstOrDefault().Date.Month);
                    empployeeAttendanceSummeryViewModel.TotalDays = totalDaysOfMonth;
                    empployeeAttendanceSummeryViewModel.WorkingDay = totalDaysOfMonth - (empployeeAttendanceSummeryViewModel.GovernmentHoliday
                        + empployeeAttendanceSummeryViewModel.InternalHoliday + empployeeAttendanceSummeryViewModel.NationalHoliday
                        + empployeeAttendanceSummeryViewModel.Weekend);

                    List<EmpployeeDetailsAttendanceViewModel> empployeeDetailsAttendanceViewModels = new List<EmpployeeDetailsAttendanceViewModel>();

                    if (employeeAttendances.Count > 0)
                    {
                        foreach (IEnumerable<EmployeeAttendanceDetails> employeeAttendance in employeeAttendances)
                        {
                            Employee employee = await employeeRepository.GetAsync(employeeAttendance.FirstOrDefault().EmployeeId);
                            EmpployeeDetailsAttendanceViewModel empployeeDetailsAttendanceViewModel = new EmpployeeDetailsAttendanceViewModel
                            {
                                EmployeeId = employee.Id,
                                EmployeeNo = employee.EmployeeNo,
                                EmployeeName = employee.EmployeeName,
                                EmployeeDesignation = designationRepository.GetAsync(employee.DesignationId).Result.DesignationName
                            };
                            AttendanceSummery attendanceSummery = new AttendanceSummery
                            {
                                Absent = employeeAttendance.Where(x => x.StatusId == (byte)AttendanceStatus.Absent).Count(),
                                Present = employeeAttendance.Where(x => x.StatusId == (byte)AttendanceStatus.Present).Count(),
                                Leave = employeeAttendance.Where(x => x.StatusId == (byte)AttendanceStatus.Leave).Count(),
                                Overday = employeeAttendance.Where(x => x.StatusId == (byte)AttendanceStatus.Overday).Count()
                            };
                            empployeeDetailsAttendanceViewModel.AttendanceSummery = attendanceSummery;
                            empployeeAttendanceSummeryViewModel.Empployees.Add(empployeeDetailsAttendanceViewModel);
                        }
                    }
                    if (empployeeAttendanceSummeryViewModel != null)
                    {
                        response.ResponseObj = new { tableData = empployeeAttendanceSummeryViewModel, monthYearSelector };
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.NotFound;
                        response.Message = "Not found employee attendence.";
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found employee attendence.";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> EmployeeAttendenceAddData(ResponseMessage response,
            RequestMessage request, UserAuthorization token, string accessToken)
        {
            try
            {
                byte attType = 1;
                List<EmployeeAttendance> employeeAttendances = await DataController.GetDataList<EmployeeAttendance>(token);
                if (employeeAttendances.Count > 0)
                {
                    employeeAttendances = employeeAttendances.OrderBy(x => x.Date).ToList();
                    DateTime dateToAddAttendance = employeeAttendances.LastOrDefault().Date.AddDays(1);
                    if (dateToAddAttendance.Date <= DateTime.UtcNow.Date)
                    {
                        response.ResponseObj = await GenerateAttendenceSheet(dateToAddAttendance, attType, token, response, accessToken);
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        response.Message = "You can't add advance attendance";
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(JsonConvert.DeserializeObject<string>(request.Content)))
                    {
                        DateTime date = JsonConvert.DeserializeObject<DateTime>(request.Content);
                        if (date != null && !(date.Date > DateTime.UtcNow.Date))
                        {
                            response.ResponseObj = await GenerateAttendenceSheet(date, attType, token, response, accessToken);
                        }
                        else
                        {
                            response.Message = "You can't add advance attendence.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> EmployeeBiometricAttendenceAddData(ResponseMessage response,
            RequestMessage request, UserAuthorization token, string accessToken)
        {
            try
            {
                byte attType = 2;
                List<EmployeeAttendance> employeeAttendances = await DataController.GetDataList<EmployeeAttendance>(token);
                if (employeeAttendances.Count > 0)
                {
                    employeeAttendances = employeeAttendances.OrderBy(x => x.Date).ToList();
                    DateTime dateToAddAttendance = employeeAttendances.LastOrDefault().Date.AddDays(1);
                    if (dateToAddAttendance.Date <= DateTime.UtcNow.Date)
                    {
                        response.ResponseObj = await GenerateAttendenceSheet(dateToAddAttendance, attType, token, response, accessToken);
                    }
                    else
                    {
                        response.StatusCode = (byte)StatusCode.Failed;
                        response.Message = "You can't add advance attendance";
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(JsonConvert.DeserializeObject<string>(request.Content)))
                    {
                        DateTime date = JsonConvert.DeserializeObject<DateTime>(request.Content);
                        if (date != null && !(date.Date > DateTime.UtcNow.Date))
                        {
                            response.ResponseObj = await GenerateAttendenceSheet(date, attType, token, response, accessToken);
                        }
                        else
                        {
                            response.Message = "You can't add advance attendence.";
                            response.StatusCode = (byte)StatusCode.Failed;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public async Task<ResponseMessage> AttendanceStatement(RequestMessage requestObject,
            ResponseMessage response, UserAuthorization token, string accessToken)
        {
            try
            {
                var obj = new { year = 0, month = 0, employeeId = 0 };
                dynamic key = JsonConvert.DeserializeObject(requestObject.Content, obj.GetType());
                long employeeId = key.employeeId;
                List<EmployeeAttendance> employeeAttendances = await DataController.GetDataList<EmployeeAttendance>(token);

                if (employeeAttendances.Count > 0)
                {
                    var data = employeeAttendances.Where(x => x.Date.Month == key.month && x.Date.Year == key.year).ToList();
                    var detailsData = await employeeAttendanceDetailsRepository.FilterListAsync(
                        x => data.Select(id => id.Id).Contains(x.EmployeeAttendenceId) && x.EmployeeId == employeeId);
                    var firstDayOfMonth = new DateTime(key.year, key.month, 1);

                    EmpployeeAttendanceStatementViewModel empployeeAttendanceStatementViewModel = new EmpployeeAttendanceStatementViewModel
                    {
                        GovernmentHoliday = data.Where(x => x.DayTypeId == (byte)DayType.GovernmentHoliday).ToList().Count(),
                        InternalHoliday = data.Where(x => x.DayTypeId == (byte)DayType.InternalHoliday).ToList().Count(),
                        NationalHoliday = data.Where(x => x.DayTypeId == (byte)DayType.NationalHoliday).ToList().Count(),
                        Weekend = data.Where(x => x.DayTypeId == (byte)DayType.Weekend).ToList().Count(),
                        MonthName = Formater.GetMonthName(data.FirstOrDefault().Date) + " - " +
                        data.FirstOrDefault().Date.Year
                    };
                    double totalDaysOfMonth = data.Count();
                    if (DateTime.DaysInMonth(firstDayOfMonth.Year, firstDayOfMonth.Month) == totalDaysOfMonth)
                        empployeeAttendanceStatementViewModel.SalaryDetails = await GetEmployeeSalary(employeeId, firstDayOfMonth, employeeAttendances
                             .FirstOrDefault().InstituteId, employeeAttendances.FirstOrDefault().CampusId);
                    if (empployeeAttendanceStatementViewModel.SalaryDetails == null || empployeeAttendanceStatementViewModel.SalaryDetails.Total == 0)
                        empployeeAttendanceStatementViewModel.Message = "Salary is not generated";
                    empployeeAttendanceStatementViewModel.TotalDays = data.Count();
                    empployeeAttendanceStatementViewModel.WorkingDay = data.Where(x => x.DayTypeId == (byte)DayType.WorkingDay).ToList().Count();

                    if (data != null)
                    {
                        Employee employees = await employeeRepository.GetAsync(employeeId);
                        empployeeAttendanceStatementViewModel.EmployeeName = employees.EmployeeName;
                        foreach (EmployeeAttendanceDetails employeeAttendanceDetails in detailsData)
                        {
                            if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Absent)
                            {
                                empployeeAttendanceStatementViewModel.TotalAbsent += 1;
                            }
                            else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present)
                            {
                                empployeeAttendanceStatementViewModel.TotalPresent += 1;
                            }
                            EmployeeAttendance employeeAttendance = data.Where(x => x.Id == employeeAttendanceDetails.EmployeeAttendenceId).FirstOrDefault();
                            EmpployeeAttendanceDetailsViewModel employeeAttendanceViewModel = new EmpployeeAttendanceDetailsViewModel
                            {
                                EmployeeId = employees.Id,
                                DateString = Formater.FormatDateddMMyyyy(employeeAttendance.Date) + " - "
                                + Formater.GetDayShortName(employeeAttendance.Date),
                                Date = employeeAttendance.Date,
                                DayTypeName = Formater.GetEnumValueDescription<DayType>(employeeAttendance.DayTypeId),
                                StatusName = Formater.GetEnumValueDescription<AttendanceStatus>(employeeAttendanceDetails.StatusId),
                                TypeName = Formater.GetEnumValueDescription<AttendanceStatus>(employeeAttendanceDetails.TypeId)
                            };
                            List<HolidaySetting> lstHolidaySettings = await ApiHelper.ApiPostAsync<List<HolidaySetting>>("0", "HolidaySetting/search", accessToken);

                            //List<HolidaySetting> lstHolidaySettings = await holidaySettingRepository.FilterListAsync(x =>
                            //x.InstituteId == token.InstituteID && (x.CampusId == token.CampusID || x.CampusId == 0) &&
                            //(x.LeaveFromDate).Date <= employeeAttendance.Date.Date
                            //    && (x.LeaveToDate).Date >= employeeAttendance.Date.Date
                            //    && x.AcademicYearId == employeeAttendance.AcademicYearId
                            //    && x.Status == (byte)Status.Active);
                            //List<HolidaySetting> holidaySettings = lstHolidaySettings.Where(x => JsonConvert.DeserializeObject<List<int>>(x.ApplicableFor).Contains(1)).ToList();
                            List<HolidaySetting> holidaySettings = lstHolidaySettings.Where(x =>
                            x.InstituteId == token.InstituteID && (x.CampusId == token.CampusID || x.CampusId == 0) &&
                            (x.LeaveFromDate).Date <= employeeAttendance.Date.Date
                                && (x.LeaveToDate).Date >= employeeAttendance.Date.Date
                                && x.AcademicYearId == employeeAttendance.AcademicYearId
                                && x.Status == (byte)Status.Active && JsonConvert.DeserializeObject<List<int>>(x.ApplicableFor).Contains(1)).ToList();
                            HolidaySetting holidaySetting = holidaySettings.FirstOrDefault(x => x.DayTypeId == (byte)DayType.Weekend
                                || x.DayTypeId == (byte)DayType.GovernmentHoliday || x.DayTypeId == (byte)DayType.NationalHoliday
                                || x.DayTypeId == (byte)DayType.InternalHoliday);
                            if (holidaySetting != null)
                            {
                                if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Overday)
                                {
                                    empployeeAttendanceStatementViewModel.OverdayAttendanceSummery.Overday += 1;
                                }
                                if (holidaySetting.DayTypeId == (byte)DayType.Weekend)
                                {
                                    if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Absent)
                                    {
                                        empployeeAttendanceStatementViewModel.WeekendAttendanceSummery.Absent += 1;
                                    }
                                    else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present)
                                    {
                                        empployeeAttendanceStatementViewModel.WeekendAttendanceSummery.Present += 1;
                                    }
                                    else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Overday)
                                    {
                                        empployeeAttendanceStatementViewModel.WeekendAttendanceSummery.Overday += 1;
                                        if (employeeAttendanceDetails.TypeId == (byte)AttendanceStatus.Present)
                                            empployeeAttendanceStatementViewModel.WeekendAttendanceSummery.Present += 1;
                                        else
                                            empployeeAttendanceStatementViewModel.WeekendAttendanceSummery.Absent += 1;
                                    }
                                }
                                else if (holidaySetting.DayTypeId == (byte)DayType.NationalHoliday)
                                {
                                    if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Absent)
                                    {
                                        empployeeAttendanceStatementViewModel.NationalHolidayAttendanceSummery.Absent += 1;
                                    }
                                    else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present)
                                    {
                                        empployeeAttendanceStatementViewModel.NationalHolidayAttendanceSummery.Present += 1;
                                    }
                                    else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Overday)
                                    {
                                        empployeeAttendanceStatementViewModel.NationalHolidayAttendanceSummery.Overday += 1;
                                    }
                                }
                                else if (holidaySetting.DayTypeId == (byte)DayType.InternalHoliday)
                                {
                                    if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Absent)
                                    {
                                        empployeeAttendanceStatementViewModel.InternalHolidayAttendanceSummery.Absent += 1;
                                    }
                                    else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present)
                                    {
                                        empployeeAttendanceStatementViewModel.InternalHolidayAttendanceSummery.Present += 1;
                                    }
                                    else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Overday)
                                    {
                                        empployeeAttendanceStatementViewModel.InternalHolidayAttendanceSummery.Overday += 1;
                                    }
                                }
                                else if (holidaySetting.DayTypeId == (byte)DayType.GovernmentHoliday)
                                {
                                    if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Absent)
                                    {
                                        empployeeAttendanceStatementViewModel.GovtHolidayAttendanceSummery.Absent += 1;
                                    }
                                    else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present)
                                    {
                                        empployeeAttendanceStatementViewModel.GovtHolidayAttendanceSummery.Present += 1;
                                    }
                                    else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Overday)
                                    {
                                        empployeeAttendanceStatementViewModel.GovtHolidayAttendanceSummery.Overday += 1;
                                    }
                                }
                            }
                            else
                            {
                                if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Absent)
                                {
                                    empployeeAttendanceStatementViewModel.WorkingDayAttendanceSummery.Absent += 1;
                                }
                                else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present)
                                {
                                    empployeeAttendanceStatementViewModel.WorkingDayAttendanceSummery.Present += 1;
                                }
                                else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Leave)
                                {
                                    empployeeAttendanceStatementViewModel.WorkingDayAttendanceSummery.Leave += 1;
                                }
                            }
                            empployeeAttendanceStatementViewModel.Attendances.Add(employeeAttendanceViewModel);
                        }
                    }
                    if (empployeeAttendanceStatementViewModel != null)
                    {
                        empployeeAttendanceStatementViewModel.TotalPayableDay = empployeeAttendanceStatementViewModel.OverdayAttendanceSummery.Overday
                            + empployeeAttendanceStatementViewModel.TotalPresent;
                        empployeeAttendanceStatementViewModel.NonPayableLeaveDay = empployeeAttendanceStatementViewModel.WorkingDayAttendanceSummery.Leave;
                        empployeeAttendanceStatementViewModel.Attendances = empployeeAttendanceStatementViewModel.Attendances
                            .OrderBy(x => x.Date).ToList();
                        response.ResponseObj = empployeeAttendanceStatementViewModel;
                        response.StatusCode = (byte)StatusCode.Success;
                    }
                }
                else
                {
                    response.StatusCode = (byte)StatusCode.NotFound;
                    response.Message = "Not found employee attendence.";
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public double GetHolidayCount(List<HolidaySetting> holidaySettings)
        {
            double count = 0;
            if (holidaySettings.Count > 0)
            {
                foreach (var holiday in holidaySettings)
                {
                    count = count + (holiday.LeaveToDate.AddDays(1).Date - holiday.LeaveFromDate.Date).TotalDays;
                }
            }
            return count;
        }
        public async Task<List<EmpployeeWithAttendanceStatus>> GetEmployeeAttendanceSheet(List<Employee> employees, DateTime attendanceDate, string accessToken)
        {
            List<EmpployeeWithAttendanceStatus> empployeesWithAttendanceStatus = new List<EmpployeeWithAttendanceStatus>();
            if (employees.Count > 0)
            {
                List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
                AcademicYear academicYear = academicYears.FindAll(x => x.StartDate.Date <= attendanceDate.Date && x.EndDate >= attendanceDate.Date).FirstOrDefault();

                List<HolidaySetting> holidaySettings = new List<HolidaySetting>();
                List<HolidaySetting> holidaySettingsData = await ApiHelper.ApiPostAsync<List<HolidaySetting>>("0", "HolidaySetting/search", accessToken);

                HolidaySetting availabledHoliday = holidaySettingsData.Where(x =>
                JsonConvert.DeserializeObject<List<int>>(x.ApplicableFor).Contains(1)
                && !holidaySettings.Select(x2 => x2.Id).Contains(x.Id) && x.LeaveFromDate.Date <= attendanceDate.Date
                && x.LeaveToDate.Date >= attendanceDate.Date && x.AcademicYearId == academicYear.Id && x.Status == (byte)Status.Active).FirstOrDefault();
                bool isHoliday = availabledHoliday != null ? true : false;

                foreach (Employee employee in employees)
                {
                    EmployeeLeaveApplication employeeLeaveApplication = await employeeLeaveApplicationRepository.FilterOneAsync(x =>
                        x.EmployeeId == employee.Id && x.Status == (byte)LeaveApplicationStatus.Approved
                        && ((DateTime)x.ApprovedForm).Date <= attendanceDate.Date && ((DateTime)x.ApprovedTo).Date >= attendanceDate.Date);
                    bool isLeave = employeeLeaveApplication == null ? false : true;
                    EmpployeeWithAttendanceStatus empployeeWithAttendanceStatus = new EmpployeeWithAttendanceStatus
                    {
                        CampusId = employee.CampusId,
                        DesignationId = employee.DesignationId,
                        DesignationName = designationRepository.Get(employee.DesignationId).DesignationName,
                        Email = employee.Email,
                        Id = employee.Id,
                        EmployeeName = employee.EmployeeName,
                        EmployeeNo = employee.EmployeeNo,
                        InstituteId = employee.InstituteId,
                        Attendance = isHoliday == false ? true : false,
                        IsInLeave = isLeave,
                        TerminateDate = employee.ObjActionHistory.SuspendedDate,
                        InTime = new TimeSpan(0, 9, 0, 0),
                        OutTime = new TimeSpan(0, 18, 0, 0),
                        StatusId = (byte)AttendanceStatus.Present,
                        TypeId = availabledHoliday == null ? (byte)AttendanceType.Present : (byte)AttendanceType.NotPresent,
                        IsHoliday = isHoliday
                    };
                    if (empployeeWithAttendanceStatus.IsInLeave)
                    {
                        var aquiredLeaveName = await employeeAcquiredLeaveNameRepository.GetAsync(employeeLeaveApplication.LeaveNameId);
                        empployeeWithAttendanceStatus.LeaveName = aquiredLeaveName.Name;
                        empployeeWithAttendanceStatus.LeaveNameId = employeeLeaveApplication.LeaveNameId;
                        empployeeWithAttendanceStatus.LeaveSequence = aquiredLeaveName.Sequence;
                        empployeeWithAttendanceStatus.StatusId = (byte)AttendanceStatus.Leave;
                    }
                    empployeesWithAttendanceStatus.Add(empployeeWithAttendanceStatus);
                }
            }
            return empployeesWithAttendanceStatus;
        }
        public async Task<List<EmpployeeWithAttendanceStatus>> GetEmployeeBioAttendanceSheet(List<Employee> employees, DateTime attendanceDate, UserAuthorization token, string accessToken)
        {
            List<EmpployeeWithAttendanceStatus> empployeesWithAttendanceStatus = new List<EmpployeeWithAttendanceStatus>();
            if (employees.Count > 0)
            {
                EmployeeAttendanceTimeSchedule timeSchedule = await empAttTimeScheduleRepository.FilterOneAsync(x => x.InstituteId == token.InstituteID
                        && x.CampusId == token.CampusID && x.Status == (byte)Status.Active);
                List<BiometricLog> biometricLogs = await ApiHelper.ApiPostAsync<List<BiometricLog>>(JsonConvert.SerializeObject(attendanceDate), "BiometricLog/searchByDate", accessToken);
                List<BiometricInfo> biometricInfos = await ApiHelper.ApiPostAsync<List<BiometricInfo>>("0", "BiometricInfo/search", accessToken);
                List<AcademicYear> academicYears = await ApiHelper.ApiPostAsync<List<AcademicYear>>("0", "AcademicYear/search", accessToken);
                AcademicYear academicYear = academicYears.FindAll(x => x.StartDate.Date <= attendanceDate.Date && x.EndDate >= attendanceDate.Date).FirstOrDefault();
                bool isHoliday = false;
                List<HolidaySetting> holidaySettings = new List<HolidaySetting>();
                List<HolidaySetting> holidaySettingsData = await ApiHelper.ApiPostAsync<List<HolidaySetting>>("0", "HolidaySetting/search", accessToken);

                HolidaySetting availabledHoliday = holidaySettingsData.Where(x =>
                JsonConvert.DeserializeObject<List<int>>(x.ApplicableFor).Contains(1)
                && !holidaySettings.Select(x2 => x2.Id).Contains(x.Id) && x.LeaveFromDate.Date <= attendanceDate.Date
                && x.LeaveToDate.Date >= attendanceDate.Date && x.AcademicYearId == academicYear.Id && x.Status == (byte)Status.Active).FirstOrDefault();
                if (availabledHoliday != null)
                    isHoliday = true;

                foreach (Employee employee in employees)
                {
                    EmployeeLeaveApplication employeeLeaveApplication = await employeeLeaveApplicationRepository.FilterOneAsync(x =>
                        x.EmployeeId == employee.Id && x.Status == (byte)LeaveApplicationStatus.Approved
                        && ((DateTime)x.ApprovedForm).Date <= attendanceDate.Date && ((DateTime)x.ApprovedTo).Date >= attendanceDate.Date);
                    Designation designation = await designationRepository.GetAsync(employee.DesignationId);
                    BiometricInfo bioInfo = biometricInfos.Find(x => x.PersonTypeId == (byte)PersonType.Employee && x.PersonId == employee.Id);
                    BiometricLog inTimeLog = biometricLogs.Where(x => x.AttendentId == bioInfo.Id && x.LogDateTime.TimeOfDay > timeSchedule.EntryTimeStart).OrderBy(x => x.LogDateTime).FirstOrDefault();
                    BiometricLog outTimeLog = biometricLogs.Where(x => x.AttendentId == bioInfo.Id && x.LogDateTime.TimeOfDay > timeSchedule.OutTimeEnd).OrderBy(x => x.LogDateTime).LastOrDefault();

                    bool isLeave = employeeLeaveApplication == null ? false : true;
                    bool isAttend = inTimeLog != null ? true : false;
                    TimeSpan inTime = inTimeLog != null ? inTimeLog.LogDateTime.TimeOfDay : new TimeSpan(0, 0, 0, 0);
                    TimeSpan outTime = outTimeLog != null && inTimeLog.Id != outTimeLog.Id ? outTimeLog.LogDateTime.TimeOfDay : new TimeSpan(0, 0, 0, 0);
                    EmpployeeWithAttendanceStatus empployeeWithAttendanceStatus = new EmpployeeWithAttendanceStatus
                    {
                        CampusId = employee.CampusId,
                        DesignationId = employee.DesignationId,
                        DesignationName = designation.DesignationName,
                        Email = employee.Email,
                        Id = employee.Id,
                        EmployeeName = employee.EmployeeName,
                        EmployeeNo = employee.EmployeeNo,
                        InstituteId = employee.InstituteId,
                        Attendance = isAttend,
                        IsInLeave = isLeave,
                        TerminateDate = employee.ObjActionHistory.SuspendedDate,
                        InTime = inTime,
                        OutTime = outTime,
                        InTimeString = Formater.FormatTime12Hour(inTime),
                        OutTimeString = Formater.FormatTime12Hour(outTime),
                        TypeId = isAttend ? (byte)AttendanceType.Present : (byte)AttendanceType.NotPresent
                    };
                    if (empployeeWithAttendanceStatus.IsInLeave)
                    {
                        var aquiredLeaveName = await employeeAcquiredLeaveNameRepository.GetAsync(employeeLeaveApplication.LeaveNameId);
                        empployeeWithAttendanceStatus.LeaveName = aquiredLeaveName.Name;
                        empployeeWithAttendanceStatus.LeaveNameId = employeeLeaveApplication.LeaveNameId;
                        empployeeWithAttendanceStatus.LeaveSequence = aquiredLeaveName.Sequence;
                    }
                    byte addtendanceStatusId = GetAttendanceStatus(timeSchedule, isAttend, inTime, outTime, isHoliday, isLeave);
                    empployeeWithAttendanceStatus.StatusId = addtendanceStatusId;
                    empployeeWithAttendanceStatus.AttendanceStatus = Formater.GetEnumValueDescription<AttendanceStatus>(addtendanceStatusId);
                    empployeesWithAttendanceStatus.Add(empployeeWithAttendanceStatus);
                }
            }
            return empployeesWithAttendanceStatus;
        }
        public async Task<EmployeeSalaryDetails> GetEmployeeSalary(long employeeId, DateTime salaryMonth, long instituteId, long campusId)
        {
            var generatedSalary = await employeeSalaryPayableRepository.FilterOneAsync(x => x.ApplicableFor.Date == salaryMonth.Date
            && x.CampusId == campusId && x.InstituteId == instituteId);
            if (generatedSalary != null)
            {
                var employeeSalaryDetails = new EmployeeSalaryDetails();
                var employeeSalarySetting = await employeeSalarySettingRepository.FilterOneAsync(x => x.ObjEmployeesId.Contains(employeeId)
                    && AppHelper.IsValidSetting(x.ValidFrom, x.ValidTo, salaryMonth) && x.Status == (byte)SalarySettingStatus.Approved);
                if (employeeSalarySetting != null)
                {
                    List<EmployeeAttendance> employeeAttendances = await employeeAttendanceRepository.FilterListAsync(x =>
                                    x.Date.Date.Month == salaryMonth.Date.Month && x.Date.Date.Year == salaryMonth.Date.Year).ConfigureAwait(false);
                    if (employeeAttendances.Count > 0)
                    {
                        var totalDaysCount = DateTime.DaysInMonth(salaryMonth.Year, salaryMonth.Month);

                        int count = 0;
                        int absentDaysCount = 0;
                        int overDaysCount = 0;
                        foreach (EmployeeAttendance employeeAttendance in employeeAttendances)
                        {
                            EmployeeAttendanceDetails employeeAttendanceDetails = await employeeAttendanceDetailsRepository.FilterOneAsync(x =>
                                x.EmployeeAttendenceId == employeeAttendance.Id && x.EmployeeId == employeeId).ConfigureAwait(false);
                            if (employeeAttendanceDetails != null)
                            {
                                if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Leave || employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Present)
                                    count++;
                                else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Absent)
                                    absentDaysCount++;
                                else if (employeeAttendanceDetails.StatusId == (byte)AttendanceStatus.Overday)
                                    overDaysCount++;
                            }
                        }
                        decimal salaryPerDay = employeeSalarySetting.Amount / totalDaysCount;
                        employeeSalaryDetails = new EmployeeSalaryDetails
                        {
                            AbsentSalary = -(salaryPerDay * absentDaysCount),
                            PresentSalary = employeeSalarySetting.Amount,
                            Overday = salaryPerDay * overDaysCount
                        };
                        var employeeAllowanceSettingDetails = await employeeAllowanceSettingDetailsRepository.FilterListAsync(x => x.EmployeeId == employeeId);
                        if (employeeAllowanceSettingDetails.Count > 0)
                        {
                            var employeeAllowanceSetting = await employeeAllowanceSettingRepository.FilterListAsync(x => employeeAllowanceSettingDetails
                                .Select(y => y.AllowanceSettingId).Contains(x.Id));
                            foreach (var allwanceSetting in employeeAllowanceSetting)
                            {
                                if (AppHelper.IsValidSetting(allwanceSetting.ValidFrom, allwanceSetting.ValidTo, salaryMonth))
                                {
                                    employeeSalaryDetails.Allowance += allwanceSetting.Amount;
                                }
                            }
                        }
                        var employeeProvidentFundSetting = await employeeProvidentFundSettingRepository.FilterOneAsync(x =>
                            x.SalaryRangeFrom <= employeeSalarySetting.Amount && x.SalaryRangeTo >= employeeSalarySetting.Amount
                            && x.CampusId == employeeSalarySetting.CampusId && x.InstituteId == employeeSalarySetting.InstituteId);
                        if (employeeProvidentFundSetting != null)
                        {
                            if (employeeProvidentFundSetting.IsBasicSalary && employeeProvidentFundSetting.IsPercentage)
                            {
                                employeeSalaryDetails.ProvidentFund = -(employeeSalarySetting.Amount * employeeProvidentFundSetting.EmployeeAmount / 100);
                            }
                            else
                                employeeSalaryDetails.ProvidentFund = -(employeeProvidentFundSetting.EmployeeAmount);
                        }
                        employeeSalaryDetails.Total = employeeSalaryDetails.AbsentSalary + employeeSalaryDetails.PresentSalary + employeeSalaryDetails.Overday
                            + employeeSalaryDetails.Allowance + employeeSalaryDetails.ProvidentFund;
                    }
                    return employeeSalaryDetails;
                }
            }
            return null;
        }
        public byte GetAttendanceStatus(EmployeeAttendanceTimeSchedule schedule, bool isPresent, TimeSpan inTime, TimeSpan outTime, bool isHoliday, bool isLeave)
        {
            byte attendanceStatus = 0;
            if (inTime > new TimeSpan() && schedule != null)
            {
                if (isPresent)
                {
                    if (outTime <= new TimeSpan())
                        attendanceStatus = (byte)AttendanceStatus.Absent;
                    else if (inTime >= schedule.LateCountStart && outTime <= schedule.OfficeTimeEnd)
                        attendanceStatus = (byte)AttendanceStatus.LateEarly;
                    else if (inTime > schedule.LateCountStart)
                        attendanceStatus = (byte)AttendanceStatus.Late;
                    else if (outTime < schedule.OfficeTimeEnd)
                        attendanceStatus = (byte)AttendanceStatus.Early;
                    else if (inTime <= schedule.LateCountStart && outTime >= schedule.OfficeTimeEnd)
                    {
                        if (isHoliday)
                            attendanceStatus = (byte)AttendanceStatus.Overday;
                        else
                            attendanceStatus = (byte)AttendanceStatus.Present;
                    }
                }
            }
            else
            {
                if (isHoliday)
                    attendanceStatus = (byte)AttendanceStatus.Present;
                else
                    attendanceStatus = (byte)AttendanceStatus.Absent;
            }
            return attendanceStatus;
        }
    }
}
