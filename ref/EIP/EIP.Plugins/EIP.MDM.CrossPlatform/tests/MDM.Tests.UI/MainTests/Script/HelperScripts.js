function fn_waitForObject(uiObject, intMaxTimeOut)
{
//  if(!intMaxTimeOut) {
//    intMaxTimeOut = 1000;
//  }
//  var iterations = 1000 / 100
   
   for (let i = 0; i < 4; i++) {
        if(uiObject && uiObject.Exists ) {
          Aliases.browser.Page("*").WaitElement(uiObject, intMaxTimeOut);
          Log.Message("found in fn_waitForObject ");
          return true;
        } else
        {
          Log.Message("delay in fn_waitForObject");
          Delay(500);
        }
    }
    Log.Message("Not found in fn_waitForObject ");
     return false;
  
}
function fn_waitForObjectEnabled(uiObject, intMaxTimeOut)
{


  if(!intMaxTimeOut) {
    intMaxTimeOut = 1000;
  }
  var iterations = 1000 / 100
   
   for (let i = 0; i < iterations; i++) {
        var obj = Aliases.browser.Page("*").FindElement("div.TWSspinner");
        if(uiObject.Enabled && !obj.Visible) {
           Log.Message("Found close button");
          return true;
        } else
        {
         Log.Message("Not found in fn_waitForObjectEnabled");
          Delay(500);
        }
    }
    Log.Message("Not found");
        return false;
  
var today = new Date();
var time = today.getHours() + ":" + today.getMinutes() + ":" + today.getSeconds();
Log.Message("start " + time);
}





function fillTableVarFromKendoDateParams(kendoDatePickerParameters, tableVariable)
{
// setKendoDatePicker
// parameters day, month, year, hours, minutes, seconds, isDateTimeNow, dateTimeFormat)
let kendoDatePickerParts = kendoDatePickerParameters.split(",");
if(kendoDatePickerParts[0] != "undefined" && kendoDatePickerParts[0] != "") tableVariable.$set("day", 0, kendoDatePickerParts[0]);
if(kendoDatePickerParts[1] != "undefined" && kendoDatePickerParts[1] != "") tableVariable.$set("month", 0, kendoDatePickerParts[1]);
if(kendoDatePickerParts[2] != "undefined" && kendoDatePickerParts[2] != "") tableVariable.$set("year", 0, kendoDatePickerParts[2]);
if(kendoDatePickerParts[3] != "undefined" && kendoDatePickerParts[3] != "") tableVariable.$set("hours", 0, kendoDatePickerParts[3]);
if(kendoDatePickerParts[4] != "undefined" && kendoDatePickerParts[4] != "") tableVariable.$set("minutes", 0, kendoDatePickerParts[4]);
if(kendoDatePickerParts[5] != "undefined" && kendoDatePickerParts[5] != "") tableVariable.$set("seconds", 0, kendoDatePickerParts[5]);
if(kendoDatePickerParts[6] != "undefined" && kendoDatePickerParts[6] != "") tableVariable.$set("isDateTimeNow", 0, kendoDatePickerParts[6]);
if(kendoDatePickerParts[7] != "undefined" && kendoDatePickerParts[7] != "") tableVariable.$set("dateTimeFormat", 0, kendoDatePickerParts[7]);  
}

function setKendoDatePickerByParms(datePickerElement, kendoDatePickerParameters)
{
// setKendoDatePicker
// parameters day, month, year, hours, minutes, seconds, isDateTimeNow, dateTimeFormat)
let day, month, year, hours, minutes, seconds, isDateTimeNow, dateTimeFormat;
  
let kendoDatePickerParts = kendoDatePickerParameters.split(",");
if(kendoDatePickerParts[0] != "undefined" && kendoDatePickerParts[0] != "") day = kendoDatePickerParts[0];
if(kendoDatePickerParts[1] != "undefined" && kendoDatePickerParts[1] != "") month = kendoDatePickerParts[1];
if(kendoDatePickerParts[2] != "undefined" && kendoDatePickerParts[2] != "") year = kendoDatePickerParts[2];
if(kendoDatePickerParts[3] != "undefined" && kendoDatePickerParts[3] != "") hours = kendoDatePickerParts[3];
if(kendoDatePickerParts[4] != "undefined" && kendoDatePickerParts[4] != "") minutes = kendoDatePickerParts[4];
if(kendoDatePickerParts[5] != "undefined" && kendoDatePickerParts[5] != "") seconds = kendoDatePickerParts[5];
if(kendoDatePickerParts[6] != "undefined" && kendoDatePickerParts[6] != "") isDateTimeNow = kendoDatePickerParts[6];
if(kendoDatePickerParts[7] != "undefined" && kendoDatePickerParts[7] != "") dateTimeFormat = kendoDatePickerParts[7];  
  
setKendoDatePicker(datePickerElement, day, month, year, hours, minutes, seconds, isDateTimeNow, dateTimeFormat);
}

