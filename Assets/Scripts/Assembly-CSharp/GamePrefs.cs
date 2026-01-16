using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct GamePrefs
{
	public const string LAST_ACTIVE_SUBSCRIPTION = "last_active_subscription";

	public const string SUBSCRIPTION_WAS_ACTIVATED = "subscription_was_activated";

	public const string SUBSCRIPTION_REWARD_DATE = "subscription_reward_date";

	public const string IS_LAST_SUBSCRIPTION_ACTIVE = "is_last_subscription_active";
}
