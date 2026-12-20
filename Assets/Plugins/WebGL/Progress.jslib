mergeInto(LibraryManager.library,{
  ClinicAccount:function(snapshot){window.vetAccount(UTF8ToString(snapshot))},
  ClinicSave:function(snapshot){window.vetSave(UTF8ToString(snapshot))}
});
