using Diagnostic.Domain.APT;
using Diagnostic.Domain.PT;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.APT
{
    public class APTAppointmentManager : BaseDataManager, IAPTAppointment
    {
        public APTAppointmentManager(DiagnosticDbConModel context) : base(context) { }

        #region Appointment

        public IList<APT_AppointmentListDTO> GetAllAppointments()
        {
            try
            {
                return GetListData<APT_AppointmentListDTO>("EXEC GetAllAppointments");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<APT_AppointmentListDTO> GetAppointments_ByPatientId(int patientId)
        {
            try
            {
                return GetListData<APT_AppointmentListDTO>($"EXEC GetAppointments_ByPatientId @patientId={patientId}");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<APT_AppointmentListDTO> GetAppointments_ByDate(DateTime date)
        {
            try
            {
                return GetListData<APT_AppointmentListDTO>($"EXEC GetAppointments_ByDate @date='{date:yyyy-MM-dd}'");
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<APT_AppointmentListDTO> GetAppointments_ByDoctorId(int doctorId)
        {
            try
            {
                return dbModel.Set<APT_AppointmentListDTO>()
                    .FromSqlRaw("EXEC GetAppointments_ByDoctorId @doctorId={0}", doctorId)
                    .AsNoTracking()
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public APT_Appointment? GetAppointment(int appointmentId)
        {
            try
            {
                return FindEntity<APT_Appointment>(appointmentId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public APT_AppointmentDetailDTO? GetAppointmentDetail(int appointmentId)
        {
            try
            {
                var result = GetListData<APT_AppointmentDetailDTO>($"EXEC GetAppointmentDetail_ById @appointmentId={appointmentId}");
                return result.FirstOrDefault();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateAppointment(APT_Appointment entity)
        {
            try
            {
                AddUpdateEntity<APT_Appointment>(entity);
                return entity.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateAppointment(APT_Appointment entity)
        {
            try
            {
                var toBeArchived = FindEntity<APT_Appointment>(entity.Id);
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool UpdateAppointmentStatus(int appointmentId, int statusId, string updatedBy)
        {
            try
            {
                var entity = FindEntity<APT_Appointment>(appointmentId);
                if (entity == null) return false;
                entity.StatusLookupId = statusId;
                entity.RecordedBy = updatedBy;
                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion Appointment

        #region Scheduling & settings

        public APT_Settings GetSettings()
        {
            try
            {
                APT_Settings? settings = dbModel.APT_Settings.FirstOrDefault(s => s.Id == 1);
                if (settings == null)
                {
                    settings = new APT_Settings { Id = 1 };
                    dbModel.APT_Settings.Add(settings);
                    dbModel.SaveChanges();
                }
                return settings;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool SaveSettings(APT_Settings settings, string updatedBy)
        {
            try
            {
                APT_Settings? existing = dbModel.APT_Settings.FirstOrDefault(s => s.Id == 1);
                if (existing == null)
                {
                    existing = new APT_Settings { Id = 1 };
                    dbModel.APT_Settings.Add(existing);
                }

                existing.AppointmentFee = settings.AppointmentFee;
                existing.SlotMinutes = settings.SlotMinutes;
                existing.StartTime = settings.StartTime;
                existing.EndTime = settings.EndTime;
                existing.AllowDiscount = settings.AllowDiscount;
                existing.MaxDiscountPercent = settings.MaxDiscountPercent;
                existing.AllowWalkIn = settings.AllowWalkIn;
                existing.UpdatedBy = updatedBy;
                existing.UpdatedOn = DateTime.Now;

                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public APT_DoctorSchedule? GetDoctorSchedule(int doctorId)
        {
            try
            {
                return dbModel.APT_DoctorSchedules.AsNoTracking()
                    .FirstOrDefault(s => s.DoctorId == doctorId && s.IsActive);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool SaveDoctorSchedule(int doctorId, decimal? fee, int? slotMinutes, TimeSpan? startTime, TimeSpan? endTime, string weeklyOffDays, string updatedBy)
        {
            try
            {
                APT_DoctorSchedule? existing = dbModel.APT_DoctorSchedules.FirstOrDefault(s => s.DoctorId == doctorId);
                if (existing == null)
                {
                    existing = new APT_DoctorSchedule { DoctorId = doctorId, RecordedBy = updatedBy, RecordedOn = DateTime.Now };
                    dbModel.APT_DoctorSchedules.Add(existing);
                }

                existing.Fee = fee;
                existing.SlotMinutes = slotMinutes;
                existing.StartTime = startTime;
                existing.EndTime = endTime;
                existing.WeeklyOffDays = weeklyOffDays ?? string.Empty;
                existing.IsActive = true;
                existing.RecordedBy = updatedBy;

                // Keep Doctors.ConsultationFee in sync with the saved doctor fee
                if (fee.HasValue)
                {
                    Doctor? doc = dbModel.Doctors.FirstOrDefault(d => d.Id == doctorId);
                    if (doc != null) doc.ConsultationFee = fee.Value;
                }

                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<APT_DoctorScheduleDTO> GetDoctorSchedules()
        {
            try
            {
                APT_Settings settings = GetSettings();
                List<Doctor> doctors = dbModel.Doctors.AsNoTracking()
                    .Where(d => d.IsActive)
                    .OrderBy(d => d.FirstName).ThenBy(d => d.LastName)
                    .ToList();
                List<APT_DoctorSchedule> schedules = dbModel.APT_DoctorSchedules.AsNoTracking().Where(s => s.IsActive).ToList();
                DateTime today = DateTime.Today;
                List<APT_DoctorLeave> leaves = dbModel.APT_DoctorLeaves.AsNoTracking()
                    .Where(l => l.IsActive && l.LeaveDate >= today)
                    .OrderBy(l => l.LeaveDate)
                    .ToList();

                var list = new List<APT_DoctorScheduleDTO>();
                foreach (Doctor doc in doctors)
                {
                    APT_DoctorSchedule? sch = schedules.FirstOrDefault(s => s.DoctorId == doc.Id);
                    decimal fee = sch?.Fee ?? (doc.ConsultationFee > 0 ? doc.ConsultationFee : settings.AppointmentFee);
                    string doctorName = (doc.FirstName + " " + doc.LastName).Trim();

                    list.Add(new APT_DoctorScheduleDTO
                    {
                        DoctorId = doc.Id,
                        DoctorName = doctorName,
                        Specialization = doc.Specialization,
                        DoctorIsActive = doc.IsActive,
                        Fee = fee,
                        SlotMinutes = sch?.SlotMinutes is > 0 ? sch.SlotMinutes.Value : settings.SlotMinutes,
                        StartTime = (sch?.StartTime ?? settings.StartTime).ToString(@"hh\:mm"),
                        EndTime = (sch?.EndTime ?? settings.EndTime).ToString(@"hh\:mm"),
                        WeeklyOffDays = sch?.WeeklyOffDays ?? string.Empty,
                        HasCustomSchedule = sch != null,
                        Leaves = leaves.Where(l => l.DoctorId == doc.Id)
                            .Select(l => new APT_DoctorLeaveDTO
                            {
                                Id = l.Id,
                                DoctorId = l.DoctorId,
                                DoctorName = doctorName,
                                LeaveDate = l.LeaveDate,
                                Reason = l.Reason
                            }).ToList()
                    });
                }
                return list;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public IList<APT_DoctorLeaveDTO> GetDoctorLeaves(int doctorId)
        {
            try
            {
                DateTime today = DateTime.Today;
                return (from l in dbModel.APT_DoctorLeaves.AsNoTracking()
                        join d in dbModel.Doctors.AsNoTracking() on l.DoctorId equals d.Id
                        where l.IsActive && l.DoctorId == doctorId && l.LeaveDate >= today
                        orderby l.LeaveDate
                        select new APT_DoctorLeaveDTO
                        {
                            Id = l.Id,
                            DoctorId = l.DoctorId,
                            DoctorName = d.FirstName + " " + d.LastName,
                            LeaveDate = l.LeaveDate,
                            Reason = l.Reason
                        }).ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool AddDoctorLeave(int doctorId, DateTime leaveDate, string? reason, string updatedBy)
        {
            try
            {
                DateTime date = leaveDate.Date;
                APT_DoctorLeave? existing = dbModel.APT_DoctorLeaves.FirstOrDefault(l => l.DoctorId == doctorId && l.LeaveDate == date);
                if (existing != null)
                {
                    existing.IsActive = true;
                    existing.Reason = reason;
                    existing.RecordedBy = updatedBy;
                    existing.RecordedOn = DateTime.Now;
                }
                else
                {
                    dbModel.APT_DoctorLeaves.Add(new APT_DoctorLeave
                    {
                        DoctorId = doctorId,
                        LeaveDate = date,
                        Reason = reason,
                        IsActive = true,
                        RecordedBy = updatedBy,
                        RecordedOn = DateTime.Now
                    });
                }
                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool RemoveDoctorLeave(int leaveId)
        {
            try
            {
                APT_DoctorLeave? existing = dbModel.APT_DoctorLeaves.FirstOrDefault(l => l.Id == leaveId);
                if (existing == null) return false;
                existing.IsActive = false;
                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public decimal GetEffectiveFee(int doctorId)
        {
            try
            {
                APT_Settings settings = GetSettings();
                APT_DoctorSchedule? sch = GetDoctorSchedule(doctorId);
                if (sch?.Fee.HasValue == true) return sch.Fee.Value;

                Doctor? doc = dbModel.Doctors.AsNoTracking().FirstOrDefault(d => d.Id == doctorId);
                if (doc != null && doc.ConsultationFee > 0) return doc.ConsultationFee;

                return settings.AppointmentFee;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public APT_DaySlotsDTO GetDaySlots(int doctorId, DateTime date)
        {
            try
            {
                APT_Settings settings = GetSettings();
                Doctor? doc = dbModel.Doctors.AsNoTracking().FirstOrDefault(d => d.Id == doctorId);
                APT_DoctorSchedule? sch = GetDoctorSchedule(doctorId);

                int slotMinutes = sch?.SlotMinutes is > 0 ? sch.SlotMinutes.Value : settings.SlotMinutes;
                if (slotMinutes <= 0) slotMinutes = 15;
                TimeSpan start = sch?.StartTime ?? settings.StartTime;
                TimeSpan end = sch?.EndTime ?? settings.EndTime;

                var result = new APT_DaySlotsDTO
                {
                    DoctorId = doctorId,
                    DoctorName = doc == null ? string.Empty : (doc.FirstName + " " + doc.LastName).Trim(),
                    Date = date.Date,
                    Fee = GetEffectiveFee(doctorId),
                    SlotMinutes = slotMinutes,
                    StartTime = start.ToString(@"hh\:mm"),
                    EndTime = end.ToString(@"hh\:mm"),
                    AllowDiscount = settings.AllowDiscount,
                    MaxDiscountPercent = settings.MaxDiscountPercent,
                    AllowWalkIn = settings.AllowWalkIn
                };

                string? offReason = GetOffReason(sch, doctorId, date.Date);
                if (offReason != null)
                {
                    result.IsOffDay = true;
                    result.OffReason = offReason;
                    return result;
                }

                List<TimeSpan> booked = dbModel.APT_Appointments.AsNoTracking()
                    .Where(a => a.IsActive && !a.IsWalkIn && a.DoctorId == doctorId && a.AppointmentDate == date.Date)
                    .Select(a => a.AppointmentTime)
                    .ToList();
                var bookedSet = new HashSet<TimeSpan>(booked);

                DateTime now = DateTime.Now;
                bool isToday = date.Date == now.Date;
                bool isPastDate = date.Date < now.Date;

                for (TimeSpan t = start; t + TimeSpan.FromMinutes(slotMinutes) <= end; t = t + TimeSpan.FromMinutes(slotMinutes))
                {
                    string status = "available";
                    if (bookedSet.Contains(t)) status = "booked";
                    else if (isPastDate || (isToday && t <= now.TimeOfDay)) status = "past";

                    result.Slots.Add(new APT_SlotDTO
                    {
                        Time = t.ToString(@"hh\:mm"),
                        Label = DateTime.Today.Add(t).ToString("hh:mm tt"),
                        Status = status
                    });
                }
                return result;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool IsSlotTaken(int doctorId, DateTime date, TimeSpan time)
        {
            try
            {
                DateTime d = date.Date;
                return dbModel.APT_Appointments.AsNoTracking()
                    .Any(a => a.IsActive && !a.IsWalkIn && a.DoctorId == doctorId && a.AppointmentDate == d && a.AppointmentTime == time);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public string? ValidateBooking(int doctorId, DateTime date, TimeSpan? time, bool isWalkIn)
        {
            try
            {
                APT_Settings settings = GetSettings();
                DateTime day = date.Date;
                if (day < DateTime.Today) return "The appointment date cannot be in the past.";

                Doctor? doc = dbModel.Doctors.AsNoTracking().FirstOrDefault(d => d.Id == doctorId && d.IsActive);
                if (doc == null) return "Please select a valid doctor.";
                string doctorName = (doc.FirstName + " " + doc.LastName).Trim();

                APT_DoctorSchedule? sch = GetDoctorSchedule(doctorId);
                string? offReason = GetOffReason(sch, doctorId, day);
                if (offReason != null)
                    return $"Dr. {doctorName} is not available on {day:dd MMM yyyy} ({offReason}).";

                if (isWalkIn)
                {
                    if (!settings.AllowWalkIn) return "Walk-in (without slot) appointments are turned off in Appointment Settings.";
                    return null;
                }

                if (time == null) return "Please select an available time slot.";

                int slotMinutes = sch?.SlotMinutes is > 0 ? sch.SlotMinutes.Value : settings.SlotMinutes;
                if (slotMinutes <= 0) slotMinutes = 15;
                TimeSpan start = sch?.StartTime ?? settings.StartTime;
                TimeSpan end = sch?.EndTime ?? settings.EndTime;
                TimeSpan t = time.Value;

                if (t < start || t + TimeSpan.FromMinutes(slotMinutes) > end)
                    return "The selected time is outside the doctor's schedule.";
                if ((t - start).TotalMinutes % slotMinutes != 0)
                    return "The selected time is not a valid slot. Please pick a slot from the list.";
                if (day == DateTime.Today && t <= DateTime.Now.TimeOfDay)
                    return "This slot has already passed. Please choose a later slot.";
                if (IsSlotTaken(doctorId, day, t))
                    return "This slot is already booked. Please choose another slot.";

                return null;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        private string? GetOffReason(APT_DoctorSchedule? schedule, int doctorId, DateTime date)
        {
            if (schedule != null && !string.IsNullOrWhiteSpace(schedule.WeeklyOffDays))
            {
                foreach (string part in schedule.WeeklyOffDays.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    if (int.TryParse(part, out int dow) && dow == (int)date.DayOfWeek)
                        return "Weekly off day";
                }
            }

            DateTime day = date.Date;
            APT_DoctorLeave? leave = dbModel.APT_DoctorLeaves.AsNoTracking()
                .FirstOrDefault(l => l.IsActive && l.DoctorId == doctorId && l.LeaveDate == day);
            if (leave != null)
                return string.IsNullOrWhiteSpace(leave.Reason) ? "Doctor is on leave" : "On leave: " + leave.Reason;

            return null;
        }

        #endregion Scheduling & settings
    }
}