function setKendoDatePicker(datePickerElement, day, month, year, hours, minutes, seconds, isDateTimeNow, dateTimeFormat)
{
var setDateTimeNow = false;
 
if(isDateTimeNow !== null && isDateTimeNow !== undefined
&& isDateTimeNow.trim() !== "undefined"
&& isDateTimeNow.trim() !== "") setDateTimeNow = VarToBool(isDateTimeNow);
 
if(setDateTimeNow)
{
  var todayValue = aqDateTime.Now();
  year = aqDateTime.GetYear(todayValue);
  month = aqDateTime.GetMonth(todayValue);
  day = aqDateTime.GetDay(todayValue);
  hours = aqDateTime.GetHours(todayValue);
  minutes = aqDateTime.GetMinutes(todayValue);
  seconds = aqDateTime.GetSeconds(todayValue);
}     
  
var strYear = VarToStr(year);
var strDay = VarToStr(day);
var strMonth = VarToStr(month);
var strHours = VarToStr(hours);
var strMinutes = VarToStr(minutes);
var strSeconds = VarToStr(seconds);
  
datePickerElement.select(); //select input content
datePickerElement.Keys("[BS]"); // clear input content
  
var inputDateTimeFormat = aqConvert.VarToStr(datePickerElement.value);
  
var inputDateTimeFormatStartsWithMonth = aqString.GetChar(aqString.ToLower(inputDateTimeFormat), 0) === "m";  
var inputDateTimeFormatStartsWithYearCh = aqString.GetChar(aqString.ToLower(inputDateTimeFormat), 0) === "年"; 
  
var sequnceDateKeys;
   
if(inputDateTimeFormatStartsWithMonth || inputDateTimeFormatStartsWithYearCh)
{
    if(inputDateTimeFormatStartsWithYearCh)
    {
      sequnceDateKeys = strYear;
      sequnceDateKeys += "[P300]"; 
    }
     
   sequnceDateKeys += strMonth.padStart(2,0); 
   sequnceDateKeys += "[P300]"; 
       
   sequnceDateKeys += strDay.padStart(2,0);
   sequnceDateKeys += "[P300]"; 
}
else
{
  sequnceDateKeys += strDay.padStart(2,0);
  sequnceDateKeys += "[P300]"; 
    
  sequnceDateKeys += strMonth.padStart(2,0); 
  sequnceDateKeys += "[P300]"; 
}
 
if(!inputDateTimeFormatStartsWithYearCh)
{
  sequnceDateKeys += strYear;
  sequnceDateKeys += "[P300]"; 
}
  
datePickerElement.Keys(sequnceDateKeys); 
   
if(dateTimeFormat !=="D")
{ 
  if(inputDateTimeFormatStartsWithYearCh)
  {
    var isPM = datePickerElement.value.indexOf("下午") > -1;
    var ampm = hours >= 12 ? 'pm' : 'am';
    hours = hours % 12;
    hours = hours ? hours : 12;
    if(ampm === "pm" && !isPM)
      datePickerElement.Keys("[Up]");
    else if (ampm === "am" && isPM)
      datePickerElement.Keys("[Up]");
     
    datePickerElement.Keys("[Tab]");
  }
    
  var isAMPMEng = inputDateTimeFormat.includes('AM') || inputDateTimeFormat.includes('PM');
  if(isAMPMEng)
  {
    var isENPM = datePickerElement.value.indexOf("PM") > -1;
    var ampmEN = hours >= 12 ? 'pm' : 'am';
    hours = hours % 12;
    hours = hours ? hours : 12;
    datePickerElement.Keys("[Right][Right][Right]");
    if(ampmEN === "pm" && !isENPM)
       datePickerElement.Keys("[Up]");
    else if(ampmEN === "am" && isENPM)
      datePickerElement.Keys("[Up]");
        
    datePickerElement.Keys("[Left][Left][Left]");
  } 
        
 strHours = VarToStr(hours);
   
 var sequenceTimeKeys = strHours.padStart(2,0);
 sequenceTimeKeys += "[P300]";
   
 sequenceTimeKeys += strMinutes.padStart(2,0);      
 sequenceTimeKeys += "[P300]";
          
 sequenceTimeKeys += strSeconds.padStart(2,0);      
 sequenceTimeKeys += "[P300]";  
         
 datePickerElement.Keys(sequenceTimeKeys);   
}
  
Log.Message("Element with id : " + datePickerElement.attributes['id'].value + " value " + sequnceDateKeys + sequenceTimeKeys);
}

