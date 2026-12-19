using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class UIFactory
{
	private static Font font;

	public static Font Font
	{
		get
		{
			if ((Object)(object)font == (Object)null)
			{
				font = Font.CreateDynamicFontFromOSFont(new string[5] { "Microsoft YaHei", "Microsoft YaHei UI", "SimHei", "SimSun", "Arial" }, 24);
				if ((Object)(object)font == (Object)null)
				{
					font = Resources.GetBuiltinResource<Font>("Arial.ttf");
				}
			}
			return font;
		}
	}

	public static Canvas CreateCanvas(Transform parent)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("Canvas");
		val.transform.SetParent(parent, false);
		Canvas val2 = val.AddComponent<Canvas>();
		val2.renderMode = (RenderMode)0;
		val2.sortingOrder = 100;
		CanvasScaler obj = val.AddComponent<CanvasScaler>();
		obj.uiScaleMode = (ScaleMode)1;
		obj.referenceResolution = new Vector2(1280f, 720f);
		obj.screenMatchMode = (ScreenMatchMode)0;
		obj.matchWidthOrHeight = 0.5f;
		val.AddComponent<GraphicRaycaster>();
		return val2;
	}

	public static RectTransform Rect(Transform parent, string name)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject(name, new Type[1] { typeof(RectTransform) });
		val.transform.SetParent(parent, false);
		RectTransform component = val.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 1f);
		component.anchorMax = new Vector2(0f, 1f);
		component.pivot = new Vector2(0f, 1f);
		component.anchoredPosition = Vector2.zero;
		component.sizeDelta = Vector2.zero;
		return component;
	}

	public static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		RectTransform obj = Rect(parent, name);
		obj.anchoredPosition = new Vector2(x, 0f - y);
		obj.sizeDelta = new Vector2(w, h);
		return obj;
	}

	public static RectTransform Full(Transform parent, string name)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		RectTransform obj = Rect(parent, name);
		obj.anchorMin = Vector2.zero;
		obj.anchorMax = Vector2.one;
		obj.pivot = new Vector2(0.5f, 0.5f);
		obj.offsetMin = Vector2.zero;
		obj.offsetMax = Vector2.zero;
		return obj;
	}

	public static Image Panel(Transform parent, string name, float x, float y, float w, float h, Color color, bool raycast)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Image obj = ((Component)Rect(parent, name, x, y, w, h)).gameObject.AddComponent<Image>();
		obj.sprite = SpriteFactory.White;
		obj.type = (Type)0;
		((Graphic)obj).color = color;
		((Graphic)obj).raycastTarget = raycast;
		return obj;
	}

	public static Image FullPanel(Transform parent, string name, Color color, bool raycast)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Image obj = ((Component)Full(parent, name)).gameObject.AddComponent<Image>();
		obj.sprite = SpriteFactory.White;
		obj.type = (Type)0;
		((Graphic)obj).color = color;
		((Graphic)obj).raycastTarget = raycast;
		return obj;
	}

	public static Text Label(Transform parent, string name, string text, float x, float y, float w, float h, int size, Color color, TextAnchor anchor)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Text obj = ((Component)Rect(parent, name, x, y, w, h)).gameObject.AddComponent<Text>();
		obj.font = Font;
		obj.text = text;
		obj.fontSize = size;
		((Graphic)obj).color = color;
		obj.alignment = anchor;
		((Graphic)obj).raycastTarget = false;
		obj.horizontalOverflow = (HorizontalWrapMode)0;
		obj.verticalOverflow = (VerticalWrapMode)1;
		obj.supportRichText = true;
		return obj;
	}

	public static Button Button(Transform parent, string name, string text, float x, float y, float w, float h, Action onClick)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		Image val = Panel(parent, name, x, y, w, h, new Color(0.22f, 0.16f, 0.12f, 0.98f), raycast: true);
		Button val2 = ((Component)val).gameObject.AddComponent<Button>();
		((Selectable)val2).targetGraphic = (Graphic)(object)val;
		ColorBlock colors = ((Selectable)val2).colors;
		((ColorBlock)(ref colors)).normalColor = new Color(0.25f, 0.18f, 0.13f, 1f);
		((ColorBlock)(ref colors)).highlightedColor = new Color(0.48f, 0.31f, 0.18f, 1f);
		((ColorBlock)(ref colors)).pressedColor = new Color(0.65f, 0.42f, 0.23f, 1f);
		((ColorBlock)(ref colors)).selectedColor = ((ColorBlock)(ref colors)).highlightedColor;
		((ColorBlock)(ref colors)).disabledColor = new Color(0.16f, 0.14f, 0.12f, 0.7f);
		((Selectable)val2).colors = colors;
		if (onClick != null)
		{
			((UnityEvent)val2.onClick).AddListener((UnityAction)delegate
			{
				onClick();
			});
		}
		RectTransform rectTransform = ((Graphic)Label(((Component)val).transform, "Label", text, 0f, 0f, w, h, 18, new Color(0.96f, 0.9f, 0.78f), (TextAnchor)4)).rectTransform;
		rectTransform.anchorMin = Vector2.zero;
		rectTransform.anchorMax = Vector2.one;
		rectTransform.offsetMin = new Vector2(6f, 0f);
		rectTransform.offsetMax = new Vector2(-6f, 0f);
		return val2;
	}

	public static Image Bar(Transform parent, string name, float x, float y, float w, float h, Color back, Color fill, out Image fillImage)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		Image obj = Panel(parent, name, x, y, w, h, back, raycast: false);
		Image val = Panel(((Component)obj).transform, "Fill", 0f, 0f, w, h, fill, raycast: false);
		RectTransform rectTransform = ((Graphic)val).rectTransform;
		rectTransform.anchorMin = new Vector2(0f, 0f);
		rectTransform.anchorMax = new Vector2(0f, 1f);
		rectTransform.pivot = new Vector2(0f, 0.5f);
		rectTransform.offsetMin = Vector2.zero;
		rectTransform.offsetMax = Vector2.zero;
		val.type = (Type)3;
		val.fillMethod = (FillMethod)0;
		val.fillOrigin = 0;
		val.fillAmount = 1f;
		fillImage = val;
		return obj;
	}

	public static Color Hex(string hex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GameData.Hex(hex);
	}

	public static void SetRect(RectTransform rt, float x, float y, float w, float h)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		rt.anchoredPosition = new Vector2(x, 0f - y);
		rt.sizeDelta = new Vector2(w, h);
	}
}
