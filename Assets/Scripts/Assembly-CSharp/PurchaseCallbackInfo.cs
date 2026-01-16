public struct PurchaseCallbackInfo
{
	public string productID;

	public string rewardID;

	public string transactionID;

	public LLTransactionState transactionState;

	public LLPurchaseValidationState validationState;

	public LLPurchaseDataAndroid dataAndroid;

	public PurchaseCallbackInfo(string productID, string rewardID, string transactionID, LLTransactionState transactionState, LLPurchaseValidationState validationState, LLPurchaseDataAndroid dataAndroid)
	{
		this.productID = productID;
		this.rewardID = rewardID;
		this.transactionID = transactionID;
		this.transactionState = transactionState;
		this.validationState = validationState;
		this.dataAndroid = dataAndroid;
	}
}