function selectValueKendoDropdownlist(dropDownListInputCssSelector, selectedIndex, textValue)
{ 
Aliases.browser.Page("*").FindElement(dropDownListInputCssSelector).Click();
Delay(1000);
  
var vSelectedIndex = VarToInt(selectedIndex);
if(vSelectedIndex > 0)
{
  Log.Message("for kendoDropdownlist {" + dropDownListInputCssSelector + " }  selectedIndex " + selectedIndex);
   var elCssRef = Aliases.browser.Page("*").FindElement("kendo-popup div.k-list-scroller ul li:nth-child("+ vSelectedIndex+")");
   elCssRef.Click(); 
     
}
else
{
  Log.Message(Aliases.browser.Page("*").FindElement("//kendo-popup").outerHtml);//for DEBUG inspect element
  Log.Message("for kendoDropdownlist {" + dropDownListInputCssSelector + " }  textValue " + textValue);
  if(Aliases.browser.Page("*").WaitElement("//kendo-popup//li[text()='"+ textValue +"']", 200).Exists)
  {
   let elXpathRef = Aliases.browser.Page("*").FindElement("//kendo-popup//li[text()='"+ textValue +"']");
   elXpathRef.Click();     
  }
  else if(Aliases.browser.Page("*").WaitElement("//kendo-popup//li//span[text()='"+ textValue +"']", 200).Exists)
  {
     let elXpathRef = Aliases.browser.Page("*").FindElement("//kendo-popup//li//span[text()='"+ textValue +"']");
     elXpathRef.Click();   
  }
  else if(Aliases.browser.Page("*").WaitElement("kendo-popup li[id$='"+ textValue +"']", 200).Exists)
  {
    //$("kendo-popup li[id$='fUl2QBE-MAkqICkkNQ']")
     let idEndsWithSelector = Aliases.browser.Page("*").FindElement("kendo-popup li[id$='"+ textValue +"']");
     idEndsWithSelector.Click();   
  }
}
}

function selectValueKendoDropdownlistByObjectSpy(dropDownList, selectedIndex, textValue)
{ 
  Log.Message("Check dropdown selectValueKendoDropdownlistByObjectSpy");
   
  if(fn_waitForObject(dropDownList, 8000)) {
    dropDownList.Click();  
  } else {
     throw "Cannot find dropDownList";
  }
  
  Log.Message("Click dropdown to expand");
  
  var vSelectedIndex = VarToInt(selectedIndex);
  if(vSelectedIndex > 0)
  {

    Log.Message("for kendoDropdownlist {" + dropDownList + " }  selectedIndex " + selectedIndex);
     var elCssRef = Aliases.browser.Page("*").FindElement("kendo-popup div.k-list-scroller ul li:nth-child("+ vSelectedIndex+")");
     elCssRef.Click();    
  }
  else
  {
    if(Aliases.browser.Page("*").WaitElement("kendo-popup", 8000).Exists) {
      Log.Message(Aliases.browser.Page("*").FindElement("//kendo-popup").outerHtml);//for DEBUG inspect element  
    } else {
      throw "Cannot find kendo-popup in selectValueKendoDropdownlistByObjectSpy";
    }
    Log.Message("for kendoDropdownlist {" + dropDownList + " }  textValue " + textValue);
    if(Aliases.browser.Page("*").WaitElement("//kendo-popup//li[text()='"+ textValue +"']", 200).Exists)
    {
     let elXpathRef = Aliases.browser.Page("*").FindElement("//kendo-popup//li[text()='"+ textValue +"']");
     elXpathRef.Click();     
    }
    else if(Aliases.browser.Page("*").WaitElement("//kendo-popup//li//span[text()='"+ textValue +"']", 200).Exists)
    {
       let elXpathRef = Aliases.browser.Page("*").FindElement("//kendo-popup//li//span[text()='"+ textValue +"']");
       elXpathRef.Click();   
    }
    else if(Aliases.browser.Page("*").WaitElement("kendo-popup li[id$='"+ textValue +"']", 200).Exists)
    {
      //$("kendo-popup li[id$='fUl2QBE-MAkqICkkNQ']")
       let idEndsWithSelector = Aliases.browser.Page("*").FindElement("kendo-popup li[id$='"+ textValue +"']");
       idEndsWithSelector.Click();   
    }
  }
}

