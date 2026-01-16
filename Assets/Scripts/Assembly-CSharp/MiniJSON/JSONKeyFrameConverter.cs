using System;
using System.Collections.Generic;
using UnityEngine;

namespace MiniJSON
{
	public class JSONKeyFrameConverter : JSONCustomConverter
	{
		public override bool IsCanBeDeserialized(string type)
		{
			return type.Equals("Keyframe");
		}

		public override bool IsCanBeDeserialized(Type type)
		{
			return type.Equals(typeof(Keyframe));
		}

		public override object Serialize(object obj)
		{
			Keyframe keyframe = (Keyframe)obj;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("inTangent", keyframe.inTangent);
			dictionary.Add("outTangent", keyframe.outTangent);
			dictionary.Add("inWeight", keyframe.inWeight);
			dictionary.Add("outWeight", keyframe.outWeight);
			dictionary.Add("weightedMode", (short)keyframe.weightedMode);
			dictionary.Add("time", keyframe.time);
			dictionary.Add("value", keyframe.value);
			return dictionary;
		}

		public override object Deserialize(object obj)
		{
			Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
			return new Keyframe
			{
				inTangent = Convert.ToSingle(dictionary["inTangent"]),
				outTangent = Convert.ToSingle(dictionary["outTangent"]),
				inWeight = Convert.ToSingle(dictionary["inWeight"]),
				outWeight = Convert.ToSingle(dictionary["outWeight"]),
				weightedMode = (WeightedMode)Convert.ToInt16(dictionary["weightedMode"]),
				time = Convert.ToSingle(dictionary["time"]),
				value = Convert.ToSingle(dictionary["value"])
			};
		}
	}
}
