using AmongUs.GameOptions;

namespace TOHI.Roles.Vanilla;

internal class DetectiveTOHI : RoleBase
{
    //===========================SETUP================================\\
    public override CustomRoles Role => CustomRoles.DetectiveTOHI;
    private const int Id = 32200;
    public override CustomRoles ThisRoleBase => CustomRoles.Detective;
    public override Custom_RoleType ThisRoleType => Custom_RoleType.CrewmateVanilla;
    //==================================================================\\

    private static OptionItem DetectiveSuspectLimit;

    public override void SetupCustomOption()
    {
        Options.SetupRoleOptions(Id, TabGroup.CrewmateRoles, CustomRoles.DetectiveTOHI);
        DetectiveSuspectLimit = IntegerOptionItem.Create(Id + 2, GeneralOption.DetectiveBase_DetectiveSuspectLimit, new(2, 4, 1), 2, TabGroup.CrewmateRoles, false)
            .SetParent(Options.CustomRoleSpawnChances[CustomRoles.DetectiveTOHI])
            .SetValueFormat(OptionFormat.Players);
    }

    public override void ApplyGameOptions(IGameOptions opt, byte playerId)
    {
        AURoleOptions.DetectiveSuspectLimit = DetectiveSuspectLimit.GetInt();
    }
}
