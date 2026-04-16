
using System.Collections.Generic;

public class MissionRuntime
{
	MissionDefinition Definition;
	List<MissionObjectiveProgress> ObjectiveProgresses;
	bool IsCompleted;//满足条件后为true，但在对应发布者处才能提交。
	bool isFailed;//某些任务会失败需要重新接取
	bool isSubmitted;//已经提交的任务会显示在历史完成中
}