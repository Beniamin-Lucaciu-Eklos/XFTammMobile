function setTextFromCodeExpression(elFromCodeExpression, value)
{  
  if(!equal(elFromCodeExpression, undefined) && !equal(elFromCodeExpression, null))
  {
    if(aqObject.IsSupported(elFromCodeExpression, "SetText"))
        aqObject.CallMethod(elFromCodeExpression, "SetText", value);
  }
}

function setTimeHHmmFromCodeExpression(elFromCodeExpression, value)
{  
  if(!equal(elFromCodeExpression, undefined) && !equal(elFromCodeExpression, null))
  {
    if(aqObject.IsSupported(elFromCodeExpression, "Click"))
        aqObject.CallMethod(elFromCodeExpression, "Click");
    
    if(aqObject.IsSupported(elFromCodeExpression, "Keys"))
    {
        aqObject.CallMethod(elFromCodeExpression, "Keys", "[BS]");
        aqObject.CallMethod(elFromCodeExpression, "Keys", value);
    }
  }
}