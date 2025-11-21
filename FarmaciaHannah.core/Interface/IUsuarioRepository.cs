using FarmaciaHanna.Core.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FarmaciaHanna.Core.Interfaces.Repositories
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        // Authentication and authorization
        Task<Usuario> GetByUsernameAsync(string username);
        Task<Usuario> GetByUsernameWithDetailsAsync(string username);
        Task<bool> VerifyPasswordAsync(string username, string password);
        Task<bool> ChangePasswordAsync(Guid usuarioId, string newPassword);

        // User management
        Task<Usuario> CreateUserAsync(Usuario usuario, string password);
        Task<bool> AssignRoleAsync(Guid usuarioId, Guid rolId);
        Task<bool> RemoveRoleAsync(Guid usuarioId);
        Task<bool> AssignToEmployeeAsync(Guid usuarioId, Guid empleadoId);

        // User status and access
        Task<bool> ActivateUserAsync(Guid usuarioId);
        Task<bool> DeactivateUserAsync(Guid usuarioId, string motivo);
        Task<bool> UpdateLastAccessAsync(Guid usuarioId);
        Task<bool> IsUserActiveAsync(string username);

        // Search and filtering
        Task<IEnumerable<Usuario>> SearchByUsernameAsync(string username);
        Task<IEnumerable<Usuario>> GetUsersByRoleAsync(Guid rolId);
        Task<IEnumerable<Usuario>> GetActiveUsersAsync();
        Task<IEnumerable<Usuario>> GetInactiveUsersAsync();

        // User analytics
        Task<int> GetTotalUsersAsync();
        Task<int> GetActiveUsersCountAsync();
        Task<int> GetUsersRegisteredThisMonthAsync();
        Task<(int Activos, int Inactivos)> GetUsersStatusStatsAsync();

        // Security and permissions
        Task<bool> ResetPasswordAsync(Guid usuarioId);
        Task<bool> LockUserAsync(Guid usuarioId);
        Task<bool> UnlockUserAsync(Guid usuarioId);
        Task<bool> IsUserLockedAsync(Guid usuarioId);

        // Employee association
        Task<Usuario> GetUserByEmployeeIdAsync(Guid empleadoId);
        Task<bool> HasAssociatedEmployeeAsync(Guid usuarioId);

        // Audit and logs
        Task<IEnumerable<Usuario>> GetUsersWithLastAccessBeforeAsync(DateTime date);
        Task<bool> CleanInactiveUsersAsync(int daysInactive);

        // Validation
        Task<bool> UsernameExistsAsync(string username);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> CanUserLoginAsync(string username);
    }
}