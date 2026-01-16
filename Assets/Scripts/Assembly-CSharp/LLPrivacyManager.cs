using System;
using System.Reflection;
using System.Text;
using BestHTTP;
using BestHTTP.Authentication;
using UnityEngine;
using UnityEngine.Analytics;

public class LLPrivacyManager : SingletonMonoBehaviour<LLPrivacyManager>
{
	private class AcceptMessage
	{
		public string appId = string.Empty;

		public string idfa = string.Empty;

		public string idfv = string.Empty;

		public string osType = string.Empty;

		public bool targeting;
	}

	private class AcceptResponseMessage
	{
		public string appId = string.Empty;

		public string id = string.Empty;

		public string idfv = string.Empty;

		public string status = string.Empty;

		public bool targeting;
	}

	private class CheckUserStateResponseMessage
	{
		public bool targeting;

		public string userStatus = string.Empty;
	}

	private class AddIDFAMessage
	{
		public string appId = string.Empty;

		public string idfa = string.Empty;

		public string userId = string.Empty;
	}

	private class AddFirebaseIdMessage
	{
		public string firebaseId = string.Empty;

		public string userId = string.Empty;
	}

	private const string TERMS_OF_USE_POPUP_SHOW = "terms_of_use_popup_show";

	private const string TERMS_OF_USE_POPUP_ACCEPT = "terms_of_use_popup_accept";

	private const string TERMS_OF_USE_POPUP_DETAILS = "terms_of_use_popup_details";

	private const string CONSENT_POPUP_SHOW = "consent_popup_show";

	private const string CONSENT_POPUP_ACCEPT = "consent_popup_accept";

	private const string CONSENT_POPUP_DENY = "consent_popup_deny";

	private const string DELETED_DATA_POPUP_SHOW = "deleted_data_popup_show";

	private bool isFirebaseAnalyticsInitialized;

	private const string WAS_PRIVACY_POPUPS_SHOWN = "was_privacy_popups_shown";

	private const string SAVED_IDFA = "saved_idfa";

	private const string SAVED_FIREBASE_ID = "saved_firebase_id";

	private const string WAS_IDFA_SAVED_ON_SERVER = "was_idfa_saved_on_server";

	private const string WAS_PERSONAL_DATA_DELETED = "was_personal_data_deleted";

	private const string IS_LAST_POSITION_IN_EUROPE = "is_last_position_in_europe";

	private const string IS_USER_CONSENT_AVAILABLE = "is_user_consent_available";

	private const string USER_ID_GDPR = "user_id_gdpr";

	private const string FIRST_SYSTEM_POPUP_HEADER = "Important";

	private const string FIRST_SYSTEM_POPUP_MESSAGE = "By choosing ACCEPT, I agree with the Terms of Use and Privacy Policy.";

	private const string FIRST_SYSTEM_POPUP_FIRST_BUTTON_TEXT = "Terms of Use";

	private const string FIRST_SYSTEM_POPUP_SECOND_BUTTON_TEXT = "ACCEPT";

	private const string SECOND_SYSTEM_POPUP_HEADER = "Important";

	private const string SECOND_SYSTEM_POPUP_MESSAGE = "Tap ACCEPT to get better experience in the game and receive personalized ads. When you tap ACCEPT, you let our ad partners to reach you with personalized ads, delivering high quality content that is relevant to you, and process your data for this purpose. Such processing should help to ensure the quality of relevant titles and improve experience of users.  Check out our privacy policy to know who our ad partners are and what kind of data they process. You must be at least 16 years old to ACCEPT.";

	private const string SECOND_SYSTEM_POPUP_FIRST_BUTTON_TEXT = "Deny";

	private const string SECOND_SYSTEM_POPUP_SECOND_BUTTON_TEXT = "ACCEPT";

	private const string DELETED_DATA_SYSTEM_POPUP_HEADER = "Data removal";

	private const string DELETED_DATA_SYSTEM_POPUP_MESSAGE = "Your data is being deleted. Please reinstall the game to start from the very beginning.";

	private static readonly string[] CONSENT_API_CLASSES_NAMES = new string[11]
	{
		"LLAppsflyerManager", "LLFirebaseManager", "LLTenjinManager", "LLTapjoyManager", "LLFacebookManager", "LLAdmobManager", "LLTapdaqManager", "LLAppLovinManager", "LLIronSourceManager", "LLAppodealManager",
		"AppLovinManager"
	};

