using System;
using UnityEngine;

public sealed class CustomPlayerPrefs
{
	public static readonly string DEFAULT_STRING = string.Empty;

	public static readonly DateTime DEFAULT_DATE_TIME = DateTime.MinValue;

	private const int DEFAULT_INT_VALUE = 0;

	private const int BOOL_TRUE_INT_VALUE = 1;

	private const int BOOL_FALSE_INT_VALUE = 0;

	private const float DEFAULT_FLOAT_VALUE = 0f;

	public static void SetBool(string key, bool value, bool isSaveImmediately = false)
	{
		int value2 = (value ? 1 : 0);
		SetInt(key, value2, isSaveImmediately);
	}

	public static void SetFloat(string key, float value, bool isSaveImmediately = false)
	{
		PlayerPrefs.SetFloat(key, value);
		if (isSaveImmediately)
		{
			Save();
		}
	}

	public static void SetInt(string key, int value, bool isSaveImmediately = false)
	{
		PlayerPrefs.SetInt(key, value);
		if (isSaveImmediately)
		{
			Save();
		}
	}

	public static void SetDateTime(string key, DateTime value, bool isSaveImmediately = false)
	{
		PlayerPrefs.SetString(key, value.ToBinary().ToString());
		if (isSaveImmediately)
		{
			Save();
		}
	}

	public static void SetString(string key, string value, bool isSaveImmediately = false)
	{
		PlayerPrefs.SetString(key, value);
		if (isSaveImmediately)
		{
			Save();
		}
	}

	public static void SetEnumValue<T>(string key, T value, bool isSaveImmediately = false) where T : struct, IConvertible
	{
		SetString(key, value.ToString(), isSaveImmediately);
	}

	public static void SetObjectValue<T>(string key, T value, bool saveImmediately = false) where T : class
	{
		string value2 = ((value != null) ? JsonConvert.SerializeObject(value) : string.Empty);
		SetString(key, value2, saveImmediately);
	}

	public static bool GetBool(string key)
	{
		return GetInt(key) == 1;
	}

	public static bool GetBool(string key, bool defaultValue)
	{
		int defaultValue2 = (defaultValue ? 1 : 0);
		return GetInt(key, defaultValue2) == 1;
	}

	public static float GetFloat(string key)
	{
		return GetFloat(key, 0f);
	}

	public static float GetFloat(string key, float defaultValue)
	{
		return PlayerPrefs.GetFloat(key, defaultValue);
	}

	public static int GetInt(string key)
	{
		return GetInt(key, 0);
	}

	public static int GetInt(string key, int defaultValue)
	{
		return PlayerPrefs.GetInt(key, defaultValue);
	}

	public static DateTime GetDateTime(string key)
	{
		return GetDateTime(key, DEFAULT_DATE_TIME);
	}

	public static DateTime GetDateTime(string key, DateTime defaultValue)
	{
		string value = PlayerPrefs.GetString(key);
		DateTime result = defaultValue;
		if (!string.IsNullOrEmpty(value))
		{
			long dateData = Convert.ToInt64(value);
			result = DateTime.FromBinary(dateData);
		}
		return result;
	}

	public static string GetString(string key)
	{
		return GetString(key, DEFAULT_STRING);
	}

	public static string GetString(string key, string defaultValue)
	{
		return PlayerPrefs.GetString(key, defaultValue);
	}

	public static T GetEnumValue<T>(string key, T defaultValue = default(T)) where T : struct, IConvertible
	{
		string value = GetString(key);
		if (!string.IsNullOrEmpty(value))
		{
			return (T)Enum.Parse(typeof(T), value);
		}
		return defaultValue;
	}

	public static T GetObjectValue<T>(string key) where T : class
	{
		string text = GetString(key);
		return (!string.IsNullOrEmpty(text)) ? JsonConvert.DeserializeObject<T>(text) : ((T)null);
	}

	public static bool HasKey(string key)
	{
		return PlayerPrefs.HasKey(key);
	}

	public static void DeleteKey(string key)
	{
		PlayerPrefs.DeleteKey(key);
		Save();
	}

	public static void DeleteAll()
	{
		PlayerPrefs.DeleteAll();
		Save();
	}

	public static void Save()
	{
		PlayerPrefs.Save();
	}
}
