namespace PinataMasters
{
	public static class UintExtension
	{
		public static string ToShortFormat(this uint value)
		{
			string arg = string.Empty;
			float num = value;
			if (value > 999999999)
			{
				num = (float)value / 1E+09f;
				arg = "B";
			}
			else if (value > 999999)
			{
				num = (float)value / 1000000f;
				arg = "M";
			}
			else if (value > 999)
			{
				num = (float)value / 1000f;
				arg = "K";
			}
			return string.Format("{0:0.##}{1}", num, arg);
		}
	}
}