	private const string SET_USER_CONSENT_METHOD_NAME = "SetUserConsent";

	private const string FIREBASE_CLASS_NAME = "LLFirebaseManager";

	private const string FIREBASE_FETCH_INSTANCE_ID_METHOD_NAME = "FetchInstanceId";

	private const string FIREBASE_LOG_SIMPLE_EVENT_METHOD_NAME = "LogEvent";

	private const string FIREBASE_INITIALIZE_EVENT_NAME = "OnInitialize";

	private const string DEFAULT_HEADER_NAME = "Content-Type";

	private const string DEFAULT_HEADER_VALUE = "application/json";

	private const int SUCCESS_RESPONSE_CODE = 200;

	private const string PLATFORM_TYPE = "ANDROID";

	private Action<PrivacyPluginResponse> initCallback;

	private string idfa = string.Empty;

	private bool isNeedShowFirstSystemPopupOnGameFocus;

	private Type firebaseClassType;

	private MethodInfo firebaseLogEventMethodInfo;

	private Delegate firebaseInitializeHandler;

	private EventInfo firebaseInitializeEvent;

	private string firebaseId = string.Empty;

	private bool isAgreementSendScheduled;

	private bool isAddUserIDFASendScheduled;

	private bool isAddFirebaseIdSendScheduled;

	private int TermsOfUsePopupShowCount
	{
		get
		{
			return CustomPlayerPrefs.GetInt("terms_of_use_popup_show", 0);
		}
		set
		{
			CustomPlayerPrefs.SetInt("terms_of_use_popup_show", value);
		}
	}

	private int TermsOfUsePopupAcceptClickCount
	{
		get
		{
			return CustomPlayerPrefs.GetInt("terms_of_use_popup_accept", 0);
		}
		set
		{
			CustomPlayerPrefs.SetInt("terms_of_use_popup_accept", value);
		}
	}

	private int TermsOfUsePopupDetailsClickCount
	{
		get
		{
			return CustomPlayerPrefs.GetInt("terms_of_use_popup_details", 0);
		}
		set
		{
			CustomPlayerPrefs.SetInt("terms_of_use_popup_details", value);
		}
	}

	private int ConsentPopupShowCount
	{
		get
		{
			return CustomPlayerPrefs.GetInt("consent_popup_show", 0);
		}
		set
		{
			CustomPlayerPrefs.SetInt("consent_popup_show", value);
		}
	}

	private int ConsentPopupAcceptClickCount
	{
		get
		{
			return CustomPlayerPrefs.GetInt("consent_popup_accept", 0);
		}
		set
		{
			CustomPlayerPrefs.SetInt("consent_popup_accept", value);
		}
	}

	private int ConsentPopupDenyClickCount
	{
		get
		{
			return CustomPlayerPrefs.GetInt("consent_popup_deny", 0);
		}
		set
		{
			CustomPlayerPrefs.SetInt("consent_popup_deny", value);
		}
	}

	public bool IsPrivacyButtonAvailable
	{
		get
		{
			return WasPrivacyPopupsShown;
		}
	}

	private string Idfa
	{
		get
		{
			return idfa;
		}
		set
		{
			if (value != null)
			{
				idfa = value;
			}
		}
	}

	private Credentials DefaultCredentials
	{
		get
		{
			return new Credentials(AuthenticationTypes.Basic, LLPrivacySettings.AppId, LLPrivacySettings.SecretKey);
		}
	}

	private string UserId
	{
		get
		{
			return CustomPlayerPrefs.GetString("user_id_gdpr", string.Empty);
		}
		set
		{
			CustomPlayerPrefs.SetString("user_id_gdpr", value);
		}
	}

	private bool WasPersonalDataDeleted
	{
		get
		{
			return CustomPlayerPrefs.GetBool("was_personal_data_deleted", false);
		}
		set
		{
			CustomPlayerPrefs.SetBool("was_personal_data_deleted", value);
		}
	}

