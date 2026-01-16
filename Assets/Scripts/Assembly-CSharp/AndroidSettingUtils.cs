using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

public class AndroidSettingUtils : SingletonMonoBehaviour<AndroidSettingUtils>
{
	public static string[] SplitString(string targetString)
	{
		return targetString.Split('\t');
	}

	public static bool IsArraysEquals(string[] firstArray, string[] secondArray)
	{
		bool result = true;
		if (firstArray == null && secondArray == null)
		{
			return true;
		}
		if (firstArray == null || secondArray == null)
		{
			return false;
		}
		if (firstArray.Length != secondArray.Length)
		{
			result = false;
		}
		else
		{
			for (int i = 0; i < firstArray.Length; i++)
			{
				if (!firstArray[i].Equals(secondArray[i]))
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public static bool HasMethod(object objectToCheck, string methodName)
	{
		return GetMethod(objectToCheck, methodName) != null;
	}

	public static bool HasProperty(object objectToCheck, string propertyName)
	{
		return GetProperty(objectToCheck, propertyName) != null;
	}

	public static object CallMethod(object targetObject, string methodName, object[] parameters)
	{
		MethodInfo method = GetMethod(targetObject, methodName);
		if (method == null)
		{
			CustomDebug.LogError("Couldn't found method " + methodName);
			return null;
		}
		return method.Invoke(targetObject, parameters);
	}

	public static PropertyInfo GetProperty(object targetObject, string propertyName)
	{
		return targetObject.GetType().GetProperty(propertyName);
	}

	public static MethodInfo GetMethod(object targetObject, string methodName)
	{
		return targetObject.GetType().GetMethod(methodName);
	}

	public static void AddGradleElements(AndroidGradleElement[] elements)
	{
		if (elements == null || elements.Length == 0)
		{
			return;
		}
		foreach (AndroidGradleElement androidGradleElement in elements)
		{
			string tagByType = ScriptableSingleton<GradleBuldSettings>.Instance.GetTagByType(androidGradleElement.type);
			if (tagByType != string.Empty)
			{
				PutTextByTag(tagByType, androidGradleElement.additionalText.Trim(), "Plugins/Android/mainTemplate.gradle");
			}
		}
	}

	public static List<string> GetAllFilesInDirectory(string directory, string mask = "*.*")
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>(Directory.GetDirectories(directory, "*", SearchOption.AllDirectories));
		list2.Add(directory);
		foreach (string item2 in list2)
		{
			string[] files = Directory.GetFiles(item2, mask);
			foreach (string item in files)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static void PutTextByTag(string tag, string text, string file)
	{
		string text2 = File.ReadAllText(Application.dataPath.AppendPathComponent(file));
		if (text2.IndexOf(tag) >= 0 && !text2.Contains(text))
		{
			StringBuilder stringBuilder = new StringBuilder(text);
			stringBuilder.Append("\n").Append(tag);
			text2 = text2.Replace(tag, stringBuilder.ToString());
			File.WriteAllText(Application.dataPath.AppendPathComponent(file), text2);
		}
	}
}
