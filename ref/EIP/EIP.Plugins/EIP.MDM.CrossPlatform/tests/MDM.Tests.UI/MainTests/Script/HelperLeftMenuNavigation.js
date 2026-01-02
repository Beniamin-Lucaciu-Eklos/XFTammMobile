function navigateToPath(relativePathSelectorsCommaSeparator)
{
  //separator ;
  //relativePathSelectorsCommaSeparator: li.ng-star-inserted:nth-child(7); a[href$='telemanagement/processes']
  var page = Aliases.browser.Page("*");  
  
  if(page.WaitElement("nav.sidebar-nav", 200).Exists)
  {
    var navMenu = page.FindElement("nav.sidebar-nav");
    var relativePathSelectors = relativePathSelectorsCommaSeparator.split(";");
    var i;
    for (i = 0; i < relativePathSelectors.length; i++)
    {
      var elMenu = navMenu.FindElement(relativePathSelectors[i]);
      elMenu.Click();
      Delay(300);
    }
   }
   else
   {
     Log.Error("Missing navigation, selector nav.sidebar-nav");
     Runner.Stop();
   } 
}

function pageRefresh()
{
  Aliases.browser.Page("*").location.reload();
}