	private bool WasPrivacyPopupsShown
	{
		get
		{
			return CustomPlayerPrefs.GetBool("was_privacy_popups_shown", false);
		}
		set
		{
			CustomPlayerPrefs.SetBool("was_privacy_popups_shown", value);
		}
	}

	private bool IsUserConsentAvailable
	{
		get
		{
			return CustomPlayerPrefs.GetBool("is_user_consent_available", true);
		}
		set
		{
			CustomPlayerPrefs.SetBool("is_user_consent_available", value);
		}
	}

	private bool WasIdfaSavedOnServer
	{
		get
		{
			return CustomPlayerPrefs.GetBool("was_idfa_saved_on_server", false);
		}
		set
		{
			CustomPlayerPrefs.SetBool("was_idfa_saved_on_server", value);
		}
	}

	private bool IsLastPositionInEurope
	{
		get
		{
			return CustomPlayerPrefs.GetBool("is_last_position_in_europe", true);
		}
		set
		{
			CustomPlayerPrefs.SetBool("is_last_position_in_europe", value);
		}
	}

	private string SavedIdfa
	{
		get
		{
			return CustomPlayerPrefs.GetString("saved_idfa", string.Empty);
		}
		set
		{
			CustomPlayerPrefs.SetString("saved_idfa", value);
		}
	}

	private string SavedFirebaseId
	{
		get
		{
			return CustomPlayerPrefs.GetString("saved_firebase_id", string.Empty);
		}
		set
		{
			CustomPlayerPrefs.SetString("saved_firebase_id", value);
		}
	}

	public static event Action OnFirstGDPRPopupReadyToShow;

	public static event Action OnPersonalDataDeletingDetect;

	private void SendStartPopupsAnalytics()
	{
		if (firebaseClassType == null || isFirebaseAnalyticsInitialized)
		{
			SendAnalytics("terms_of_use_popup_show", TermsOfUsePopupShowCount);
			TermsOfUsePopupShowCount = 0;
			SendAnalytics("terms_of_use_popup_accept", TermsOfUsePopupAcceptClickCount);
			TermsOfUsePopupAcceptClickCount = 0;
			SendAnalytics("terms_of_use_popup_details", TermsOfUsePopupDetailsClickCount);
			TermsOfUsePopupDetailsClickCount = 0;
			SendAnalytics("consent_popup_show", ConsentPopupShowCount);
			ConsentPopupShowCount = 0;
			SendAnalytics("consent_popup_accept", ConsentPopupAcceptClickCount);
			ConsentPopupAcceptClickCount = 0;
			SendAnalytics("consent_popup_deny", ConsentPopupDenyClickCount);
			ConsentPopupDenyClickCount = 0;
		}
	}

	private void SendAnalytics(string eventName, int sendCount)
	{
		for (int i = 0; i < sendCount; i++)
		{
			if (firebaseLogEventMethodInfo != null && isFirebaseAnalyticsInitialized)
			{
				firebaseLogEventMethodInfo.Invoke(firebaseClassType, new object[1] { eventName });
			}
		}
	}

	private void SendDeletedDataPopupAnalytics()
	{
		SendAnalytics("deleted_data_popup_show", 1);
	}

	private void LLFirebaseManager_OnInitialize()
	{
		isFirebaseAnalyticsInitialized = true;
		SendStartPopupsAnalytics();
	}

	protected override void Awake()
	{
		base.Awake();
		LLInternetReachabilityManager.OnInternetReachabilityChanged += LLInternetReachabilityManager_OnInternetReachabilityChanged;
		LLFirebaseManager.OnInitialize += LLFirebaseManager_OnInitialize;
		firebaseClassType = Type.GetType("LLFirebaseManager");
		if (firebaseClassType != null)
		{
			firebaseLogEventMethodInfo = firebaseClassType.GetMethod("LogEvent", new Type[1] { typeof(string) });
		}
	}

	protected override void OnDestroy()
	{
		LLInternetReachabilityManager.OnInternetReachabilityChanged -= LLInternetReachabilityManager_OnInternetReachabilityChanged;
		LLFirebaseManager.OnInitialize -= LLFirebaseManager_OnInitialize;
		base.OnDestroy();
	}

	private void OnApplicationPause(bool isPaused)
	{
		if (isPaused)
		{
			return;
		}
		CheckIdfa();
		CheckUserStatus(delegate
		{
			if (WasPersonalDataDeleted)
			{
				TriggerDataDeletingActions();
			}
		}, false);
	}

