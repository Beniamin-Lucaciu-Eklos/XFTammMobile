function Main()
{
  
 //  Project.Variables.BaseUrl = 'http://twswebtest.terranovasoftware.eu/tamm3/';
  processCommandLineArguments();
}
function processCommandLineArguments()
{
  for (var i = 0; i < BuiltIn.ParamCount(); i++)
  {
    processCommandLineArgument(BuiltIn.ParamStr(i))
  }
}
function processCommandLineArgument(arg)
{
  var items = arg.split("=");

  if (items.length != 2)
  {
    return;
  }

  var item = aqString.ToLower(aqString.Replace(aqString.Trim(items[0]), "/", ""));
  if (item == "env")
  {
    var val = aqString.ToLower(aqString.Trim(items[1]));
    if (val == "cicd") {
        Project.Variables.BaseUrl = 'http://localhost/tamm3/';
    }
    else if(val == "demo") {
     Project.Variables.BaseUrl = 'http://twswebtest.terranovasoftware.eu/tamm3/'; 
    }
  }
}
