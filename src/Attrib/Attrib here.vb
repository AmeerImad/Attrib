Public Class Attrib_here

    Dim f1, f2, f3 As String
    Dim i As Integer

    Sub Language()
        If ComboBox1.Text = "English" Then
            Button1.Text = "Start"
            Button2.Text = "C"
            Button3.Text = "C"
            Button4.Text = "C"
            Button5.Text = "C"
            Label1.Text = " : Sets the read-only file attribute."
            Label2.Text = ": Clears the read-only file attribute."
            Label3.Text = " : Sets the archive file attribute."
            Label4.Text = ": Clears the archive file attribute."
            Label6.Text = " : Sets the system file attribute."
            Label5.Text = ": Clears the system file attribute."
            Label8.Text = ": Sets the hidden file attribute."
            Label7.Text = ": Clears the hidden file attribute."





        ElseIf ComboBox1.Text = "Arabic" Then
            Button1.Text = "تنفيذ"
            Button2.Text = "ح"
            Button3.Text = "ح"
            Button4.Text = "ح"
            Button5.Text = "ح"
            Label1.Text = " : تعيين سمة الملف للقراءة فقط"
            Label2.Text = ": مسح سمة الملف للقراءة فقط"
            Label3.Text = " : تعيين سمة الملف أرشيف"
            Label4.Text = ": مسح سمة الملف أرشيف"
            Label6.Text = " : تعيين سمة ملف النظام"
            Label5.Text = ": مسح سمة ملف النظام"
            Label8.Text = ": تعيين سمة الملف المخفية"
            Label7.Text = ": مسح سمة ملف المخفية"
        End If
    End Sub 'سكربت اللغة

    Sub Bdel()
        Dim badel As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) + "\AEData\FilePermissions(AE)"

        Dim AERead As New System.IO.StreamReader(badel)

        Dim note As String = AERead.ReadLine
        Dim readfinsh As String = AERead.ReadLine

        If readfinsh = 1 Then
            ComboBox1.Text = "English"

        ElseIf readfinsh = 2 Then
            ComboBox1.Text = "Arabic"
        End If
        AERead.Close()
    End Sub     'سكربت تحليل الملف المحفوظ

    Sub Cmd()
        Dim OB1 As String = "", OB2 As String = "", OB3 As String = "", OB4 As String = ""
        f1 = ""
        '""""""""""""""""""""""""""""""""""""""""""""""""""""""""
        If r1.Checked Then
            OB1 = " +r "
        ElseIf r2.Checked Then
            OB1 = " -r "
        End If
        '"""""""""""""""""""""""""""""""""""""""""""""""""""""""""
        If s1.Checked Then
            OB2 = " +s "
        ElseIf s2.Checked Then
            OB2 = " -s "
        End If
        '"""""""""""""""""""""""""""""""""""""""""""""""""""""""""
        If a1.Checked Then
            OB3 = " +a "
        ElseIf a2.Checked Then
            OB3 = " -a "
        End If
        '""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
        If h1.Checked Then
            OB4 = " +h "
        ElseIf h2.Checked Then
            OB4 = " -h "
        End If
        '""""""""""""""""""""""""""""""""""""""""""""""""""""""""""
        '/////----------------------------------------------------
        If TextBox1.Text <> "" Then
            f1 = "Attrib" & OB1 & OB2 & OB3 & OB4 & " """ & TextBox1.Text.Trim(""""c) & """"
        End If

    End Sub      'سكربت انشاء كود الدوز

    Sub Bar()
        Dim p As Integer = 0
        ToolStripProgressBar1.Value = 0


        Do While p <> 99

            ToolStripProgressBar1.Value = p
            Threading.Thread.Sleep(25)
            p += 1
        Loop
        ToolStripProgressBar1.Value = 0
    End Sub      'سكربت شريط التحميل



    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim cmdArgs() As String = Environment.GetCommandLineArgs()

        TextBox1.Text = cmdArgs(1)



        Dim adminLink As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) + "\AEData\FilePermissions(AE)"

        If My.Computer.FileSystem.FileExists(adminLink) = False Then
            Process.Start("FilePermissions(AE).exe")
            End
        Else
            Bdel()
            Language()
        End If

        r1.Checked = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' تنفيذ الأمر مباشرة (يدعم المسارات العربية والفراغات)
        Cmd()
        Bar()
        RunLines(New String() {f1})
        End

    End Sub

    Private Sub Attrib_here_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        End
    End Sub


    'حذف الاختيارات
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        r1.Checked = False
        r2.Checked = False
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        a1.Checked = False
        a2.Checked = False
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        s1.Checked = False
        s2.Checked = False
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        h1.Checked = False
        h2.Checked = False
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Process.Start("http://www.amiremad.blogspot.com")
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Process.Start("http://www.filepermissions.ml")
    End Sub
End Class
