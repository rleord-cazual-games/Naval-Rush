using System;

public class LLAndroidCallback
{
	private Delegate proxyCallback;

	private float time;

	public Delegate ProxyCallback
	{
		get
		{
			return proxyCallback;
		}
	}

	public void Setup(Delegate callback, float t)
	{
		proxyCallback = callback;
		time = t;
	}

	public void DynamicInvoke(params object[] args)
	{
		if ((object)ProxyCallback == null)
		{
			return;
		}
		if (time >= 0f)
		{
			SingletonMonoBehaviour<Scheduler>.Instance.CallMethodWithDelay(LLAndroidJavaCallback.AndroidJavaProxyCallback.dummyObject, delegate
			{
				ProxyCallback.DynamicInvoke(args);
			}, time, true);
		}
		else
		{
			ProxyCallback.DynamicInvoke(args);
		}
	}
}
