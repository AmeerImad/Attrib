Public Class Attrib

    Dim finshSub As Integer = 1

    ' السكربتات
    Sub LanguageForm2()
        If (ComboBox1.Text = "<Default>") = True Then
            'Label1.Text = "Amir Emad Abdul Sattar / Secondary AL-Tabarsi"
            label2.Text = "Language"
            Button1.Text = "Continuation"

        ElseIf (ComboBox1.Text = "English") = True Then
            'Label1.Text = "Amir Emad Abdul Sattar / Secondary AL-Tabarsi"
            label2.Text = "Language"
            Button1.Text = "continuation"

        ElseIf (ComboBox1.Text = "Arabic") = True Then
            'Label1.Text = "اعداد :- الطالب امير عماد عبد الستار /ثانويه الطبرسي"
            label2.Text = "لغة البرنامج"
            Button1.Text = "استمرار"

        End If
    End Sub   ' سكربت اللغه  
    Sub write()
        Dim Adminlink As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) + "\AEData\FilePermissions(AE)"

        Dim Fos As Object = CreateObject("Scripting.FileSystemObject")
        Dim AE As Object = Fos.CreateTextFile(Adminlink)
        AE.writeline("[AmirEmad*AE*]")
        If ComboBox1.Text = "<Default>" Then
            AE.WriteLine("1")
        ElseIf ComboBox1.Text = "English" Then
            AE.WriteLine("1")
        ElseIf ComboBox1.Text = "Arabic" Then
            AE.WriteLine("2")
        End If

        AE.Close()

    End Sub           ' سكربت الكتابة
    Sub Finsh()

        If finshSub = 1 Then
            finshSub = finshSub + 1

            Me.Close()
            Form1.ShowInTaskbar = True
            Form1.Opacity = 100
            Form1.Bdel()

        End If

    End Sub           ' سكربت الانتقال 

    '=========================================================================

    ' الفورم عند اللود
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LanguageForm2()
    End Sub

    'القائمه المنسدله
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        LanguageForm2() ' لتنفيذ سكربت اللغه اثناء التنفيذ
    End Sub

    'زر الاستكمال
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim LO As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) + "\AEData"
        If My.Computer.FileSystem.FileExists(LO) = False Then
            My.Computer.FileSystem.CreateDirectory(LO)
        End If
        If (ComboBox1.Text = "<Default>") = False Then
            write()
            Finsh()

        Else
            MsgBox("Please Select Language")
        End If
    End Sub

    'الفورم عند الكلوس
    Private Sub Form2_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Dim LO As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) + "\AEData"
        If My.Computer.FileSystem.FileExists(LO) = False Then
            My.Computer.FileSystem.CreateDirectory(LO)
        End If
        write()
        Finsh()
    End Sub

End Class