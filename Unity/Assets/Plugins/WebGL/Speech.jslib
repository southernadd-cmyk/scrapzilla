mergeInto(LibraryManager.library,{
  $hubText:function(s){var n=lengthBytesUTF8(s)+1,p=_malloc(n);stringToUTF8(s,p,n);return p;},
  SayMove:function(p){window.Hub.say(UTF8ToString(p));},
  ReadingMove:function(){return window.Hub.talking()?1:0;},
  HubVersion:function(){return window.Hub.version();},
  HubPress:function(){return window.Hub.press();},
  HubState:function(){return hubText(window.Hub.state());},
  HubState__deps:['$hubText'],
  HubLoad:function(r){return hubText(window.Hub.load(UTF8ToString(r)));},
  HubLoad__deps:['$hubText'],
  HubSave:function(r,p){window.Hub.save(UTF8ToString(r),UTF8ToString(p));},
  HubChange:function(p){window.Hub.change(JSON.parse(UTF8ToString(p)));},
  HubExit:function(){window.Hub.exit();},
  ShareState:function(p){window.yardState=JSON.parse(UTF8ToString(p));}
});
