using System;
using UnityEngine;

public class GUIOrientationManager : SingletonMonoBehaviour<GUIOrientationManager>
{
	private static GUILayouterRotationType currentRotationType;

	private DeviceOrientation lastDeviceOrientation;

	private ScreenOrientation lastScreenOrientation;

	private SizeHelperSettings cachedSizeHelperSettings;

	public static GUILayouterRotationType CurrentRotationType
	{
		get
		{
			if (currentRotationType == GUILayouterRotationType.Both)
			{
				currentRotationType = ((Screen.width <= Screen.height) ? GUILayouterRotationType.Portrait : GUILayouterRotationType.Landscape);
			}
			return currentRotationType;
		}
	}

	private SizeHelperSettings CachedSizeHelperSettings
	{
		get
		{
			if (cachedSizeHelperSettings == null)
			{
				cachedSizeHelperSettings = ScriptableSingleton<SizeHelperSettings>.Instance;
			}
			return cachedSizeHelperSettings;
		}
	}

	public static event Action<GUILayouterRotationType> OnDeviceOrientationChanged;

	protected override void Awake()
	{
		base.Awake();
		CheckOrientation();
	}

	private void Update()
	{
		CheckOrientation();
	}

	public void RotateToLandscape()
	{
		int baseHeight = CachedSizeHelperSettings.baseHeight;
		int baseWidth = CachedSizeHelperSettings.baseWidth;
		CachedSizeHelperSettings.baseHeight = ((baseHeight <= baseWidth) ? baseHeight : baseWidth);
		CachedSizeHelperSettings.baseWidth = ((baseHeight <= baseWidth) ? baseWidth : baseHeight);
		currentRotationType = GUILayouterRotationType.Landscape;
		if (GUIOrientationManager.OnDeviceOrientationChanged != null)
		{
			GUIOrientationManager.OnDeviceOrientationChanged(currentRotationType);
		}
	}

	public void RotateToPortrait()
	{
		int baseHeight = CachedSizeHelperSettings.baseHeight;
		int baseWidth = CachedSizeHelperSettings.baseWidth;
		CachedSizeHelperSettings.baseWidth = ((baseHeight <= baseWidth) ? baseHeight : baseWidth);
		CachedSizeHelperSettings.baseHeight = ((baseHeight <= baseWidth) ? baseWidth : baseHeight);
		currentRotationType = GUILayouterRotationType.Portrait;
		if (GUIOrientationManager.OnDeviceOrientationChanged != null)
		{
			GUIOrientationManager.OnDeviceOrientationChanged(currentRotationType);
		}
	}

	private void CheckOrientation()
	{
		if (Screen.autorotateToLandscapeLeft || Screen.autorotateToLandscapeRight || Screen.autorotateToPortrait || Screen.autorotateToPortraitUpsideDown)
		{
			DeviceOrientation deviceOrientation = Input.deviceOrientation;
			if (deviceOrientation != lastDeviceOrientation)
			{
				lastDeviceOrientation = deviceOrientation;
				if ((lastDeviceOrientation == DeviceOrientation.LandscapeLeft && Screen.autorotateToLandscapeLeft) || (lastDeviceOrientation == DeviceOrientation.LandscapeRight && Screen.autorotateToLandscapeRight))
				{
					RotateToLandscape();
				}
				else if ((lastDeviceOrientation == DeviceOrientation.Portrait && Screen.autorotateToPortrait) || (lastDeviceOrientation == DeviceOrientation.PortraitUpsideDown && Screen.autorotateToPortraitUpsideDown))
				{
					RotateToPortrait();
				}
			}
			return;
		}
		ScreenOrientation orientation = Screen.orientation;
		if (lastScreenOrientation != orientation)
		{
			lastScreenOrientation = orientation;
			if (lastScreenOrientation == ScreenOrientation.LandscapeLeft || lastScreenOrientation == ScreenOrientation.LandscapeRight || lastScreenOrientation == ScreenOrientation.LandscapeLeft)
			{
				RotateToLandscape();
			}
			else if (lastScreenOrientation == ScreenOrientation.Portrait || lastScreenOrientation == ScreenOrientation.PortraitUpsideDown)
			{
				RotateToPortrait();
			}
		}
	}
}
