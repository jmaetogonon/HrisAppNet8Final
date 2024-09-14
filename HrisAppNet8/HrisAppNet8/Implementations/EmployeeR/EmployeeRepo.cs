using Microsoft.AspNetCore.Components.Authorization;
using ShareLibrary.Models.EmployeeM.DTOs;

namespace HrisAppNet8.Implementations.EmployeeR
{
    public class EmployeeRepo(DataContext context, IWebHostEnvironment evs, AuthenticationStateProvider authenticationStateProvider) : IEmployeeM
    {
        private readonly DataContext context = context;
        private readonly IWebHostEnvironment _evs = evs ?? throw new ArgumentNullException(nameof(evs));
        private readonly AuthenticationStateProvider _authenticationStateProvider = authenticationStateProvider;

        #region EMPLOYEE

        public async Task<string> CreateObj(EmployeeT model)
        {
            context.EmployeeT.Add(model);
            await context.SaveChangesAsync();

            return model.Verify_Id;
        }

        public async Task<EmployeeT> DeleteObj(int id)
        {
            var obj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.EmployeeT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<EmployeeT>> GetAllObj() => await context.EmployeeT
                .Include(em => em.Status)
                .Include(em => em.EmploymentStatus)
                .Include(em => em.EmerRelationship)
                .Include(em => em.Gender)
                .Include(em => em.CivilStatus)
                .Include(em => em.Division)
                .Include(em => em.Department)
                .Include(em => em.Area)
                .Include(em => em.SubPosition)
                .Include(em => em.SubPosition!.Position)
                .OrderBy(em => em.Id)
            .ToListAsync();

        public async Task<List<EmployeeT>> GetAllActiveEmployees() => await context.EmployeeT
                .Include(em => em.Status)
                .Include(em => em.EmploymentStatus)
                .Include(em => em.EmerRelationship)
                .Include(em => em.Gender)
                .Include(em => em.CivilStatus)
                .Include(em => em.Division)
                .Include(em => em.Department)
                .Include(em => em.Area)
                .Include(em => em.SubPosition!.Position)
            .Where(e => e.DateInactiveStatus == null || e.DateInactiveStatus >= DateTime.Now)
            .ToListAsync();

        public async Task<EmployeeT> GetSingleObj(int id)
        {
            var obj = await context.EmployeeT
                .Include(em => em.Status)
                .Include(em => em.EmploymentStatus)
                .Include(em => em.EmerRelationship)
                .Include(em => em.Gender)
                .Include(em => em.CivilStatus)
                .Include(em => em.Division)
                .Include(em => em.Department)
                .Include(em => em.Area)
                .Include(em => em.SubPosition!.Position)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<EmployeeT> GetSingleObjByVerify(string verid)
        {
            var obj = await context.EmployeeT
                .Include(em => em.Status)
                .Include(em => em.EmploymentStatus)
                .Include(em => em.EmerRelationship)
                .Include(em => em.Gender)
                .Include(em => em.CivilStatus)
                .Include(em => em.Division)
                .Include(em => em.Department)
                .Include(em => em.Area)
                .Include(em => em.SubPosition!.Position)
                .FirstOrDefaultAsync(x => x.Verify_Id == verid);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<EmployeeT> UpdateObj(EmployeeT model)
        {
            var obj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.FirstName = model.FirstName;
            obj.FirstName = model.FirstName;
            obj.LastName = model.LastName;
            obj.MiddleName = model.MiddleName;
            obj.Extension = model.Extension;
            obj.MobileNumber = model.MobileNumber;
            obj.Email = model.Email;
            obj.Height = model.Height;
            obj.Weight = model.Weight;
            obj.Birthdate = (DateTime)model.Birthdate!;
            obj.Age = model.Age;
            obj.Nationality = model.Nationality;
            obj.GenderId = model.GenderId;
            obj.CivilStatusId = model.CivilStatusId;
            obj.Religion = model.Religion;

            DateTime currentDate = DateTime.Today;
            int age = currentDate.Year - model.Birthdate.Year;

            if (model.Birthdate > currentDate.AddYears(-age))
                age--;

            obj.Age = age;

            await context.SaveChangesAsync();
            var returnobj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<EmployeeT> UpdatePersonalDetails(Emp_PersonalDetailsDTO model)
        {
            var obj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            obj!.FirstName = model.FirstName;
            obj.FirstName = model.FirstName;
            obj.LastName = model.LastName;
            obj.MiddleName = model.MiddleName;
            obj.Extension = model.Extension;
            obj.MobileNumber = model.MobileNumber;
            obj.Email = model.Email;
            obj.Height = model.Height;
            obj.Weight = model.Weight;
            obj.Birthdate = (DateTime)model.Birthdate!;
            obj.Age = model.Age;
            obj.Nationality = model.Nationality;
            obj.GenderId = model.GenderId;
            obj.CivilStatusId = model.CivilStatusId;
            obj.Religion = model.Religion;

            DateTime currentDate = DateTime.Today;
            int age = currentDate.Year - model.Birthdate!.Value.Year;

            if (model.Birthdate > currentDate.AddYears(-age))
                age--;

            obj.Age = age;

            var payroll = await context.Emp_PayrollT.FirstOrDefaultAsync(x => x.Verify_Id == model.Verify_Id);
            payroll!.SSSNum = model.SSSNum;
            payroll.TINNum = model.TINNum;
            payroll.PhilHealthNum = model.PhilHealthNum;
            payroll.HDMFNum = model.HDMFNum;

            await context.SaveChangesAsync();
            var returnobj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<EmployeeT> UpdateWorkInfo(Emp_WorkDetailsDTO model)
        {
            var obj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            var payrollobj = await context.Emp_PayrollT.FirstOrDefaultAsync(x => x.Verify_Id == model.Verify_Id);
            var employmentobj = await context.Emp_EmploymentDateT.FirstOrDefaultAsync(x => x.Verify_Id == model.Verify_Id);
            var oldposition = await context.SubPositionT.FirstOrDefaultAsync(e => e.Id == obj!.SubPositionId);
            var lastHistory = await context.Emp_PosHistoryT.OrderByDescending(e => e.Id).FirstOrDefaultAsync(x => x.Verify_Id == model.Verify_Id);

            //EMPLOYEE
            if (model.StatusId == 1)
            {
                obj!.DateInactiveStatus = null;
            }
            obj!.EmployeeNo = model.EmployeeNo;
            obj.DateHired = model.DateHired;
            obj.EmploymentStatusId = model.EmploymentStatusId;
            obj.AreaId = model.AreaId;
            obj.DivisionId = model.DivisionId;
            obj.DepartmentId = model.DepartmentId;
            obj.SectionId = model.SectionId;
            obj.SubPositionId = model.SubPositionId;
            obj.StatusId = model.StatusId;
            payrollobj!.BiometricID = model.BiometricID;

            //EMPLOYMENT DATE
            employmentobj!.EmpmentStatusId = model.EmploymentStatusId;
            employmentobj!.ProbationStartDate = model.ProbationStartDate;
            employmentobj.ProbationEndDate = model.ProbationEndDate;
            employmentobj.CasualStartDate = model.CasualStartDate;
            employmentobj.CasualEndDate = model.CasualEndDate;
            employmentobj.RegularizationDate = model.RegularizationDate;
            employmentobj.ResignationDate = model.ResignationDate;
            employmentobj.FixedStartDate = model.FixedStartDate;
            employmentobj.FixedEndDate = model.FixedEndDate;
            employmentobj.ProjStartDate = model.ProjStartDate;
            employmentobj.ProjEndDate = model.ProjEndDate;
            employmentobj.ResignationDate = model.DateInactiveStatus;

            //UPDATE SUB POSITION IF NAG INACTIVE SI EMPLOYEE
            if (model.StatusId != 1)
            {
                //UPDATE EMPLOYEE HISTORY IF NAG RESIGN/DEPART SI EMPLOYEE
                lastHistory!.DateModified = DateTime.Now;
                lastHistory.DateEnded = model.DateInactiveStatus;
                lastHistory.EmploymentStatusId = model.EmploymentStatusId;

                oldposition!.Status = "Vacant";
                oldposition.VacantDate = model.DateInactiveStatus;

                await context.SaveChangesAsync();
            }
            else
            {
                //UPDATE SUB POSITION IF NAG CHANGE SYAG POSITION WHILE ACTIVE
                if (oldposition?.Id != model.SubPositionId)
                {
                    oldposition!.Status = "Vacant";
                    oldposition.Emp_VerifyId = string.Empty;
                    oldposition.ActiveDate = null;

                    var newposition = await context.SubPositionT.FirstOrDefaultAsync(e => e.Id == obj!.SubPositionId);
                    newposition!.Status = "Active";
                    newposition.Emp_VerifyId = model.Verify_Id;
                    newposition.ActiveDate = DateTime.Now;

                    await context.SaveChangesAsync();
                }
            }

            await context.SaveChangesAsync();
            var returnobj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<EmployeeT> UpdateCompensation(Emp_WorkDetailsDTO model)
        {
            var obj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            var payrollobj = await context.Emp_PayrollT.FirstOrDefaultAsync(x => x.Verify_Id == model.Verify_Id);

            payrollobj!.RateTypeId = model.RateTypeId;
            payrollobj.CashbondId = model.CashBondId;
            payrollobj.MealAllowance = model.MealAllowance;
            payrollobj.BankAcc = model.BankAcc;

            await context.SaveChangesAsync();
            var returnobj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<EmployeeT> UpdateAddress(Emp_AddressDTO model)
        {
            var obj = await context.Emp_AddressT.FirstOrDefaultAsync(x => x.Verify_Id == model.Verify_Id);

            obj!.CurrentAdd = model.CurrentAdd;
            obj.CurrentCity = model.CurrentCity;
            obj.CurrentProvince = model.CurrentProvince;
            obj.CurrentZipCode = model.CurrentZipCode;
            obj.PermanentCountry = model.PermanentCountry;
            obj.PermanentAdd = model.PermanentAdd;
            obj.PermanentCity = model.PermanentCity;
            obj.PermanentProvince = model.PermanentProvince;
            obj.PermanentZipCode = model.PermanentZipCode;
            obj.CurrentCountry = model.CurrentCountry;

            await context.SaveChangesAsync();
            var returnobj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<EmployeeT> UpdateEmerContact(Emp_AddressDTO model)
        {
            var obj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Verify_Id == model.Verify_Id);

            obj!.EmerName = model.EmerName;
            obj.EmerMobNum = model.EmerMobNum;
            obj.EmerAddress = model.EmerAddress;
            obj.EmerRelationshipId = model.EmerRelationshipId;

            await context.SaveChangesAsync();
            var returnobj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<EmployeeT> UpdateRateHistoryDTO(Emp_RateHistoryDTO model)
        {
            var obj = await context.Emp_RateHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);

            obj!.DateModified = model.DateModified;
            obj.EffEndDate = model.EffEndDate;
            obj.EffEndDate = model.EffEndDate;

            await context.SaveChangesAsync();
            var returnobj = await context.EmployeeT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion EMPLOYEE

        //====================================================================================================================================================================

        #region ADDRESS

        public async Task CreateAddress(Emp_AddressT model)
        {
            context.Emp_AddressT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_AddressT> DeleteAddress(int id)
        {
            var obj = await context.Emp_AddressT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_AddressT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<Emp_AddressT> GetAllAddressByEmp(string verid)
        {
            var obj = await context.Emp_AddressT.FirstOrDefaultAsync(x => x.Verify_Id == verid);
            if (obj is null) return null!;
            return obj;
        }

        public async Task<Emp_AddressT> GetSingleAddress(int id)
        {
            var obj = await context.Emp_AddressT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<Emp_AddressT> UpdateAddress(Emp_AddressT model)
        {
            var obj = await context.Emp_AddressT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.CurrentAdd = model.CurrentAdd;
            obj.CurrentCity = model.CurrentCity;
            obj.CurrentProvince = model.CurrentProvince;
            obj.CurrentZipCode = model.CurrentZipCode;
            obj.PermanentCountry = model.PermanentCountry;
            obj.PermanentAdd = model.PermanentAdd;
            obj.PermanentCity = model.PermanentCity;
            obj.PermanentProvince = model.PermanentProvince;
            obj.PermanentZipCode = model.PermanentZipCode;
            obj.CurrentCountry = model.CurrentCountry;

            await context.SaveChangesAsync();
            var returnobj = await context.Emp_AddressT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion ADDRESS

        //====================================================================================================================================================================

        #region EMPLOYMENT DATE

        public async Task CreateEmploymentDate(Emp_EmploymentDateT model)
        {
            context.Emp_EmploymentDateT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_EmploymentDateT> DeleteEmploymentDate(int id)
        {
            var obj = await context.Emp_EmploymentDateT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_EmploymentDateT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<Emp_EmploymentDateT> GetAllEmploymentDateByEmp(string verid)
        {
            var obj = await context.Emp_EmploymentDateT.FirstOrDefaultAsync(x => x.Verify_Id == verid);
            if (obj is null) return null!;
            return obj;
        }

        public async Task<List<Emp_EmploymentDateT>> GetAllEmploymentDateList() => await context.Emp_EmploymentDateT.ToListAsync();

        public async Task<Emp_EmploymentDateT> GetSingleEmploymentDate(int id)
        {
            var obj = await context.Emp_EmploymentDateT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<Emp_EmploymentDateT> UpdateEmploymentDate(Emp_EmploymentDateT model)
        {
            var obj = await context.Emp_EmploymentDateT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.EmpmentStatusId = model.EmpmentStatusId;
            obj.ProbationStartDate = model.ProbationStartDate;
            obj.ProbationEndDate = model.ProbationEndDate;
            obj.CasualStartDate = model.CasualStartDate;
            obj.CasualEndDate = model.CasualEndDate;
            obj.RegularizationDate = model.RegularizationDate;
            obj.ResignationDate = model.ResignationDate;
            obj.FixedStartDate = model.FixedStartDate;
            obj.FixedEndDate = model.FixedEndDate;
            obj.ProjStartDate = model.ProjStartDate;
            obj.ProjEndDate = model.ProjEndDate;

            await context.SaveChangesAsync();
            var returnobj = await context.Emp_EmploymentDateT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion EMPLOYMENT DATE

        //====================================================================================================================================================================

        #region PAYROLL

        public async Task CreatePayroll(Emp_PayrollT model)
        {
            context.Emp_PayrollT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_PayrollT> DeletePayroll(int id)
        {
            var obj = await context.Emp_PayrollT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_PayrollT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<Emp_PayrollT> GetAllPayrollByEmp(string verid)
        {
            var obj = await context.Emp_PayrollT.Include(e => e.RateType).Include(e => e.Cashbond).FirstOrDefaultAsync(x => x.Verify_Id == verid);
            if (obj is null) return null!;
            return obj;
        }

        public async Task<List<Emp_PayrollT>> GetAllPayrollList() => await context.Emp_PayrollT.Include(e => e.RateType).Include(e => e.Cashbond).ToListAsync();

        public async Task<Emp_PayrollT> GetSinglePayroll(int id)
        {
            var obj = await context.Emp_PayrollT.Include(e => e.RateType).Include(e => e.Cashbond).FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<Emp_PayrollT> UpdatePayroll(Emp_PayrollT model)
        {
            var obj = await context.Emp_PayrollT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Rate = model.Rate;
            obj.RateTypeId = model.RateTypeId;
            obj.CashbondId = model.CashbondId;
            obj.MealAllowance = model.MealAllowance;
            obj.BiometricID = model.BiometricID;
            obj.BankAcc = model.BankAcc;
            obj.TINNum = model.TINNum;
            obj.SSSNum = model.SSSNum;
            obj.PhilHealthNum = model.PhilHealthNum;
            obj.HDMFNum = model.HDMFNum;

            await context.SaveChangesAsync();
            var returnobj = await context.Emp_PayrollT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion PAYROLL

        //====================================================================================================================================================================

        #region RATE HISTORY

        public async Task CreateRateHistory(Emp_RateHistoryT model)
        {
            context.Emp_RateHistoryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_RateHistoryT> DeleteRateHistory(int id)
        {
            var obj = await context.Emp_RateHistoryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_RateHistoryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_RateHistoryT>> GetAllRateHistoryByEmp(int id) => await context.Emp_RateHistoryT
            .Include(x => x.Employee)
            .Include(x => x.Employee!.SubPosition)
            .Include(x => x.Employee!.SubPosition!.Position)
            .Where(x => x.EmployeeId == id && x.EffEndDate != null)
            .OrderByDescending(e => e.EffEndDate).ToListAsync();

        public async Task<Emp_RateHistoryT> GetSingleRateHistory(int id)
        {
            var obj = await context.Emp_RateHistoryT
                .Include(x => x.Employee)
                .Include(x => x.Employee!.SubPosition)
                .Include(x => x.Employee!.SubPosition!.Position).FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<Emp_RateHistoryT> GetLastHistoryWithoutDateEnded(int empid)
        {
            var obj = await context.Emp_RateHistoryT
                .Where(x => x.EmployeeId == empid && x.EffEndDate == null)
                .Include(x => x.Employee)
            .Include(x => x.Employee!.SubPosition)
            .Include(x => x.Employee!.SubPosition!.Position)
            .OrderByDescending(x => x.DateStarted).FirstOrDefaultAsync();
            if (obj is null) return null!;

            return obj;
        }

        public async Task<Emp_RateHistoryT> UpdateRateHistory(Emp_RateHistoryT model)
        {
            var obj = await context.Emp_RateHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.DateModified = model.DateModified;
            obj.DateEnded = model.DateEnded;

            await context.SaveChangesAsync();
            var returnobj = await context.Emp_RateHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion RATE HISTORY

        //====================================================================================================================================================================

        #region POS HISTORY

        public async Task CreatePosHistory(Emp_PosHistoryT model)
        {
            context.Emp_PosHistoryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_PosHistoryT> DeletePosHistory(int id)
        {
            var obj = await context.Emp_PosHistoryT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_PosHistoryT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_PosHistoryT>> GetAllPosHistoryByEmp(string verid) => await context.Emp_PosHistoryT
                .Include(e => e.EmploymentStatus)
                .Include(e => e.NewPosition)
                .Include(e => e.NewPosition!.Position)
                .Include(e => e.NewArea)
                .Include(e => e.NewDepartment)
                .OrderByDescending(e => e.DateEnded)
                .Where(x => x.Verify_Id == verid && x.DateEnded != null).ToListAsync();

        public async Task<Emp_PosHistoryT> GetSinglePosHistory(int id)
        {
            var obj = await context.Emp_PosHistoryT
                .Include(e => e.EmploymentStatus)
                .Include(e => e.NewPosition)
                .Include(e => e.NewPosition!.Position)
                .Include(e => e.NewArea)
                .Include(e => e.NewDepartment)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<Emp_PosHistoryT> UpdatePosHistory(Emp_PosHistoryT model)
        {
            var obj = await context.Emp_PosHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.DateModified = model.DateModified;
            obj.DateEnded = model.DateEnded;

            await context.SaveChangesAsync();
            var returnobj = await context.Emp_PosHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<Emp_PosHistoryT> GetLastEmpPosHistory(string verid)
        {
            var obj = await context.Emp_PosHistoryT
                .Include(e => e.EmploymentStatus)
                .Include(e => e.NewPosition)
                .Include(e => e.NewPosition!.Position)
                .Include(e => e.NewArea)
                .Include(e => e.NewDepartment)
                .OrderByDescending(e => e.Id)
                .FirstOrDefaultAsync(x => x.Verify_Id == verid);
            if (obj is null) return null!;

            return obj;
        }

        #endregion POS HISTORY

        //====================================================================================================================================================================

        #region FOR EVAL

        public async Task CreateForEval(Emp_EvaluationT model)
        {
            context.Emp_EvaluationT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_EvaluationT> DeleteForEval(int id)
        {
            var obj = await context.Emp_EvaluationT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            context.Emp_EvaluationT.Remove(obj);
            await context.SaveChangesAsync();
            return obj;
        }

        public async Task<List<Emp_EvaluationT>> GetAllForEval() => await context.Emp_EvaluationT.Where(e => e.EvalStatus != "Done" && e.EvalStatus != "Inactive").ToListAsync();

        public async Task<Emp_EvaluationT> GetSingleForEval(int id)
        {
            var obj = await context.Emp_EvaluationT.FirstOrDefaultAsync(x => x.Id == id);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<Emp_EvaluationT> UpdateForEval(Emp_EvaluationT model)
        {
            var obj = await context.Emp_EvaluationT.FirstOrDefaultAsync(x => x.Verify_Id == model.Verify_Id);
            if (obj is null) return null!;

            obj.Eval1Status = model.Eval1Status;
            obj.Eval2Status = model.Eval2Status;
            obj.Eval3Status = model.Eval3Status;
            obj.Eval5Status = model.Eval5Status;

            if (obj.Eval5Status == "Done")
            {
                obj.EvalStatus = "Done";
            }
            else
            {
                obj.EvalStatus = "Pending";
            }

            await context.SaveChangesAsync();
            var returnobj = await context.Emp_EvaluationT.FirstOrDefaultAsync(x => x.Verify_Id == model.Verify_Id);
            return returnobj!;
        }

        public async Task<Emp_EvaluationT> GenerateStatus(string verifyId, DateTime datehired, string _evalStatus)
        {
            await Task.Delay(1);
            int totalMonth = 12;

            DateTime todayDate = DateTime.Now;
            int calculateMonth = todayDate.Month - datehired.Month;

            if (calculateMonth < 0)
            {
                calculateMonth += totalMonth;
            }
            else if (calculateMonth > 0)
            {
                Console.WriteLine("calmonth " + calculateMonth);
            }

            switch (calculateMonth)
            {
                case 0:
                    if (datehired.Year < DateTime.Now.Year - 1)
                    {
                        Emp_EvaluationT case0eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = "Done",
                            Eval2Status = "Done",
                            Eval3Status = "Done",
                            Eval5Status = "Done",
                            EvalStatus = "Done",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case0eval;
                    }
                    else
                    {
                        Emp_EvaluationT case0eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = "Pending",
                            Eval2Status = "Pending",
                            Eval3Status = "Pending",
                            Eval5Status = "Pending",
                            EvalStatus = "Pending",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case0eval;
                    }
                case 1:
                    if (datehired.Year < DateTime.Now.Year - 1)
                    {
                        Emp_EvaluationT case1eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = "Done",
                            Eval2Status = "Done",
                            Eval3Status = "Done",
                            Eval5Status = "Done",
                            EvalStatus = "Done",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case1eval;
                    }
                    else
                    {
                        Emp_EvaluationT case1eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = _evalStatus,
                            Eval2Status = "Pending",
                            Eval3Status = "Pending",
                            Eval5Status = "Pending",
                            EvalStatus = "Pending",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case1eval;
                    }
                case 2:
                    if (datehired.Year < DateTime.Now.Year - 1)
                    {
                        Emp_EvaluationT case2eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = "Done",
                            Eval2Status = "Done",
                            Eval3Status = "Done",
                            Eval5Status = "Done",
                            EvalStatus = "Done",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case2eval;
                    }
                    else
                    {
                        Emp_EvaluationT case2eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = "Done",
                            Eval2Status = _evalStatus,
                            Eval3Status = "Pending",
                            Eval5Status = "Pending",
                            EvalStatus = "Pending",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case2eval;
                    }
                case 3:
                    if (datehired.Year < DateTime.Now.Year - 1)
                    {
                        Emp_EvaluationT case3eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = "Done",
                            Eval2Status = "Done",
                            Eval3Status = "Done",
                            Eval5Status = "Done",
                            EvalStatus = "Done",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case3eval;
                    }
                    else
                    {
                        Emp_EvaluationT case3eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = "Done",
                            Eval2Status = "Done",
                            Eval3Status = _evalStatus,
                            Eval5Status = "Pending",
                            EvalStatus = "Pending",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case3eval;
                    }
                case 5:
                    if (datehired.Year < DateTime.Now.Year - 1)
                    {
                        Emp_EvaluationT case5eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = "Done",
                            Eval2Status = "Done",
                            Eval3Status = "Done",
                            Eval5Status = "Done",
                            EvalStatus = "Done",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case5eval;
                    }
                    else
                    {
                        Emp_EvaluationT case5eval = new()
                        {
                            Verify_Id = verifyId,
                            Eval1Status = "Done",
                            Eval2Status = "Done",
                            Eval3Status = "Done",
                            Eval5Status = _evalStatus,
                            EvalStatus = "Done",
                            DateHired = datehired,
                            DateEvaluate = todayDate,
                            TimesEvaluate = +1
                        };
                        return case5eval;
                    }
                default:
                    Emp_EvaluationT defaulteval = new()
                    {
                        Verify_Id = verifyId,
                        Eval1Status = "Done",
                        Eval2Status = "Done",
                        Eval3Status = "Done",
                        Eval5Status = "Done",
                        EvalStatus = "Done",
                        DateHired = datehired,
                        DateEvaluate = todayDate,
                        TimesEvaluate = +1
                    };
                    return defaulteval;
            }
        }

        #endregion FOR EVAL

        //====================================================================================================================================================================

        #region LEAVE CREDITS

        public async Task CreateLeaveCredit(Emp_LeaveCreditT model)
        {
            context.Emp_LeaveCreditT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_LeaveCreditT> GetAllLeaveCreditByEmp(int empid)
        {
            var obj = await context.Emp_LeaveCreditT.FirstOrDefaultAsync(x => x.EmployeeId == empid);
            if (obj is null) return null!;

            return obj;
        }

        public async Task<double> GetCountExistLeaveCred(int empid, string type)
        {
            var objlist = await context.Emp_LeaveHistoryT
                .Include(e => e.LeaveType)
                .Where(x => x.EmployeeId == empid
                            && x.LeaveType!.Name == type
                            && x.Status == "Approved"
                            && x.From != null
                            && x.From.Value.Year == DateTime.Now.Year
                            && x.To != null
                            && x.To.Value.Year == DateTime.Now.Year)
                .ToListAsync();

            double sum = 0;
            foreach (var item in objlist)
            {
                sum += double.Parse(item.NoOfDays);
            }

            return sum;
        }

        public async Task<Emp_LeaveCreditT> UpdateLeaveCredit(Emp_LeaveCreditT model)
        {
            var obj = await context.Emp_LeaveCreditT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.EL = model.EL;
            obj.ML = model.ML;
            obj.PL = model.PL;
            obj.SL = model.SL;
            obj.VL = model.VL;
            obj.OL = model.OL;

            await context.SaveChangesAsync();
            var returnobj = await context.Emp_LeaveCreditT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        //======
        public async Task CreateLeaveHistory(Emp_LeaveHistoryT model)
        {
            context.Emp_LeaveHistoryT.Add(model);
            await context.SaveChangesAsync();
        }

        public async Task<Emp_LeaveHistoryT> UpdateLeaveStatus(Emp_LeaveHistoryT model)
        {
            var obj = await context.Emp_LeaveHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            if (obj is null) return null!;

            obj.Status = model.Status;

            await context.SaveChangesAsync();
            var returnobj = await context.Emp_LeaveHistoryT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        public async Task<List<Emp_LeaveHistoryT>> GetAllLeaveHistoryByEmpForThisYear(int empid) => await context.Emp_LeaveHistoryT
                        .Include(e => e.LeaveType)
                        .Include(e => e.Employee)
                        .Where(x => x.EmployeeId == empid
                                    && x.From != null && x.From.Value.Year == DateTime.Now.Year
                                    && x.To != null && x.To.Value.Year == DateTime.Now.Year)
                        .ToListAsync();

        public async Task<List<Emp_LeaveHistoryT>> GetAllLeaveHistoryForThisYear() => await context.Emp_LeaveHistoryT
                        .Include(e => e.LeaveType)
                        .Include(e => e.Employee)
                        .Where(x => x.From != null && x.From.Value.Year == DateTime.Now.Year
                                    && x.To != null && x.To.Value.Year == DateTime.Now.Year)
                        .ToListAsync();

        #endregion LEAVE CREDITS

        //====================================================================================================================================================================

        #region IMAGE

        public async Task<EmpPictureT> GetImageProfileModel(string verCode)
        {
            var obj = await context.EmpPictureT.FirstOrDefaultAsync(e => e.Verify_Id == verCode);
            if (obj == null)
                return null!;
            return obj;
        }

        public async Task<byte[]> GetImageByte(string verCode, int gender)
        {
            string _nullfilename = "avatarorimage.jpg";

            try
            {
                var _model = context.EmpPictureT.FirstOrDefault(d => d.Verify_Id == verCode);
                if (_model == null)
                {
                    //var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
                    //var _nullurl = "C:\\Users\\joche\\source\\repos\\02 Final Working Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
                    var _nullurl = "D:\\Published\\LiveHrisApp\\wwwroot\\images\\icons";
                    if (gender == 1) // male
                    {
                        _nullfilename = "avatarmaleholder.jpg";
                    }
                    else
                    {
                        _nullfilename = "avatarfemaleholder.jpg";
                    }
                    var _nullpath = Path.Combine(_evs.ContentRootPath, _nullurl, _nullfilename);

                    var _nullmemory = new MemoryStream();
                    using (var _stream = new FileStream(_nullpath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        await _stream.CopyToAsync(_nullmemory);
                    }
                    _nullmemory.Position = 0;
                    return _nullmemory.ToArray();
                }

                var _path = Path.Combine(_evs.ContentRootPath, _model.Img_URL, _model.Img_Filename);

                var _memory = new MemoryStream();
                using (var _stream = new FileStream(_path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    await _stream.CopyToAsync(_memory);
                }
                _memory.Position = 0;
                return _memory.ToArray();
            }
            catch (Exception)
            {
                var _nullurl = "D:\\Published\\LiveHrisApp\\wwwroot\\images\\icons";
                //var _nullurl = "C:\\Users\\jmabasa\\source\\repos\\01 Mae Main Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
                //var _nullurl = "C:\\Users\\joche\\source\\repos\\02 Final Working Projects\\HrisAppNet8\\HrisAppNet8\\HrisAppNet8\\wwwroot\\images\\icons";
                if (gender == 1) // male
                {
                    _nullfilename = "avatarmaleholder.jpg";
                }
                else
                {
                    _nullfilename = "avatarfemaleholder.jpg";
                }
                var _nullpath = Path.Combine(_evs.ContentRootPath, _nullurl, _nullfilename);

                var _nullmemory = new MemoryStream();
                using (var _stream = new FileStream(_nullpath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    await _stream.CopyToAsync(_nullmemory);
                }
                _nullmemory.Position = 0;
                return _nullmemory.ToArray();
            }
        }

        public async Task<string> CreateEmpImage(EmpPictureT model)
        {
            if (model is null) return "NoObject";

            var filePath = Path.Combine(_evs.ContentRootPath, "EmployeeImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                //await model.Att_ImgData.CopyToAsync(memoryStream);
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            EmpPictureT _Model = new()
            {
                EmployeeNo = model.EmployeeNo,
                Img_Filename = model.Img_Filename,
                Img_Contenttype = model.Img_Contenttype,
                Img_URL = filePath,
                DivisionId = model.DivisionId,
                LastName = model.LastName,
                DepartmentId = model.DepartmentId,
                Img_Data = null,
                Img_Date = DateTime.Now,
                Verify_Id = model.Verify_Id,
            };

            context.EmpPictureT.Add(_Model);
            await context.SaveChangesAsync();

            return "Success";
        }

        public async Task<EmpPictureT> UpdateEmpImage(EmpPictureT model)
        {
            var filePath = Path.Combine(_evs.ContentRootPath, "EmployeeImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            var obj = await context.EmpPictureT.FirstOrDefaultAsync(e => e.Verify_Id == model.Verify_Id);

            obj!.Img_Filename = model.Img_Filename;
            obj!.Img_URL = model.Img_URL;
            obj!.Img_Contenttype = model.Img_Contenttype;
            obj!.Img_Data = null;

            await context.SaveChangesAsync();

            var returnobj = await context.EmpPictureT.FirstOrDefaultAsync(x => x.Id == model.Id);
            return returnobj!;
        }

        #endregion IMAGE

        //====================================================================================================================================================================

        #region EMP PDFS

        public async Task<string> CreateEmpDocument(DocumentT model)
        {
            if (model is null) return "NoObject";

            var filePath = Path.Combine(_evs.ContentRootPath, "EmployeeImages", model.Verify_Id + "_" + model.LastName);
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);

            using (var memoryStream = new MemoryStream())
            {
                //await model.Att_ImgData.CopyToAsync(memoryStream);
                System.IO.File.WriteAllBytes(Path.Combine(filePath, model.Img_Filename), model.Img_Data!);
            }

            DocumentT _Model = new()
            {
                EmployeeNo = model.EmployeeNo,
                Img_Filename = model.Img_Filename,
                Img_Contenttype = model.Img_Contenttype,
                Img_URL = filePath,
                DivisionId = model.DivisionId,
                LastName = model.LastName,
                DepartmentId = model.DepartmentId,
                Img_Data = null,
                Img_Date = DateTime.Now.Date,
                Verify_Id = model.Verify_Id,
            };

            context.DocumentT.Add(_Model);
            await context.SaveChangesAsync();

            return "Success";
        }

        public async Task<List<DocumentT>> GetAllDocuments(string verifyid) => await context.DocumentT.Where(e => e.Verify_Id.Equals(verifyid)).OrderBy(e => e.Img_Filename).ToListAsync();

        public async Task<byte[]> GetDocumentByte(string verCode, string filename)
        {
            try
            {
                var _model = context.DocumentT.FirstOrDefault(d => d.Verify_Id == verCode && d.Img_Filename == filename);
                if (_model == null)
                {
                    return null!;
                }
                var _path = Path.Combine(_evs.ContentRootPath, _model.Img_URL, _model.Img_Filename);

                var _memory = new MemoryStream();
                using (var _stream = new FileStream(_path, FileMode.Open))
                {
                    await _stream.CopyToAsync(_memory);
                }
                _memory.Position = 0;
                return _memory.ToArray();
            }
            catch (Exception)
            {
                return null!;
            }
        }

        public async Task<int> IsDocuFileNameExist(string verCode, string fileName)
        {
            var masterlist = await context.DocumentT.Where(e => e.Verify_Id.Equals(verCode) && e.Img_Filename.ToLower() == fileName.ToLower()).ToListAsync();
            return masterlist.Count;
        }

        #endregion EMP PDFS

        //====================================================================================================================================================================

        #region EMP POS HISTORY

        public async Task<List<Emp_PosHistoryT>> GetEmpPosHistoryDateEndedIsNotNullByPosCode(string poscode) => await context.Emp_PosHistoryT.Where(x => x.NewPosition!.Position!.PosCode == poscode && x.DateEnded != null).ToListAsync();

        #endregion EMP POS HISTORY
    }
}