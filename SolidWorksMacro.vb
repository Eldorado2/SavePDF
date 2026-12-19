Imports SolidWorks.Interop.sldworks
Imports SolidWorks.Interop.swconst
Imports System.Runtime.InteropServices
Imports System


Partial Class SolidWorksMacro
    Public Sub main()

        Dim swDoc As ModelDoc2 = Nothing
        Dim longstatus As Integer = 0
        Dim FilePath As String = ""
        Dim NewFilePath As String = ""
        swDoc = TryCast(swApp.ActiveDoc, ModelDoc2)

        If swDoc Is Nothing Then
            MsgBox("No Active document found.")
            Exit Sub
        End If

        filePath = swDoc.GetPathName
        NewFilePath = IO.Path.ChangeExtension(FilePath, ".PDF")

        'Save As
        Dim saveVersion As Integer = swSaveAsVersion_e.swSaveAsCurrentVersion
        Dim saveOption As Integer = 0
        longstatus = swDoc.SaveAs3(NewFilePath, saveVersion, saveOption)


    End Sub
    ''' <summary>
    ''' The SldWorks swApp variable is pre-assigned for you.
    ''' </summary>
    Public swApp As SldWorks
End Class
