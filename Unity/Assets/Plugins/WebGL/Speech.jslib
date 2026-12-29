mergeInto(LibraryManager.library,{
  SayMove:function(ptr){
    if(!window.speechSynthesis)return;
    var text=UTF8ToString(ptr);
    window.speechSynthesis.cancel();
    if(text)window.speechSynthesis.speak(new SpeechSynthesisUtterance(text));
  },
  ReadingMove:function(){
    var s=window.speechSynthesis;
    return s&&(s.speaking||s.pending)?1:0;
  },
  ShareState:function(ptr){window.yardState=JSON.parse(UTF8ToString(ptr));}
});