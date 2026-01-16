public class SubscriptionVerificationRequestValues
{
	public string appsFlyerId;

	public string idfa;

	public string priceValue;

	public string currency;

	public string countryCode;

	public string appId;

	public string bundleId;

	public string receiptData;

	public string osVersion;

	public string appVersion;

	public string productId;

	public string transactionId;

	public bool onStart;

	public override string ToString()
	{
		return string.Format(" AppsFlyerId: {0}\n idfa: {1}\n priceValue: {2}\n currency: {3}\n countryCode: {4}\n appId: {5}\n bundleId: {6}\n receiptData: {7}\n osVersion: {8}\n appVersion: {9}\n productId: {10}\n transactionId: {11}\n isOnStart: {12}", appsFlyerId, idfa, priceValue, currency, countryCode, appId, bundleId, receiptData, osVersion, appVersion, productId, transactionId, onStart.ToString());
	}
}
