using UnityEngine;

public sealed class LLAndroidJavaSingletone<T>
{
	private static AndroidJavaClass instance;

	private static AndroidJavaClass Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new AndroidJavaClass("com.lllibset." + typeof(T).Name + "." + typeof(T).Name);
			}
			return instance;
		}
	}

	public static void CallStatic(string methodName, params object[] args)
	{
		Instance.CallStatic(methodName, args);
	}

	public static ReturnType CallStatic<ReturnType>(string methodName, params object[] args)
	{
		return Instance.CallStatic<ReturnType>(methodName, args);
	}
}
