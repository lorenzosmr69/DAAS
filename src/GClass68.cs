using FXNews;

public sealed class GClass68
{
	public bool bool_0;

	public string string_0 = string.Empty;

	public string string_1 = string.Empty;

	public double double_0;

	public double double_1;

	public double double_2;

	public Direction direction_0;

	public string string_2 = string.Empty;

	public GClass85 gclass85_0;

	public string[] method_0()
	{
		string[] array = new string[9]
		{
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty,
			string.Empty
		};
		array[0] = bool_0.ToString();
		array[1] = string_0;
		array[2] = string_1;
		if (gclass85_0 != null)
		{
			array[3] = gclass85_0.string_0;
		}
		array[4] = double_0.ToString(Class439.smethod_0(-435394372));
		array[5] = double_1.ToString(Class439.smethod_0(-435394372));
		array[6] = string_2;
		array[7] = double_2.ToString(Class439.smethod_0(-435282019));
		array[8] = direction_0.ToString();
		return array;
	}
}