	private void OnApplicationFocus(bool isFocused)
	{
		if (isFocused && isNeedShowFirstSystemPopupOnGameFocus)
		{
			isNeedShowFirstSystemPopupOnGameFocus = false;
			ShowFirstSystemPopup();
			FetchIdfa();
		}
	}

	public void Initialize(Action<PrivacyPluginResponse> callback)
	{
		initCallback = callback;
		FetchIdfa(CheckShowingPopup);
	}

	public void GetTermsAndPolicyURI(Action<bool, string> callback)
	{
		if (!string.IsNullOrEmpty(UserId))
		{
			string uriString = LLPrivacySettings.ServerUri + "/user/token/" + UserId;
			HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Get, delegate(HTTPRequest request, HTTPResponse response)
			{
				bool arg = false;
				string text = null;
				if (response != null && response.StatusCode == 200)
				{
					arg = true;
					text = string.Format("{0}?token={1}", LLPrivacySettings.TermsOfUseUri, response.DataAsText);
					if (LLPrivacySettings.IsDebugBuild)
					{
						text += "&dev=true";
					}
				}
				if (callback != null)
				{
					callback(arg, text);
				}
			});
			hTTPRequest.Credentials = DefaultCredentials;
			hTTPRequest.Timeout = TimeSpan.FromSeconds(2.0);
			hTTPRequest.Send();
		}
		else if (callback != null)
		{
			callback(true, LLPrivacySettings.TermsOfUseUri);
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void DisableUnityAnalyticsOnLoad()
	{
		Analytics.enabled = false;
	}

	private void FetchIdfa(Action fetchCallback = null)
	{
		Application.RequestAdvertisingIdentifierAsync(delegate(string newIdfa, bool trackingEnabled, string error)
		{
			if (trackingEnabled)
			{
				Idfa = newIdfa;
			}
			SingletonMonoBehaviour<Scheduler>.Instance.CallMethodWithDelay(this, delegate
			{
				CheckUserStatus(fetchCallback);
			}, 0f);
		});
	}

	private void CheckIdfa()
	{
		Application.RequestAdvertisingIdentifierAsync(delegate(string newIdfa, bool trackingEnabled, string error)
		{
			if (trackingEnabled)
			{
				Idfa = newIdfa;
				if (SavedIdfa != Idfa)
				{
					TriggerAddUserIDFASendActions();
				}
			}
		});
	}

	private void CheckUserStatus(Action callback = null, bool isResponseTimeLimited = true)
	{
		if (!string.IsNullOrEmpty(UserId))
		{
			if (isResponseTimeLimited)
			{
				SingletonMonoBehaviour<Scheduler>.Instance.CallMethodWithDelay(this, delegate
				{
					if (callback != null)
					{
						callback();
						callback = null;
					}
				}, 0.5f);
			}
			string uriString = LLPrivacySettings.ServerUri + "/user/" + UserId;
			HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Get, delegate(HTTPRequest request, HTTPResponse response)
			{
				if (response != null && response.StatusCode == 200)
				{
					CheckUserStateResponseMessage checkUserStateResponseMessage = JsonConvert.DeserializeObject<CheckUserStateResponseMessage>(response.DataAsText);
					if (!string.Equals(checkUserStateResponseMessage.userStatus, "ACTIVE"))
					{
						WasPersonalDataDeleted = true;
					}
					if (IsUserConsentAvailable != checkUserStateResponseMessage.targeting)
					{
						IsUserConsentAvailable = checkUserStateResponseMessage.targeting;
						SetUserConsent(IsUserConsentAvailable);
					}
				}
				if (callback != null)
				{
					callback();
					callback = null;
				}
			});
			hTTPRequest.Credentials = DefaultCredentials;
			hTTPRequest.AddHeader("Content-Type", "application/json");
			hTTPRequest.Send();
		}
		else if (callback != null)
		{
			callback();
			callback = null;
		}
	}

