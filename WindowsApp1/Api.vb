Module Api_snd_Wav
    Public Declare Function sndPlaySound Lib "winmm.dll" Alias "sndPlaySoundA" (ByVal lpszSoundName As String, ByVal uFlags As Long) As Long
    Public Declare Function sndStopSound Lib "winmm.dll" Alias "sndPlaySoundA" (ByVal lpszSoundName As String, ByVal uFlags As Long) As Long
    Public Const SND_SYNC = 0
    Public Const SND_ASYNC = 1
    Public Const SND_LOOP = 8
    Public Const SND_NONSTOP = 16
    Public Const SND_NODEFAULT = 2
End Module
