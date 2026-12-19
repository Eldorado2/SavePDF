Imports SolidWorks.Interop.sldworks
Imports SolidWorks.Interop.swconst
Imports System.Runtime.InteropServices
Imports System


Partial Class SolidWorksMacro
    Public Sub main()

        Dim swDoc As ModelDoc2 = Nothing
        'Dim swPart As PartDoc = Nothing
        'Dim swDrawing As DrawingDoc = Nothing
        'Dim swAssembly As AssemblyDoc = Nothing
        Dim boolstatus As Boolean = False
        Dim longstatus As Integer = 0
        Dim longwarnings As Integer = 0

        swDoc = TryCast(swApp.ActiveDoc, ModelDoc2)

        If swDoc Is Nothing Then
            MsgBox("No Active document found.")
            Exit Sub
        End If

        'Save As
        Dim saveVersion As Integer = swSaveAsVersion_e.swSaveAsCurrentVersion
        Dim saveOption As Integer = swSaveAsOptions_e.swSaveAsOptions_Copy
        Dim filePath As String = "C:\Users\parke\Projects\SolidworksMacros\PDF_Publishing\PLATE MILLIMETER 1.pdf"
        longstatus = swDoc.SaveAs3(filePath, saveVersion, saveOption)


    End Sub
    ''' <summary>
    ''' The SldWorks swApp variable is pre-assigned for you.
    ''' </summary>
    Public swApp As SldWorks
End Class
