function fn_GetObjectBySelector(selector, wait = 2000)
{
  Log.Message(selector);
  var obj
  obj  = Aliases.browser.Page("*").WaitElement(`input[name$="${selector}"],input[id$="${selector}"]`, wait)
  return obj;
}
function fn_SetText(object, value, description)
{
  object.value = value;
  Log.Message(description + ": " + object.value);
}
function fn_SetTextBySelector(selector, value, description, mandatory = true, wait = 0)
{
  if(wait == 0) {
    wait = mandatory ? 2000 : 100;  
  }
  
  var obj = fn_GetObjectBySelector(selector, mandatory ? wait : wait);
  if(!obj.Exists) {
    if(mandatory) {
      throw `${description}: mandatory textbox ${selector} not found`;   
    } else {
      return
    }   
  }
  if(obj.disabled) {
    if(!waitForEnabled(obj)) {
      throw `${description}: textbox ${selector} is disabled, you cannot set value ${value}`; 
    }
  }
  if(obj.type == 'number') {
      if(!Number(value)){      
        throw `${description}: textbox ${selector} is number but value is string: ${value}`;           
      }
  }
  obj.value = value;
  
  Log.Message(description + ": " + obj.value);
}

function waitForEnabled(obj) {
  for (let i = 0; i < 4; i++) {
    Delay(500)
    if(!obj.disabled) {
      return true;
    }
  }
  return false;
}