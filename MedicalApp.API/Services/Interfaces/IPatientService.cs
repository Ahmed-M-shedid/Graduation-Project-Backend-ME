using MedicalApp.API.DTOs.Patient;
using MedicalApp.API.Helpers;

namespace MedicalApp.API.Services.Interfaces
{
    public interface IPatientService
    {
        Task<ApiResponse<PatientProfileDto>> GetProfileAsync(int userId);
        Task<ApiResponse<PatientProfileDto>> UpdateProfileAsync(int userId, UpdatePatientProfileDto dto);
        Task<ApiResponse<bool>> ToggleFavoriteDoctorAsync(int userId, int doctorId);
        Task<ApiResponse<List<PatientProfileDto>>> SearchPatientsAsync(string query);
    }
}
