' تنفيذ أوامر attrib مباشرة بدل كتابتها في ملف cmd مؤقت.
' الملف المؤقت كان يُكتب بترميز ANSI فتفشل المسارات العربية، ويظهر نافذة سوداء.
Module AttribRunner

    Sub RunLines(ByVal lines() As String)
        For Each line As String In lines
            If Not String.IsNullOrEmpty(line) Then
                Dim psi As New ProcessStartInfo("cmd.exe", "/c " & line)
                psi.CreateNoWindow = True
                psi.UseShellExecute = False
                Using pr As Process = Process.Start(psi)
                    pr.WaitForExit()
                End Using
            End If
        Next
    End Sub

End Module