	private void CheckShowingPopup()
	{
		if (WasPersonalDataDeleted)
		{
			TriggerDataDeletingActions();
			return;
		}
		if (!WasPrivacyPopupsShown)
		{
			if (Application.internetReachability == NetworkReachability.NotReachable)
			{
				if (IsLastPositionInEurope)
				{
					ShowFirstSystemPopup();
				}
				else
				{
					TriggerInitCallback(PrivacyPluginResponse.AppInitializationAvailable, true);
				}
			}
			else
			{
				LLEeaLocationManager.RequestIsEeaLocation(ProcessEeaCallback);
			}
			return;
		}
		TriggerInitCallback(PrivacyPluginResponse.AppInitializationAvailable, IsUserConsentAvailable);
		if (!WasIdfaSavedOnServer)
		{
			if (Application.internetReachability != NetworkReachability.NotReachable)
			{
				TriggerAgreementSendActions();
			}
		}
		else
		{
			CheckIdfa();
		}
	}

	private void ShowFirstSystemPopup()
	{
		if (LLPrivacyManager.OnFirstGDPRPopupReadyToShow != null)
		{
			LLPrivacyManager.OnFirstGDPRPopupReadyToShow();
		}
		float delay = Mathf.Max(LLPrivacySettings.AdditionalDelayBeforeFirstGDPRPopup, 0.1f);
		SingletonMonoBehaviour<Scheduler>.Instance.CallMethodWithDelay(this, delegate
		{
			TermsOfUsePopupShowCount++;
			LLAndroidButtonOnPopup[] buttons = new LLAndroidButtonOnPopup[2]
			{
				new LLAndroidButtonOnPopup
				{
					label = "Terms of Use",
					clickCallback = FirstPopupFirstButtonClick,
					index = LLAndroidButtonOnPopup.ButtonIndex.Neutral
				},
				new LLAndroidButtonOnPopup
				{
					label = "ACCEPT",
					clickCallback = FirstPopupSecondButtonClick,
					index = LLAndroidButtonOnPopup.ButtonIndex.Positive
				}
			};
			LLActivity.ShowPopup("Important", "By choosing ACCEPT, I agree with the Terms of Use and Privacy Policy.", false, buttons);
		}, delay);
	}

	private void ShowSecondSystemPopup()
	{
		ConsentPopupShowCount++;
		LLAndroidButtonOnPopup[] buttons = new LLAndroidButtonOnPopup[2]
		{
			new LLAndroidButtonOnPopup
			{
				label = "Deny",
				clickCallback = SecondPopupFirstButtonClick,
				index = LLAndroidButtonOnPopup.ButtonIndex.Neutral
			},
			new LLAndroidButtonOnPopup
			{
				label = "ACCEPT",
				clickCallback = SecondPopupSecondButtonClick,
				index = LLAndroidButtonOnPopup.ButtonIndex.Positive
			}
		};
		LLActivity.ShowPopup("Important", "Tap ACCEPT to get better experience in the game and receive personalized ads. When you tap ACCEPT, you let our ad partners to reach you with personalized ads, delivering high quality content that is relevant to you, and process your data for this purpose. Such processing should help to ensure the quality of relevant titles and improve experience of users.  Check out our privacy policy to know who our ad partners are and what kind of data they process. You must be at least 16 years old to ACCEPT.", false, buttons);
	}

	private void ShowDataDeletedSystemPopup()
	{
		SendDeletedDataPopupAnalytics();
		LLActivity.ShowPopup("Data removal", "Your data is being deleted. Please reinstall the game to start from the very beginning.", false, null);
	}

