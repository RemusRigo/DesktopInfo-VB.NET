'--------------------------------------------------------------------------------------------------
' DesktopInfo
'    (C) 2026 Remus Rigo
'       v1.0.2026-04-24
'--------------------------------------------------------------------------------------------------
' The settings file is a small JSON object, read and written by hand so it needs no JSON library
' (System.Text.Json is not part of .NET Framework 4.8). Same file format as before:
'    {
'      "Position": "TL"
'    }
'--------------------------------------------------------------------------------------------------

Imports System.IO
Imports System.Text.RegularExpressions

Module SettingsJSON

   Public Class AppSettings
      Public Property Position As String = "TL"
   End Class

   Private ReadOnly SettingsPath As String = Path.Combine(Application.StartupPath, "DesktopInfo.json")

   Function Load() As AppSettings
      Dim settings As New AppSettings()
      Try
         If Not File.Exists(SettingsPath) Then Return settings

         Dim json As String = File.ReadAllText(SettingsPath)

         Dim value As String = ReadString(json, "Position")
         If value IsNot Nothing Then settings.Position = value

         Return settings
      Catch
         Return New AppSettings()   ' fall back to defaults on corrupt file
      End Try
   End Function

   Sub Save(settings As AppSettings)
      Dim json As String = "{" & vbCrLf &
                           "  ""Position"": """ & Escape(settings.Position) & """" & vbCrLf &
                           "}"
      File.WriteAllText(SettingsPath, json)
   End Sub

   '-----------------------------------------------------------------------------------------------
   ' ReadString: the string value of "key" in a flat JSON object, or Nothing if it is not there
   Private Function ReadString(json As String, key As String) As String
      Dim m As Match = Regex.Match(json, """" & Regex.Escape(key) & """\s*:\s*""((?:[^""\\]|\\.)*)""")
      If Not m.Success Then Return Nothing
      Return Regex.Unescape(m.Groups(1).Value)
   End Function

   '-----------------------------------------------------------------------------------------------
   ' Escape: make a string safe to put between JSON quotes
   Private Function Escape(value As String) As String
      If value Is Nothing Then Return ""
      Return value.Replace("\", "\\").Replace("""", "\""")
   End Function

End Module
