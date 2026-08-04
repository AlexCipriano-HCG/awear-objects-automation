using Awear.Generation.Configuration;
using Awear.Generation.Discovery;

var options = AwearConfigLoader.Load();

Console.WriteLine($"Unity project: {options.UnityProjectPath}");

var awearObjectTypes = AwearObjectTypeDiscovery.GetAllDerivedAwearObjCfgClassNames(options.UnityProjectPath);

Console.WriteLine($"Found {awearObjectTypes.Count} type(s) deriving from AwearObj_CFG:");
foreach (var typeName in awearObjectTypes.Order())
{
    Console.WriteLine($"  {typeName}");
}
