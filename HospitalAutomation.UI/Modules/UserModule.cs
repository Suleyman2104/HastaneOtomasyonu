using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Dialogs;

namespace HospitalAutomation.UI.Modules;

/// <summary>Personelin giriş hesapları. Yalnızca yönetici görür.</summary>
public sealed class UserModule : CrudModule<IUserService, User, UserInput>
{
    public UserModule(ServiceRunner services) : base(services)
    {
        Grid.AddPersonColumn("Ad soyad", user => user.FullName, user => Avatars.For(user.Role), 220);
        Grid.AddColumn("Kullanıcı adı", user => user.Username, 140);
        Grid.AddBadgeColumn("Rol", user => user.Role.GetDisplayName(), user => Badge.For(user.Role), 120);
        Grid.AddColumn("Bağlı doktor", user => user.Doctor?.DisplayName, 220);
        Grid.AddColumn("Son giriş", user => user.LastLoginAt, 130, "dd.MM.yyyy HH:mm");
        AddStatusColumn();
    }

    public override string Title => "Kullanıcılar";

    public override ModuleTheme Theme => ModuleTheme.Users;

    public override Permission? RequiredPermission => Permission.ManageUsers;

    protected override string Description =>
        $"{ActiveCount} aktif hesap: " +
        $"{Count(UserRole.Administrator)} yönetici, {Count(UserRole.Receptionist)} danışma, {Count(UserRole.Doctor)} doktor";

    protected override CrudDialog<IUserService, User, UserInput> CreateDialog(User? entity) =>
        new UserDialog(Services, entity);

    private int Count(UserRole role) => Grid.Rows.Count(user => user.IsActive && user.Role == role);
}
