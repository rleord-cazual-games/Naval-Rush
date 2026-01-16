public sealed class LLPromoFetchManager
{
	public const string PLACEMENT_PERIODICAL_SHOW = "periodical_show";

	public const string PLACEMENT_ELEMENT_OPEN = "element_open";

	private const string METHOD_INIT = "LLPromoFetcherInit";

	private const string METHOD_LINKS_REQUEST = "LLPromoFetcherLinksRequest";

	private const string METHOD_ACTIVE_UNIT = "LLPromoFetcherActiveUnit";

	private const string METHOD_VISIT_ACTIVE_UNIT = "LLPromoFetcherVisitActiveUnit";

	private static bool isInitialized;

	public static void Initialize()
	{
		if (!isInitialized)
		{
			LLAndroidJavaSingletone<LLPromoFetchManager>.CallStatic("LLPromoFetcherLinksRequest", LLPromoFetchSettings.ServerUri, LLPromoFetchSettings.AuthorizationToken);
			isInitialized = true;
		}
	}

	public static LLPromoFetcherUnit PromoFetcherActiveUnit(string placement = "periodical_show")
	{
		LLPromoFetcherUnit lLPromoFetcherUnit = default(LLPromoFetcherUnit);
		string json = LLAndroidJavaSingletone<LLPromoFetchManager>.CallStatic<string>("LLPromoFetcherActiveUnit", new object[1] { placement });
		return CollectPromoUnitFromAndroid(json);
	}

	public static void VisitActiveUnit(LLPromoVisitType visitType, string placement = "periodical_show")
	{
		LLAndroidJavaSingletone<LLPromoFetchManager>.CallStatic("LLPromoFetcherVisitActiveUnit", (int)visitType, placement);
	}

	private static LLPromoFetcherUnit CollectPromoUnitFromAndroid(string json)
	{
		LLPromoFetcherUnit result = default(LLPromoFetcherUnit);
		if (!string.IsNullOrEmpty(json))
		{
			return JsonConvert.DeserializeObject<LLPromoFetcherUnit>(json);
		}
		return result;
	}
}
