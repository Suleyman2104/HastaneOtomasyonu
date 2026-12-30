using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Dialogs;

namespace HospitalAutomation.UI.Modules;

/// <summary>Personelin giriş hesapları ve onay bekleyen üyelikler. Yalnızca yönetici görür.</summary>
public sealed class UserModule : CrudModule<IUserService, User, UserInput>
{
    public UserModule(ServiceRunner services) : base(services)
    {
        Grid.AddPersonColumn("Ad soyad", user => user.FullName, user => Avatars.For(user.Role), 220);
        Grid.AddColumn("Kullanıcı adı", user => user.Username, 140);
        Grid.AddBadgeColumn("Rol", user => user.Role.GetDisplayName(), user => Badge.For(user.Role), 120);
        Grid.AddColumn("Bağlı doktor", user => user.Doctor?.DisplayName, 220);
        Grid.AddColumn("Son giriş", user => user.LastLoginAt, 130, "dd.MM.yyyy HH:mm");
        Grid.AddBadgeColumn("Kayıt", GetStatusText, Badge.For, 130);

        AddActions("Üyelik",
            new ModuleAction("Onayla", Icons.Approve, ApproveAsync)
            {
                CanExecute = () => SelectedRow is { } user && IsPending(user)
            });
    }

    public override string Title => "Kullanıcılar";

    public override ModuleTheme Theme => ModuleTheme.Users;

    public override Permission? RequiredPermission => Permission.ManageUsers;

    protected override string Description =>
        $"{Count(UserRole.Administrator)} yönetici, {Count(UserRole.Receptionist)} danışma, {Count(UserRole.Doctor)} doktor hesabı" +
        (PendingCount > 0 ? $"  •  {PendingCount} üyelik onayınızı bekliyor" : string.Empty);

    private int PendingCount => Grid.Rows.Count(IsPending);

    protected override CrudDialog<IUserService, User, UserInput> CreateDialog(User? entity) =>
        new UserDialog(Services, entity);

    private static bool IsPending(User user) => user is { IsActive: true, IsApproved: false };

    private static string GetStatusText(User user) =>
        !user.IsActive ? "Pasif" : user.IsApproved ? "Aktif" : "Onay bekliyor";

    private int Count(UserRole role) =>
        Grid.Rows.Count(user => user is { IsActive: true, IsApproved: true } && user.Role == role);

    private async Task ApproveAsync()
    {
        if (SelectedRow is { } user)
        {
            await CompleteAsync(
                await Services.RunAsync((IUserService service) => service.ApproveAsync(user.Id)), user.Id);
        }
    }
}
