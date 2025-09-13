using Common.EntityModels;
using Common.Models;
using Common.Repository;
using Common.ViewModels;
using CommonBLL;
using Newtonsoft.Json;

namespace Education.BLL
{
    public class EducationDataListBLL
    {
        private readonly IRepository<Subject> subjectRepository;
        private readonly IRepository<ClassPeriod> classPeriodRepository;
        private readonly IRepository<ClassGroup> classGroupRepository;
        private readonly IRepository<ClassSubject> classSubjectRepository;
        private readonly IRepository<ShiftSection> shiftSectionRepository;
        private readonly IRepository<ClassName> classNameRepository;
        private readonly IRepository<ClassSetting> classSettingRepository;

        public EducationDataListBLL(IRepository<Subject> subjectRepository, IRepository<ClassPeriod> classPeriodRepository,
            IRepository<ClassGroup> classGroupRepository, IRepository<ClassSetting> classSettingRepository,
            IRepository<ClassSubject> ClassSubjectRepository, IRepository<ShiftSection> shiftSectionRepository,
            IRepository<ClassName> classNameRepository)
        {
            this.subjectRepository = subjectRepository;
            this.classPeriodRepository = classPeriodRepository;
            this.classGroupRepository = classGroupRepository;
            this.classSubjectRepository = ClassSubjectRepository;
            this.shiftSectionRepository = shiftSectionRepository;
            this.classNameRepository = classNameRepository;
            this.classSettingRepository = classSettingRepository;
        }
        public async Task<ResponseMessage> GetCommonDataList(RequestMessage request, ResponseMessage response, UserAuthorization token)
        {
            CommonDataListViewModel commonDataListViewModel = new CommonDataListViewModel();
            try
            {
                if (request.Content != null && request.Content != "")
                {
                    var s = Enum.GetName(typeof(CommonData), 1);
                    string message = JsonConvert.DeserializeObject<string>(request.Content);
                    string[] tables = message.Split(',');
                    long instituteId = token.InstituteID;
                    long campusId = token.CampusID;
                    foreach (string table in tables)
                    {
                        byte decision = Convert.ToByte(table);
                        if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                        {
                            if (decision == (byte)CommonData.lstClassGroups)
                            {
                                commonDataListViewModel.lstClassGroups = await classGroupRepository.GetAsync();
                            }
                            else if (decision == (byte)CommonData.lstClassSetting)
                            {
                                commonDataListViewModel.lstClassSetting = await classSettingRepository.GetAsync();
                            }
                            else if (decision == (byte)CommonData.lstClassSettingDetails)
                            {
                                IEnumerable<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x => x.Admissible && x.Status == (byte)Status.Active);
                                List<ClassSettingDetailsViewModel> classSettingDetailsViewModels = new List<ClassSettingDetailsViewModel>();
                                foreach (var item in classSettings)
                                {
                                    ClassSettingDetailsViewModel classSettingDetailsViewModel = new ClassSettingDetailsViewModel()
                                    {
                                        Id = item.Id,
                                        InstituteId = item.InstituteId,
                                        CampusId = item.CampusId,
                                        Admissible = item.Admissible,
                                        ClassGroupId = item.ClassGroupId,
                                        ClassGroupName = classGroupRepository.Get(item.ClassGroupId).GroupName,
                                        ClassKey = item.ClassKey,
                                        ClassLevelId = item.ClassLevelId,
                                        ClassNameId = item.ClassNameId,
                                        ClassName = classNameRepository.Get(item.ClassNameId).Name + "-" + item.ClassKey,
                                        ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(item.ClassLevelId),
                                        Sequence = item.Sequence,
                                        IsPrevEduQual = item.IsPrevEduQual,
                                        Note = item.Note,
                                        Status = item.Status
                                    };
                                    classSettingDetailsViewModels.Add(classSettingDetailsViewModel);
                                }
                                commonDataListViewModel.lstClassSettingDetails = classSettingDetailsViewModels;
                            }
                            else if (decision == (byte)CommonData.lstPrevEduQualClassSetting)
                            {
                                commonDataListViewModel.lstPrevEduQualClassSetting = await classSettingRepository.GetAsync();
                            }
                            else if (decision == (byte)CommonData.lstClassNames)
                            {
                                commonDataListViewModel.lstClassName = await classNameRepository.GetAsync();
                            }
                            else if (decision == (byte)CommonData.lstClassPeriod)
                            {
                                commonDataListViewModel.lstClassPeriod = await classPeriodRepository.GetAsync();
                            }
                            else if (decision == (byte)CommonData.lstClassSubjects)
                            {
                                IEnumerable<ClassSubject> classSubjects = await classSubjectRepository.GetAsync();
                                List<ClassSubjectViewModel> classSubjectViewModels = new List<ClassSubjectViewModel>();
                                foreach (var item in classSubjects)
                                {
                                    ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel()
                                    {
                                        Id = item.Id,
                                        InstituteId = item.InstituteId,
                                        CampusId = item.CampusId,
                                        ClassSettingId = item.ClassSettingId,
                                        SubjectId = item.SubjectId,
                                        SubjectName = subjectRepository.Get(item.SubjectId).SubjectName,
                                        SubjectCode = item.SubjectCode
                                    };
                                    classSubjectViewModels.Add(classSubjectViewModel);
                                }
                                commonDataListViewModel.lstClassSubjects = classSubjectViewModels;
                            }
                            else if (decision == (byte)CommonData.lstShiftSection)
                            {
                                commonDataListViewModel.lstShiftSection = await shiftSectionRepository.GetAsync();
                            }
                            else if (decision == (byte)CommonData.lstSubjects)
                            {
                                commonDataListViewModel.lstSubjects = await subjectRepository.GetAsync();
                            }
                        }
                        else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                        {
                            if (decision == (byte)CommonData.lstClassGroups)
                            {
                                commonDataListViewModel.lstClassGroups = await classGroupRepository.FilterListAsync(x =>
                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                            }
                            else if (decision == (byte)CommonData.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             lstClassSetting)
                            {
                                commonDataListViewModel.lstClassSetting = await classSettingRepository.FilterListAsync(x =>
                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active
                                && x.Admissible);
                            }
                            else if (decision == (byte)CommonData.lstPrevEduQualClassSetting)
                            {
                                commonDataListViewModel.lstPrevEduQualClassSetting = await classSettingRepository.FilterListAsync(x =>
                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active
                                && x.IsPrevEduQual);
                            }
                            else if (decision == (byte)CommonData.lstClassNames)
                            {
                                commonDataListViewModel.lstClassName = await classNameRepository.FilterListAsync(x =>
                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                            }
                            else if (decision == (byte)CommonData.lstClassPeriod)
                            {
                                commonDataListViewModel.lstClassPeriod = await classPeriodRepository.FilterListAsync(x =>
                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                            }
                            else if (decision == (byte)CommonData.lstClassSubjects)
                            {
                                IEnumerable<ClassSubject> classSubjects = await classSubjectRepository.FilterListAsync(x =>
                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                                List<ClassSubjectViewModel> classSubjectViewModels = new List<ClassSubjectViewModel>();
                                foreach (var item in classSubjects)
                                {
                                    ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel()
                                    {
                                        Id = item.Id,
                                        InstituteId = item.InstituteId,
                                        CampusId = item.CampusId,
                                        ClassSettingId = item.ClassSettingId,
                                        SubjectId = item.SubjectId,
                                        SubjectName = subjectRepository.Get(item.SubjectId).SubjectName,
                                        SubjectCode = item.SubjectCode,
                                        Note = item.Note
                                    };
                                    classSubjectViewModels.Add(classSubjectViewModel);
                                }
                                commonDataListViewModel.lstClassSubjects = classSubjectViewModels;
                            }
                            else if (decision == (byte)CommonData.lstClassSettingDetails)
                            {
                                IEnumerable<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x =>
                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active
                                && x.Admissible);
                                List<ClassSettingDetailsViewModel> classSettingDetailsViewModels = new List<ClassSettingDetailsViewModel>();
                                foreach (var item in classSettings)
                                {
                                    ClassSettingDetailsViewModel classSettingDetailsViewModel = new ClassSettingDetailsViewModel()
                                    {
                                        Id = item.Id,
                                        InstituteId = item.InstituteId,
                                        CampusId = item.CampusId,
                                        Admissible = item.Admissible,
                                        ClassGroupId = item.ClassGroupId,
                                        ClassGroupName = classGroupRepository.Get(item.ClassGroupId).GroupName,
                                        ClassKey = item.ClassKey,
                                        ClassLevelId = item.ClassLevelId,
                                        ClassNameId = item.ClassNameId,
                                        ClassName = classNameRepository.Get(item.ClassNameId).Name + "-" + item.ClassKey,
                                        ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(item.ClassLevelId),
                                        Sequence = item.Sequence,
                                        IsPrevEduQual = item.IsPrevEduQual,
                                        Note = item.Note,
                                        Status = item.Status
                                    };
                                    classSettingDetailsViewModels.Add(classSettingDetailsViewModel);
                                }
                                commonDataListViewModel.lstClassSettingDetails = classSettingDetailsViewModels;
                            }
                            else if (decision == (byte)CommonData.lstShiftSection)
                            {
                                commonDataListViewModel.lstShiftSection = await shiftSectionRepository.FilterListAsync(x =>
                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                            }
                            else if (decision == (byte)CommonData.lstSubjects)
                            {
                                commonDataListViewModel.lstSubjects = await subjectRepository.FilterListAsync(x =>
                                (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                            }
                        }
                        else
                        {
                            if (decision == (byte)CommonData.lstClassGroups)
                            {
                                commonDataListViewModel.lstClassGroups = await classGroupRepository.FilterListAsync(x =>
                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                            }
                            else if (decision == (byte)CommonData.lstClassSetting)
                            {
                                commonDataListViewModel.lstClassSetting = await classSettingRepository.FilterListAsync(x =>
                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active
                                && x.Admissible);
                            }
                            else if (decision == (byte)CommonData.lstClassSettingDetails)
                            {
                                IEnumerable<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x =>
                               ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                               || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0))
                               && x.Status == (byte)Status.Active && x.Admissible);
                                List<ClassSettingDetailsViewModel> classSettingDetailsViewModels = new List<ClassSettingDetailsViewModel>();
                                foreach (var item in classSettings)
                                {
                                    ClassSettingDetailsViewModel classSettingDetailsViewModel = new ClassSettingDetailsViewModel()
                                    {
                                        Id = item.Id,
                                        InstituteId = item.InstituteId,
                                        CampusId = item.CampusId,
                                        Admissible = item.Admissible,
                                        ClassGroupId = item.ClassGroupId,
                                        ClassGroupName = classGroupRepository.Get(item.ClassGroupId).GroupName,
                                        ClassKey = item.ClassKey,
                                        ClassLevelId = item.ClassLevelId,
                                        ClassNameId = item.ClassNameId,
                                        ClassName = classNameRepository.Get(item.ClassNameId).Name + "-" + item.ClassKey,
                                        ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(item.ClassLevelId),
                                        Sequence = item.Sequence,
                                        IsPrevEduQual = item.IsPrevEduQual,
                                        Note = item.Note,
                                        Status = item.Status
                                    };
                                    classSettingDetailsViewModels.Add(classSettingDetailsViewModel);
                                }
                                commonDataListViewModel.lstClassSettingDetails = classSettingDetailsViewModels;
                            }
                            else if (decision == (byte)CommonData.lstPrevEduQualClassSetting)
                            {
                                commonDataListViewModel.lstPrevEduQualClassSetting = await classSettingRepository.FilterListAsync(x =>
                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active
                                && x.IsPrevEduQual);
                            }
                            else if (decision == (byte)CommonData.lstClassNames)
                            {
                                commonDataListViewModel.lstClassName = await classNameRepository.FilterListAsync(x =>
                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                            }
                            else if (decision == (byte)CommonData.lstClassPeriod)
                            {
                                commonDataListViewModel.lstClassPeriod = await classPeriodRepository.FilterListAsync(x =>
                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                            }
                            else if (decision == (byte)CommonData.lstClassSubjects)
                            {
                                IEnumerable<ClassSubject> classSubjects = await classSubjectRepository.FilterListAsync(x =>
                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                                List<ClassSubjectViewModel> classSubjectViewModels = new List<ClassSubjectViewModel>();
                                foreach (var item in classSubjects)
                                {
                                    ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel()
                                    {
                                        Id = item.Id,
                                        InstituteId = item.InstituteId,
                                        CampusId = item.CampusId,
                                        ClassSettingId = item.ClassSettingId,
                                        SubjectId = item.SubjectId,
                                        SubjectName = subjectRepository.Get(item.SubjectId).SubjectName,
                                        SubjectCode = item.SubjectCode,
                                        Note = item.Note
                                    };
                                    classSubjectViewModels.Add(classSubjectViewModel);
                                }
                                commonDataListViewModel.lstClassSubjects = classSubjectViewModels;
                            }
                            else if (decision == (byte)CommonData.lstShiftSection)
                            {
                                commonDataListViewModel.lstShiftSection = await shiftSectionRepository.FilterListAsync(x =>
                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                            }
                            else if (decision == (byte)CommonData.lstSubjects)
                            {
                                commonDataListViewModel.lstSubjects = await subjectRepository.FilterListAsync(x =>
                                ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                            }
                        }
                    }
                }
                else
                {
                    if (token.UserRoles[0] == (byte)UserAccessType.SuperAdmin)
                    {
                        IEnumerable<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x => x.Status == (byte)Status.Active && x.Admissible);
                        List<ClassSettingDetailsViewModel> classSettingDetailsViewModels = new List<ClassSettingDetailsViewModel>();
                        foreach (var item in classSettings)
                        {
                            ClassSettingDetailsViewModel classSettingDetailsViewModel = new ClassSettingDetailsViewModel()
                            {
                                Id = item.Id,
                                InstituteId = item.InstituteId,
                                CampusId = item.CampusId,
                                Admissible = item.Admissible,
                                ClassGroupId = item.ClassGroupId,
                                ClassGroupName = classGroupRepository.Get(item.ClassGroupId).GroupName,
                                ClassKey = item.ClassKey,
                                ClassLevelId = item.ClassLevelId,
                                ClassNameId = item.ClassNameId,
                                ClassName = classNameRepository.Get(item.ClassNameId).Name + "-" + item.ClassKey,
                                ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(item.ClassLevelId),
                                Sequence = item.Sequence,
                                IsPrevEduQual = item.IsPrevEduQual,
                                Note = item.Note,
                                Status = item.Status
                            };
                            classSettingDetailsViewModels.Add(classSettingDetailsViewModel);
                        }
                        commonDataListViewModel.lstClassSettingDetails = classSettingDetailsViewModels;

                        IEnumerable<ClassSubject> classSubjects = await classSubjectRepository.GetAsync();
                        List<ClassSubjectViewModel> classSubjectViewModels = new List<ClassSubjectViewModel>();
                        foreach (var item in classSubjects)
                        {
                            ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel()
                            {
                                Id = item.Id,
                                InstituteId = item.InstituteId,
                                CampusId = item.CampusId,
                                ClassSettingId = item.ClassSettingId,
                                SubjectId = item.SubjectId,
                                SubjectName = subjectRepository.Get(item.SubjectId).SubjectName,
                                SubjectCode = item.SubjectCode,
                                Note = item.Note
                            };
                            classSubjectViewModels.Add(classSubjectViewModel);
                        }
                        commonDataListViewModel.lstShiftSection = await shiftSectionRepository.GetAsync();
                        commonDataListViewModel.lstClassGroups = await classGroupRepository.GetAsync();
                        commonDataListViewModel.lstClassSetting = await classSettingRepository.GetAsync();
                        commonDataListViewModel.lstPrevEduQualClassSetting = await classSettingRepository.GetAsync();
                        commonDataListViewModel.lstClassName = await classNameRepository.GetAsync();
                        commonDataListViewModel.lstClassSubjects = classSubjectViewModels;
                        commonDataListViewModel.lstSubjects = await subjectRepository.GetAsync();
                    }
                    else if (token.UserRoles[0] == (byte)UserAccessType.InstituteAdmin)
                    {
                        IEnumerable<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x =>
                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active && x.Admissible);
                        List<ClassSettingDetailsViewModel> classSettingDetailsViewModels = new List<ClassSettingDetailsViewModel>();
                        foreach (var item in classSettings)
                        {
                            ClassSettingDetailsViewModel classSettingDetailsViewModel = new ClassSettingDetailsViewModel()
                            {
                                Id = item.Id,
                                InstituteId = item.InstituteId,
                                CampusId = item.CampusId,
                                Admissible = item.Admissible,
                                ClassGroupId = item.ClassGroupId,
                                ClassGroupName = classGroupRepository.Get(item.ClassGroupId).GroupName,
                                ClassKey = item.ClassKey,
                                ClassLevelId = item.ClassLevelId,
                                ClassNameId = item.ClassNameId,
                                ClassName = classNameRepository.Get(item.ClassNameId).Name + "-" + item.ClassKey,
                                ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(item.ClassLevelId),
                                Sequence = item.Sequence,
                                IsPrevEduQual = item.IsPrevEduQual,
                                Note = item.Note,
                                Status = item.Status
                            };
                            classSettingDetailsViewModels.Add(classSettingDetailsViewModel);
                        }
                        commonDataListViewModel.lstClassSettingDetails = classSettingDetailsViewModels;

                        List<ClassSubject> classSubjects = await classSubjectRepository.FilterListAsync(
                            x => (x.InstituteId == token.InstituteID || x.InstituteId == 0));
                        List<ClassSubjectViewModel> classSubjectViewModels = new List<ClassSubjectViewModel>();
                        foreach (var item in classSubjects)
                        {
                            ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel()
                            {
                                Id = item.Id,
                                InstituteId = item.InstituteId,
                                CampusId = item.CampusId,
                                ClassSettingId = item.ClassSettingId,
                                SubjectId = item.SubjectId,
                                SubjectName = subjectRepository.Get(item.SubjectId).SubjectName,
                                SubjectCode = item.SubjectCode,
                                Note = item.Note
                            };
                            classSubjectViewModels.Add(classSubjectViewModel);
                        }
                        commonDataListViewModel.lstShiftSection = await shiftSectionRepository.FilterListAsync(x =>
                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                        commonDataListViewModel.lstClassGroups = await classGroupRepository.FilterListAsync(x =>
                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                        commonDataListViewModel.lstClassSetting = await classSettingRepository.FilterListAsync(x =>
                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active && x.Admissible);
                        commonDataListViewModel.lstPrevEduQualClassSetting = await classSettingRepository.FilterListAsync(x =>
                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active && x.IsPrevEduQual);
                        commonDataListViewModel.lstClassName = await classNameRepository.FilterListAsync(x =>
                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                        commonDataListViewModel.lstClassSubjects = classSubjectViewModels;
                        commonDataListViewModel.lstSubjects = await subjectRepository.FilterListAsync(x =>
                        (x.InstituteId == token.InstituteID || x.InstituteId == 0) && x.Status == (byte)Status.Active);
                    }
                    else
                    {
                        IEnumerable<ClassSetting> classSettings = await classSettingRepository.FilterListAsync(x =>
                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                          || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0))
                          && x.Status == (byte)Status.Active && x.Admissible);
                        List<ClassSettingDetailsViewModel> classSettingDetailsViewModels = new List<ClassSettingDetailsViewModel>();
                        foreach (var item in classSettings)
                        {
                            ClassSettingDetailsViewModel classSettingDetailsViewModel = new ClassSettingDetailsViewModel()
                            {
                                Id = item.Id,
                                InstituteId = item.InstituteId,
                                CampusId = item.CampusId,
                                Admissible = item.Admissible,
                                ClassGroupId = item.ClassGroupId,
                                ClassGroupName = classGroupRepository.Get(item.ClassGroupId).GroupName,
                                ClassKey = item.ClassKey,
                                ClassLevelId = item.ClassLevelId,
                                ClassNameId = item.ClassNameId,
                                ClassName = classNameRepository.Get(item.ClassNameId).Name + "-" + item.ClassKey,
                                ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(item.ClassLevelId),
                                Sequence = item.Sequence,
                                IsPrevEduQual = item.IsPrevEduQual,
                                Note = item.Note,
                                Status = item.Status
                            };
                            classSettingDetailsViewModels.Add(classSettingDetailsViewModel);
                        }
                        commonDataListViewModel.lstClassSettingDetails = classSettingDetailsViewModels;

                        List<ClassSubject> classSubjects = await classSubjectRepository.FilterListAsync(
                            x => ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                        List<ClassSubjectViewModel> classSubjectViewModels = new List<ClassSubjectViewModel>();
                        foreach (var item in classSubjects)
                        {
                            ClassSubjectViewModel classSubjectViewModel = new ClassSubjectViewModel()
                            {
                                Id = item.Id,
                                InstituteId = item.InstituteId,
                                CampusId = item.CampusId,
                                ClassSettingId = item.ClassSettingId,
                                SubjectId = item.SubjectId,
                                SubjectName = subjectRepository.Get(item.SubjectId).SubjectName,
                                SubjectCode = item.SubjectCode,
                                Note = item.Note
                            };
                            classSubjectViewModels.Add(classSubjectViewModel);
                        }
                        commonDataListViewModel.lstShiftSection = await shiftSectionRepository.FilterListAsync(x =>
                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                        commonDataListViewModel.lstClassGroups = await classGroupRepository.FilterListAsync(x =>
                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                        commonDataListViewModel.lstClassSetting = await classSettingRepository.FilterListAsync(x =>
                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active
                                && x.Admissible);
                        commonDataListViewModel.lstPrevEduQualClassSetting = await classSettingRepository.FilterListAsync(x =>
                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active
                                && x.IsPrevEduQual);
                        commonDataListViewModel.lstClassName = await classNameRepository.FilterListAsync(x =>
                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                        commonDataListViewModel.lstClassSubjects = classSubjectViewModels;
                        commonDataListViewModel.lstSubjects = await subjectRepository.FilterListAsync(x =>
                        ((x.InstituteId == token.InstituteID && x.CampusId == token.CampusID)
                                || (x.InstituteId == 0 && x.CampusId == 0) || (x.InstituteId == token.InstituteID && x.CampusId == 0)) && x.Status == (byte)Status.Active);
                    }
                }

                if (commonDataListViewModel != null)
                {
                    response.StatusCode = (byte)StatusCode.Success;
                    response.ResponseObj = OrderDataList(commonDataListViewModel);
                }
            }
            catch (Exception e)
            {
                //response = await ExceptionLogger.LogExceptionAsync(e, token, response);
            }
            return response;
        }
        public CommonDataListViewModel OrderDataList(CommonDataListViewModel commonDataListViewModel)
        {
            commonDataListViewModel.lstAcademicInstitutes = commonDataListViewModel.lstAcademicInstitutes != null ?
                commonDataListViewModel.lstAcademicInstitutes.OrderBy(x => x.AcademicInstituteName).ToList() : null;
            commonDataListViewModel.lstAcademicYears = commonDataListViewModel.lstAcademicYears != null ?
                commonDataListViewModel.lstAcademicYears.OrderBy(x => x.YearName).ToList() : null;
            commonDataListViewModel.lstCampuses = commonDataListViewModel.lstCampuses != null ?
                commonDataListViewModel.lstCampuses.OrderBy(x => x.CampusName).ToList() : null;
            commonDataListViewModel.lstClassGroups = commonDataListViewModel.lstClassGroups != null ?
                commonDataListViewModel.lstClassGroups.OrderBy(x => x.GroupName).ToList() : null;


            if (commonDataListViewModel.lstClassName != null && commonDataListViewModel.lstClassSetting != null)
            {
                commonDataListViewModel.lstClassSettingDetails = commonDataListViewModel.lstClassName.Join(commonDataListViewModel.lstClassSetting,
               className => className.Id, classSetting => classSetting.ClassNameId, (name, setting) => new ClassSettingDetailsViewModel
               {
                   Id = setting.Id,
                   ClassName = name.Name + "-" + setting.ClassKey,
                   ClassLevelId = setting.ClassLevelId,
                   ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(setting.ClassLevelId),
                   ClassKey = setting.ClassKey,
                   InstituteId = setting.InstituteId,
                   CampusId = setting.CampusId,
                   ClassGroupId = setting.ClassGroupId,
                   Admissible = setting.Admissible
               }).ToList();
            }
            if (commonDataListViewModel.lstClassName != null && commonDataListViewModel.lstPrevEduQualClassSetting != null)
            {
                commonDataListViewModel.lstPrevEduQualClassSettingDetails = commonDataListViewModel.lstClassName.Join(commonDataListViewModel.lstPrevEduQualClassSetting,
               className => className.Id, classSetting => classSetting.ClassNameId, (name, setting) => new ClassSettingDetailsViewModel
               {
                   Id = setting.Id,
                   ClassName = name.Name + "-" + setting.ClassKey,
                   ClassLevelId = setting.ClassLevelId,
                   ClassLevelName = Formater.GetEnumValueDescription<InstituteType>(setting.ClassLevelId),
                   ClassKey = setting.ClassKey,
                   InstituteId = setting.InstituteId,
                   CampusId = setting.CampusId,
                   ClassGroupId = setting.ClassGroupId,
                   Admissible = setting.Admissible
               }).ToList();
            }
            commonDataListViewModel.lstClassPeriod = commonDataListViewModel.lstClassPeriod != null ?
                commonDataListViewModel.lstClassPeriod.OrderBy(x => x.PeriodName).ToList() : null;
            commonDataListViewModel.lstClassSubjects = commonDataListViewModel.lstClassSubjects != null ?
                commonDataListViewModel.lstClassSubjects.OrderBy(x => x.SubjectName).ToList() : null;
            commonDataListViewModel.lstShiftSection = commonDataListViewModel.lstShiftSection != null ?
                commonDataListViewModel.lstShiftSection.OrderBy(x => x.ShiftSectionName).ToList() : null;
            commonDataListViewModel.lstSubjects = commonDataListViewModel.lstSubjects != null ?
                commonDataListViewModel.lstSubjects.OrderBy(x => x.SubjectName).ToList() : null;

            return commonDataListViewModel;
        }
    }
}
