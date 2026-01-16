using System;
using UnityEngine;

public static class LLAndroidJavaCallback
{
	public sealed class AndroidJavaProxyCallback : AndroidJavaProxy
	{
		private static string LLLIBSET_INTERFACE_CALLBACK = "com.lllibset.LLActivity.ILLLibSetCallback";

		public static GameObject dummyObject;

		private LLAndroidCallback proxyCallback;

		public AndroidJavaProxyCallback(Delegate callback, float time)
			: base(LLLIBSET_INTERFACE_CALLBACK)
		{
			if (dummyObject == null)
			{
				dummyObject = new GameObject("AndroidCallbacksDummy");
			}
			proxyCallback = new LLAndroidCallback();
			proxyCallback.Setup(callback, time);
		}

		public void OnCallback()
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke();
			}
		}

		public void OnCallback(string message)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(message);
			}
		}

		public void OnCallback(string messageString, bool messageBool)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(messageString, messageBool);
			}
		}

		public void OnCallback(string messageString, int messageInt)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(messageString, messageInt);
			}
		}

		public void OnCallback(string messageString1, string messageString2)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(messageString1, messageString2);
			}
		}

		public void OnCallback(string messageString1, string messageString2, bool messageBool1, bool messageBool2)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(messageString1, messageString2, messageBool1, messageBool2);
			}
		}

		public void OnCallback(bool messageBool)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(messageBool);
			}
		}

		public void OnCallback(int messageInt)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(messageInt);
			}
		}

		public void OnCallback(string messageString1, string messageString2, string messageString3, int messageInt)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(messageString1, messageString2, messageString3, messageInt);
			}
		}

		public void OnCallback(string messageString1, string messageString2, int messageInt)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(messageString1, messageString2, messageInt);
			}
		}

		public void OnCallback(string messageString1, string messageString2, int messageInt1, int messageInt2)
		{
			if (proxyCallback != null)
			{
				proxyCallback.DynamicInvoke(messageString1, messageString2, messageInt1, messageInt2);
			}
		}
	}

	public static AndroidJavaProxy ProxyCallback(Action callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<string> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<string, bool> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<string, int> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<string, string> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<string, string, bool, bool> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<bool> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<int> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<string, string, string, int> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<string, string, int> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<string, string, int, int> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}

	public static AndroidJavaProxy ProxyCallback(Action<int, bool> callback, float time = -1f)
	{
		return new AndroidJavaProxyCallback(callback, time);
	}
}
