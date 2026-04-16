
using System.Collections.Generic;

public class ExplorationRuntime
{
	//探索运行时数据，包含当前地点，当前噪声等级等
	LocationDefinition CurrentLocation;
	List<LocationDefinition> VisitedLocations;//记录已访问过的地点
	
	NoiseRuntime NoiseRuntime;
}