function setIsCheckedKendoGrid(kendoGridSelector, cellCheckboxSelector)
{ 
var gridKendoAllElementsSelectSelector = kendoGridSelector + " kendo-pager-page-sizes select";
var page = Aliases.browser.Page("*");
//page.FindElement(gridKendoAllElementsSelectSelector).ClickItem("300"); // click on value '300' item
  
var elementFound = false;
  
var gridCellCheckboxSelector = kendoGridSelector + " " + cellCheckboxSelector;
    
while(!elementFound)
{
   if(page.WaitElement(gridCellCheckboxSelector, 200).Exists)
  {
      var checkbox = page.FindElement(gridCellCheckboxSelector)  
      checkbox.Click();
      elementFound = true;
      break;
 }
  else
  {
    if(page.WaitElement(kendoGridSelector + " kendo-pager-next-buttons a[class='k-link k-pager-nav']", 200).Exists)
    {
      var nextGridPage = page.FindElement(kendoGridSelector + " kendo-pager-next-buttons a[class='k-link k-pager-nav']");
      if(nextGridPage !== null)
      {
         nextGridPage.Click();
         Delay(300);
      }
      else
      {
        break;
      }
    }
    else
      {
        break;
      }
  }
}  
}

function fillTableFromArrayParameter(stringArray, tableVariable, tableColumnName, separator)
{  
 Log.Message(tableVariable);
//https://support.smartbear.com/testcomplete/docs/testing-with/variables/data-types/table.html#Creating
// Add columns to the table
  
tableVariable.AddColumn(tableColumnName);
  
let sArray = stringArray.split(separator);
 
// Create rows
tableVariable.RowCount = sArray.length;

// Fill in the table   
 let i;
 for (i = 0; i < sArray.length; i++)
 {
    Log.Message(sArray[i]); //for log message to output
   // The first row
    tableVariable.$set(tableColumnName, i, sArray[i]);
 }
}

function setKendoDateRangeInput(inputElement, dateValueAsKeysSequence){
//https://www.telerik.com/kendo-angular-ui/components/dateinputs/dateinput/
 
aqObject.CallMethod(inputElement, "DblClick");// Double click inside input
aqObject.CallMethod(inputElement, "Keys", "[Left][P100][Left][P100][Left][P100]");// moving cursor to first character
aqObject.CallMethod(inputElement, "Keys", "[Del][P100][Right][P100][Del][P100][Right][P100][Del][P100][Left][P100][Left][P100]"); // clear content by navigate
aqObject.CallMethod(inputElement, "Keys", dateValueAsKeysSequence); // set parts dd/mm/yyyy each character individual
//aqObject.CallMethod(inputElement, "Keys", "[P100][Esc]"); //accept input
}

function randomPdmCode(PdmCode) { 
  
if (!PdmCode || PdmCode.length < 14) { 
    var randomChars = '0123456789';
    var randomCode = 'IT';
    for (var i = 1; i <= 12; i++) 
      {
       randomCode += randomChars.charAt(Math.floor(Math.random() * randomChars.length)).toString();
      }  
   Project.Variables.SamplePdm = randomCode; 
}
}

function randomSerialNumber(PdmCode) { 
  
if (!PdmCode || PdmCode.length < 14) { 
    var randomChars = '0123456789';
    var randomSerialNumber = 'SN';
    for (var i = 1; i <= 12; i++) 
      {
       randomSerialNumber += randomChars.charAt(Math.floor(Math.random() * randomChars.length)).toString();
      }  
   Project.Variables.SerialNumber = randomSerialNumber; 
}
}

function concatTextAndRandomId(text, operation) {
var randomChars = '0123456789';
var text = text + '_TC';
    
for (var i = 1; i <= 4; i++) 
  {
    text += randomChars.charAt(Math.floor(Math.random() * randomChars.length)).toString();
  } 
      
if (operation === 'newHolding') {
    Project.Variables.NewHolding = text;
  }
if (operation === 'newProfile') {
    Project.Variables.NewProfile = text;
  }
if (operation === 'newOperator') {
    Project.Variables.NewOperator = text;
  }
if (operation === 'newCompany') {
    Project.Variables.NewCompany = text;
    Project.Variables.NewCompanyId = text.slice(-4)
}
if (operation === 'newAccount') {
    Project.Variables.NewEmailAccount = (text + '@terranovasoftware.eu').toLowerCase();
    Project.Variables.NewAccountId = 'TC_' + text.slice(-4)
}

if (operation === 'NewCustomer') {
    Project.Variables.NewCustomerEmail = ('Customer' + text.slice(-4) + '@terranovasoftware.eu').toLowerCase();
    Project.Variables.NewCustomerId = 'Customer' + text.slice(-4)
}

}