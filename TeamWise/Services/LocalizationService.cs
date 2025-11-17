using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Resources;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TeamWise.Services;

public partial class LocalizationService : ObservableObject
{
    private static LocalizationService? _instance;
    public static LocalizationService Instance => _instance ??= new LocalizationService();

    private readonly ResourceManager _resourceManager;
    private CultureInfo _currentCulture;

    private LocalizationService()
    {
        _resourceManager = new ResourceManager("TeamWise.Resources.Strings", typeof(LocalizationService).Assembly);
        _currentCulture = CultureInfo.CurrentCulture;
    }

    public string GetString(string key) => _resourceManager.GetString(key, _currentCulture) ?? $"[{key}]";

    public CultureInfo CurrentCulture
    {
        get => _currentCulture;
        set
        {
            if (SetProperty(ref _currentCulture, value))
            {
                // Notify that all properties have changed to refresh all bindings
                OnPropertyChanged(string.Empty);
            }
        }
    }

    public List<CultureInfo> AvailableCultures { get; } = new()
    {
        new CultureInfo("en-US"),
        new CultureInfo("ro-RO")
    };

    // Helper methods for common strings
    public string AppTitle => GetString(nameof(AppTitle));
    public string Dashboard => GetString(nameof(Dashboard));
    public string Orders => GetString(nameof(Orders));
    public string Team => GetString(nameof(Team));
    public string TeamManagement => GetString(nameof(TeamManagement));
    public string AddMember => GetString(nameof(AddMember));
    public string EditMember => GetString(nameof(EditMember));
    public string DeleteMember => GetString(nameof(DeleteMember));
    public string Save => GetString(nameof(Save));
    public string Cancel => GetString(nameof(Cancel));
    public string Name => GetString(nameof(Name));
    public string Email => GetString(nameof(Email));
    public string Role => GetString(nameof(Role));
    public string Active => GetString(nameof(Active));
    public string AddTeamMember => GetString(nameof(AddTeamMember));
    public string EditTeamMember => GetString(nameof(EditTeamMember));
    public string ActiveTeamMember => GetString(nameof(ActiveTeamMember));
    public string Language => GetString(nameof(Language));
    public string English => GetString(nameof(English));
    public string Romanian => GetString(nameof(Romanian));
    public string ChangeLanguage => GetString(nameof(ChangeLanguage));
    public string RoleManager => GetString(nameof(RoleManager));
    public string RoleManagerDescription => GetString(nameof(RoleManagerDescription));
    public string RoleMember => GetString(nameof(RoleMember));
    public string RoleMemberDescription => GetString(nameof(RoleMemberDescription));
    public string RoleAdmin => GetString(nameof(RoleAdmin));
    public string RoleAdminDescription => GetString(nameof(RoleAdminDescription));
    public string Settings => GetString(nameof(Settings));
    public string LanguageSettings => GetString(nameof(LanguageSettings));
    public string MoreSettingsComing => GetString(nameof(MoreSettingsComing));

    // Language switching methods
    public void SwitchToEnglish() => CurrentCulture = new CultureInfo("en-US");
    public void SwitchToRomanian() => CurrentCulture = new CultureInfo("ro-RO");

    // Order methods
    public string OrderTitle => GetString(nameof(OrderTitle));
    public string OrderDescription => GetString(nameof(OrderDescription));
    public string OrderAmount => GetString(nameof(OrderAmount));
    public string OrderDueDate => GetString(nameof(OrderDueDate));
    public string OrderStatus => GetString(nameof(OrderStatus));
    public string OrderAssignedTo => GetString(nameof(OrderAssignedTo));
    public string OrderCustomerName => GetString(nameof(OrderCustomerName));
    public string OrderCustomerEmail => GetString(nameof(OrderCustomerEmail));
    public string AddOrder => GetString(nameof(AddOrder));
    public string EditOrder => GetString(nameof(EditOrder));
    public string DeleteOrder => GetString(nameof(DeleteOrder));
    public string OrderManagement => GetString(nameof(OrderManagement));
    public string Unassigned => GetString(nameof(Unassigned));
    public string StatusPending => GetString(nameof(StatusPending));
    public string StatusInProgress => GetString(nameof(StatusInProgress));
    public string StatusCompleted => GetString(nameof(StatusCompleted));
    public string StatusCancelled => GetString(nameof(StatusCancelled));
    public string ProgressNewOrder => GetString(nameof(ProgressNewOrder));
    public string ProgressPreview => GetString(nameof(ProgressPreview));
    public string ProgressInPreparation => GetString(nameof(ProgressInPreparation));
    public string ProgressInProgress => GetString(nameof(ProgressInProgress));
    public string ProgressFinalized => GetString(nameof(ProgressFinalized));
    public string ProgressShipped => GetString(nameof(ProgressShipped));

    public string GetCultureDisplayName(CultureInfo culture)
    {
        return culture.Name switch
        {
            "en-US" => English,
            "ro-RO" => Romanian,
            _ => culture.NativeName
        };
    }
}