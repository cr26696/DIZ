
//单个任务目标的当前进度
public class MissionObjectiveProgress
{
	string ObjectiveId;//对应MissionObjectiveDefinition中的Id
	int CurrentProgress;//某些任务0-1表示完成，某些任务则是一个数值，达到一定数值后完成
}