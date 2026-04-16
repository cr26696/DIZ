using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnitCardView
{
	//单位卡牌对应显示
	Image PortraitImage;
	TMP_Text NameText;
	TMP_Text HealthPointText;
	TMP_Text ActionPointText;
	Transform StatusRoot;
	//绑定数据
	UnitRuntime BoundUnit;
}