using System;
using UnityEngine;

public class LLInternetReachabilityManager : SingletonMonoBehaviour<LLInternetReachabilityManager>
{
	[SerializeField]
	private float secondsForCheckReachability = 3f;

	private NetworkReachability internetReachability;

	private float currentReachablilityCheckDuration;

	private NetworkReachability InternetReachability
	{
		set
		{
			if (internetReachability != value)
			{
				internetReachability = value;
				if (LLInternetReachabilityManager.OnInternetReachabilityChanged != null)
				{
					LLInternetReachabilityManager.OnInternetReachabilityChanged(internetReachability);
				}
			}
		}
	}

	public static event Action<NetworkReachability> OnInternetReachabilityChanged;

	protected override void Awake()
	{
		base.Awake();
		internetReachability = Application.internetReachability;
		if (LLInternetReachabilityManager.OnInternetReachabilityChanged != null)
		{
			LLInternetReachabilityManager.OnInternetReachabilityChanged(internetReachability);
		}
	}

	private void Update()
	{
		currentReachablilityCheckDuration += Time.unscaledDeltaTime;
		if (currentReachablilityCheckDuration >= secondsForCheckReachability)
		{
			currentReachablilityCheckDuration = 0f;
			InternetReachability = Application.internetReachability;
		}
	}
}