	private void SendAgreementMessage()
	{
		string uriString = LLPrivacySettings.ServerUri + "/user";
		HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Post, delegate(HTTPRequest request, HTTPResponse response)
		{
			if (response != null && response.StatusCode == 200)
			{
				SavedIdfa = Idfa;
				WasIdfaSavedOnServer = true;
				AcceptResponseMessage acceptResponseMessage = JsonConvert.DeserializeObject<AcceptResponseMessage>(response.DataAsText);
				UserId = acceptResponseMessage.id;
				isAgreementSendScheduled = false;
			}
			else
			{
				SingletonMonoBehaviour<Scheduler>.Instance.CallMethodWithDelay(this, delegate
				{
					SendAgreementMessage();
				}, LLPrivacySettings.SecondsForSendDataOnServer);
			}
		});
		hTTPRequest.Credentials = DefaultCredentials;
		hTTPRequest.AddHeader("Content-Type", "application/json");
		AcceptMessage acceptMessage = new AcceptMessage();
		acceptMessage.appId = LLPrivacySettings.AppId;
		acceptMessage.idfv = SystemInfo.deviceUniqueIdentifier;
		acceptMessage.idfa = Idfa;
		acceptMessage.osType = "ANDROID";
		acceptMessage.targeting = IsUserConsentAvailable;
		hTTPRequest.RawData = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(acceptMessage));
		hTTPRequest.Send();
	}

	private void SendAddUserIdfaMessage()
	{
		if (!string.IsNullOrEmpty(Idfa) && !string.IsNullOrEmpty(UserId))
		{
			string uriString = LLPrivacySettings.ServerUri + "/user/idfa";
			HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Post, delegate(HTTPRequest request, HTTPResponse response)
			{
				if (response != null && response.StatusCode == 200)
				{
					SavedIdfa = Idfa;
					isAddUserIDFASendScheduled = false;
				}
				else
				{
					SingletonMonoBehaviour<Scheduler>.Instance.CallMethodWithDelay(this, delegate
					{
						SendAddUserIdfaMessage();
					}, LLPrivacySettings.SecondsForSendDataOnServer);
				}
			});
			hTTPRequest.Credentials = DefaultCredentials;
			hTTPRequest.AddHeader("Content-Type", "application/json");
			AddIDFAMessage addIDFAMessage = new AddIDFAMessage();
			addIDFAMessage.appId = LLPrivacySettings.AppId;
			addIDFAMessage.idfa = Idfa;
			addIDFAMessage.userId = UserId;
			hTTPRequest.RawData = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(addIDFAMessage));
			hTTPRequest.Send();
		}
		else
		{
			isAddUserIDFASendScheduled = false;
		}
	}

	private void SendAddUserFirebaseIdMessage()
	{
		if (!string.IsNullOrEmpty(firebaseId) && !string.IsNullOrEmpty(UserId))
		{
			string uriString = LLPrivacySettings.ServerUri + "/user/firebase";
			HTTPRequest hTTPRequest = new HTTPRequest(new Uri(uriString), HTTPMethods.Post, delegate(HTTPRequest request, HTTPResponse response)
			{
				if (response != null && response.StatusCode == 200)
				{
					SavedFirebaseId = firebaseId;
					isAddFirebaseIdSendScheduled = false;
				}
				else
				{
					SingletonMonoBehaviour<Scheduler>.Instance.CallMethodWithDelay(this, delegate
					{
						SendAddUserFirebaseIdMessage();
					}, LLPrivacySettings.SecondsForSendDataOnServer);
				}
			});
			hTTPRequest.Credentials = DefaultCredentials;
			hTTPRequest.AddHeader("Content-Type", "application/json");
			AddFirebaseIdMessage addFirebaseIdMessage = new AddFirebaseIdMessage();
			addFirebaseIdMessage.firebaseId = firebaseId;
			addFirebaseIdMessage.userId = UserId;
			hTTPRequest.RawData = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(addFirebaseIdMessage));
			hTTPRequest.Send();
		}
		else
		{
			isAddFirebaseIdSendScheduled = false;
		}
	}

	private void SetUserConsent(bool isConsentAvailable)
	{
		object[] parameters = new object[1] { isConsentAvailable };
		string[] cONSENT_API_CLASSES_NAMES = CONSENT_API_CLASSES_NAMES;
		foreach (string typeName in cONSENT_API_CLASSES_NAMES)
		{
			Type type = Type.GetType(typeName);
			if (type != null)
			{
				MethodInfo method = type.GetMethod("SetUserConsent");
				if (method != null)
				{
					method.Invoke(type, parameters);
				}
			}
		}
	}

	private void FetchFirebaseId()
	{
		if (!(firebaseClassType != null))
		{
			return;
		}
		Action<string> action = delegate(string result)
		{
			if (!string.IsNullOrEmpty(result) && SavedFirebaseId != result)
			{
				firebaseId = result;
				TriggerAddFirebaseIdSendActions();
			}
		};
		object[] parameters = new object[1] { action };
		MethodInfo method = firebaseClassType.GetMethod("FetchInstanceId");
		if (method != null)
		{
			method.Invoke(firebaseClassType, parameters);
		}
	}

	private void ProcessEeaCallback(bool isEEALocation)
	{
		IsLastPositionInEurope = isEEALocation;
		if (isEEALocation)
		{
			ShowFirstSystemPopup();
		}
		else
		{
			TriggerInitCallback(PrivacyPluginResponse.AppInitializationAvailable, true);
		}
	}

	private void TriggerInitCallback(PrivacyPluginResponse responseType, bool isConsentAvailable)
	{
		SetUserConsent(isConsentAvailable);
		Analytics.enabled = true;
		FetchFirebaseId();
		SendStartPopupsAnalytics();
		if (initCallback != null)
		{
			initCallback(responseType);
		}
	}

	private void TriggerDataDeletingActions()
	{
		ClearPlayerPrefs();
		ShowDataDeletedSystemPopup();
		if (LLPrivacyManager.OnPersonalDataDeletingDetect != null)
		{
			LLPrivacyManager.OnPersonalDataDeletingDetect();
		}
	}

	private void TriggerAgreementSendActions()
	{
		if (!isAgreementSendScheduled)
		{
			isAgreementSendScheduled = true;
			SendAgreementMessage();
		}
	}

	private void TriggerAddUserIDFASendActions()
	{
		if (!isAddUserIDFASendScheduled)
		{
			isAddUserIDFASendScheduled = true;
			SendAddUserIdfaMessage();
		}
	}

	private void TriggerAddFirebaseIdSendActions()
	{
		if (!isAddFirebaseIdSendScheduled)
		{
			isAddFirebaseIdSendScheduled = true;
			SendAddUserFirebaseIdMessage();
		}
	}

	private void ClearPlayerPrefs()
	{
		string userId = UserId;
		string savedIdfa = SavedIdfa;
		string savedFirebaseId = SavedFirebaseId;
		bool wasPersonalDataDeleted = WasPersonalDataDeleted;
		bool wasPrivacyPopupsShown = WasPrivacyPopupsShown;
		bool isUserConsentAvailable = IsUserConsentAvailable;
		bool wasIdfaSavedOnServer = WasIdfaSavedOnServer;
		bool isLastPositionInEurope = IsLastPositionInEurope;
		CustomPlayerPrefs.DeleteAll();
		UserId = userId;
		SavedIdfa = savedIdfa;
		SavedFirebaseId = savedFirebaseId;
		WasPersonalDataDeleted = wasPersonalDataDeleted;
		WasPrivacyPopupsShown = wasPrivacyPopupsShown;
		IsUserConsentAvailable = isUserConsentAvailable;
		WasIdfaSavedOnServer = wasIdfaSavedOnServer;
		IsLastPositionInEurope = isLastPositionInEurope;
	}

	private void ClickedSecondPopupButton(bool isAcceptButton)
	{
		WasPrivacyPopupsShown = true;
		IsUserConsentAvailable = isAcceptButton;
		if (Application.internetReachability != NetworkReachability.NotReachable)
		{
			TriggerAgreementSendActions();
		}
		TriggerInitCallback(PrivacyPluginResponse.AppInitializationAvailable, IsUserConsentAvailable);
	}

	private void FirstPopupFirstButtonClick()
	{
		TermsOfUsePopupDetailsClickCount++;
		Application.OpenURL(LLPrivacySettings.TermsOfUseUri);
		isNeedShowFirstSystemPopupOnGameFocus = true;
	}

	private void FirstPopupSecondButtonClick()
	{
		TermsOfUsePopupAcceptClickCount++;
		ShowSecondSystemPopup();
	}

	private void SecondPopupFirstButtonClick()
	{
		ConsentPopupDenyClickCount++;
		ClickedSecondPopupButton(false);
	}

	private void SecondPopupSecondButtonClick()
	{
		ConsentPopupAcceptClickCount++;
		ClickedSecondPopupButton(true);
	}

	private void LLInternetReachabilityManager_OnInternetReachabilityChanged(NetworkReachability reachability)
	{
		if (WasPrivacyPopupsShown && !WasIdfaSavedOnServer && reachability != NetworkReachability.NotReachable)
		{
			TriggerAgreementSendActions();
		}
	}
}
