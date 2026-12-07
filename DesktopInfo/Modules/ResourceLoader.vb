'--------------------------------------------------------------------------------------------------
' ResourceLoader: icons and images embedded as plain files (EmbeddedResource with LogicalName),
'    so the .resx files hold no binary data (no System.Resources.Extensions needed on net48)
'--------------------------------------------------------------------------------------------------
Imports System.Reflection

Public Module ResourceLoader

   '-----------------------------------------------------------------------------------------------
   ' LoadIcon: Load an icon from the assembly resources. Return Nothing if the resource is missing.
   Public Function LoadIcon(name As String) As Icon
      Using res = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
         If res Is Nothing Then Return Nothing
         Return New Icon(res)
      End Using
   End Function

   '-----------------------------------------------------------------------------------------------
   ' LoadImage: Load an image from the assembly resources. Return Nothing if the resource is missing.
   Public Function LoadImage(name As String) As Image
      Using res = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
         If res Is Nothing Then Return Nothing
         Using img = Image.FromStream(res)
            Return New Bitmap(img)   ' copy, so the stream can be closed
         End Using
      End Using
   End Function

End Module
