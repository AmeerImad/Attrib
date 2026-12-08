Imports System.IO
Public Class Form1
    Dim f1, f2, f3 As String
    Dim i As Integer

    Sub Dll()
        Dim S As String
        'الحصول على مسار البرنامج 
        Dim Pro As String = System.Environment.GetCommandLineArgs()(0)
        Dim ProName As String = System.IO.Path.GetDirectoryName(Pro)
        If My.Computer.FileSystem.FileExists(ProName + "\lang-1031.dll") = False Then
            'S = "(lang-1031.dll)"
            Dim mgs As Object = CreateObject("Scripting.FileSystemObject")
            Dim MSA As Object = mgs.CreateTextFile(ProName + "\lang-1031.dll")
            MSA.WriteLine("Amir_Emad*AE*")
            MSA.WriteLine("2016")
            MSA.WriteLine("AE*2016")
            MSA.close()

        End If

    End Sub 'فحص الملفات الموجوده والمفقوده
    Sub Language()
        If ComboBox1.Text = "English" Then
            Button1.Text = "Start"
            Button2.Text = "C"
            Button3.Text = "C"
            Button4.Text = "C"
            Button5.Text = "C"
            View1.Text = "View 1"
            View2.Text = "View 2"
            View3.Text = "View 3"
            Label1.Text = " : Sets the read-only file attribute."
            Label2.Text = ": Clears the read-only file attribute."
            Label3.Text = " : Sets the archive file attribute."
            Label4.Text = ": Clears the archive file attribute."
            Label6.Text = " : Sets the system file attribute."
            Label5.Text = ": Clears the system file attribute."
            Label8.Text = ": Sets the hidden file attribute."
            Label7.Text = ": Clears the hidden file attribute."
            Button6.Text = "Save language"


            Label9.Text = "Tip :- right-click any file or folder to open it here directly"
            FileToolStripMenuItem1.Text = "&File"
            HelpToolStripMenuItem1.Text = "&Help"
            NewToolStripMenuItem1.Text = "&New"
            SaveToolStripMenuItem1.Text = "&Save to Script"
            ExitToolStripMenuItem1.Text = "E&xit"
            IndexToolStripMenuItem1.Text = "Idea the program"
            AboutToolStripMenuItem1.Text = "About"
            MoseShoriToolStripMenuItem.Text = "Mouse Shortcut"



        ElseIf ComboBox1.Text = "Arabic" Then
            Button1.Text = "تنفيذ"
            Button2.Text = "ح"
            Button3.Text = "ح"
            Button4.Text = "ح"
            Button5.Text = "ح"
            View1.Text = "الملف 1"
            View2.Text = "الملف 2"
            View3.Text = "الملف 3"
            Label1.Text = " : تعيين سمة الملف للقراءة فقط"
            Label2.Text = ": مسح سمة الملف للقراءة فقط"
            Label3.Text = " : تعيين سمة الملف أرشيف"
            Label4.Text = ": مسح سمة الملف أرشيف"
            Label6.Text = " : تعيين سمة ملف النظام"
            Label5.Text = ": مسح سمة ملف النظام"
            Label8.Text = ": تعيين سمة الملف المخفية"
            Label7.Text = ": مسح سمة ملف المخفية"
            Button6.Text = "حفظ اللغة"


            Label9.Text = "تلميح :- اضغط بالزر الأيمن على أي ملف أو مجلد لفتحه هنا مباشرة"
            FileToolStripMenuItem1.Text = "ملف"
            HelpToolStripMenuItem1.Text = "مساعدة"
            NewToolStripMenuItem1.Text = "&جديد"
            SaveToolStripMenuItem1.Text = "حفظ الى"
            ExitToolStripMenuItem1.Text = "خروج"
            IndexToolStripMenuItem1.Text = "فكرة البرنامج"
            AboutToolStripMenuItem1.Text = "حول"
            MoseShoriToolStripMenuItem.Text = "أختصار الماوس"

        End If
    End Sub 'سكربت اللغه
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
        f1 = "" : f2 = "" : f3 = ""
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
        '/////----------------------------------------------------
        If TextBox2.Text <> "" Then
            f2 = "Attrib" & OB1 & OB2 & OB3 & OB4 & " """ & TextBox2.Text.Trim(""""c) & """"
        End If
        '/////---------------------------------------------------
        If TextBox3.Text <> "" Then
            f3 = "Attrib" & OB1 & OB2 & OB3 & OB4 & " """ & TextBox3.Text.Trim(""""c) & """"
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

    Private Sub DeleteDirectory(path As String)
        If Directory.Exists(path) Then
            'Delete all files from the Directory
            For Each filepath As String In Directory.GetFiles(path)
                File.Delete(filepath)
            Next
            'Delete all child Directories
            For Each dir As String In Directory.GetDirectories(path)
                DeleteDirectory(dir)
            Next
            'Delete a Directory
            Directory.Delete(path)
        End If
    End Sub

    Sub uninstall()

        Dim Adminlink3 As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) + "\AEData\FilePermissions(AE)"
        DeleteDirectory(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) & "\AEData")
        'If My.Computer.FileSystem.FileExists(Adminlink3) Then
        '    My.Computer.FileSystem.DeleteFile(Adminlink3)
        'End If

        Dim Linksystem As String = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\FilePermissions"
        DeleteDirectory(Linksystem)


        If (My.Computer.Registry.ClassesRoot.OpenSubKey("*\shell\AE")) Is Nothing = False Then
            My.Computer.Registry.ClassesRoot.DeleteSubKeyTree("*\shell\AE")
            My.Computer.Registry.ClassesRoot.DeleteSubKeyTree("Directory\shell\AE")
        End If

        If (My.Computer.Registry.ClassesRoot.OpenSubKey("Directory\Background\shell\AE")) Is Nothing = False Then
            My.Computer.Registry.ClassesRoot.DeleteSubKeyTree("Directory\Background\shell\AE")
        End If



        Me.Close()

    End Sub

    'عند بدء تشغيل الفورم StartForm
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim cmdArgs() As String = Environment.GetCommandLineArgs()



        If cmdArgs.Count = 2 Then
            Me.Opacity = 0
            Me.ShowInTaskbar = False
            Attrib_here.ShowDialog()
            Attrib_here.TextBox1.Text = cmdArgs(1)
        End If

        If cmdArgs.Count >= 3 Then

            If cmdArgs(1) = "cmd" Then


                If cmdArgs(2) = "install" Then
                    Console.Write("Finsh")
                    Console.WriteLine("Finsh")
                    Me.Close()
                End If
                If cmdArgs(2) = "uninstall" Then
                    uninstall()
                End If

            End If

        End If




        Dll()


        'If Today.Year <= 2016 Then
        '    If Today.Month <= 6 Then
        '        If Today.Day <= 18 Then
        '            MessageBox.Show("Please Check the date and time in your computer", "", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1)
        '            End
        '        End If
        '    End If
        'End If

        'If Today.Year >= 2017 Then
        '    If Today.Month >= 1 Then
        '        If Today.Day >= 1 Then
        '            MessageBox.Show("Copy Of the program is Very old ask the developer to get a new version" & vbLf & "Ask the developer   (www.AmeerImad.ml)", "Copy is old", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1)
        '            Process.Start("http://www.amiremad.blogspot.com")
        '            End
        '        End If
        '    End If
        'End If





        Dim adminLink As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) + "\AEData\FilePermissions(AE)"

        If My.Computer.FileSystem.FileExists(adminLink) = False Then
            Me.Opacity = 0
            Me.ShowInTaskbar = False
            Form2.Show()
        Else
            Bdel()
            Language()
        End If
    End Sub

    'شريط اختيار اللغه
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Language()
    End Sub

    'زر حفظ اللغه
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click

        Dim Adminlink3 As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) + "\AEData\FilePermissions(AE)"

        Dim Fos3 As Object = CreateObject("Scripting.FileSystemObject")
        Dim AE3 As Object = Fos3.CreateTextFile(Adminlink3)
        AE3.writeline("[AmirEmad*AE*]")

        If ComboBox1.Text = "<Default>" Then
            AE3.WriteLine("1")
        ElseIf ComboBox1.Text = "English" Then
            AE3.WriteLine("1")
        ElseIf ComboBox1.Text = "Arabic" Then
            AE3.WriteLine("2")
        End If

        AE3.Close()


    End Sub

    'زر التنفيذ المباشر 
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ((TextBox1.Text = "" And TextBox2.Text = "") And TextBox3.Text = "") = False Then
            ' تنفيذ الأوامر مباشرة (يدعم المسارات العربية والفراغات)
            Cmd()
            Bar()
            RunLines(New String() {f1, f2, f3})
        End If
    End Sub

    'زر حفظ على هيئه سكربت
    'Private Sub SavetoScript_Click(sender As Object, e As EventArgs) Handles SavetoScript.Click
    '    If ((TextBox1.Text = "" And TextBox2.Text = "") And TextBox3.Text = "") = False Then
    '        i += 1
    '        Dim SaveFileDialog1 As New SaveFileDialog
    '        SaveFileDialog1.Title = "Save File..."
    '        SaveFileDialog1.Filter = "All Files|*.*"
    '        SaveFileDialog1.FileName = "AE" & i
    '        SaveFileDialog1.ShowDialog()
    '        Dim CmdLinkFinsh As String = SaveFileDialog1.FileName & ".bat"
    '        '////////////////////////////////////////////////////////
    '        Bar()
    '        'Write       كتابه سكربة التطبيق المباشر يعمل مو الغير مباشر كذالك   

    '        Dim Fso5 As Object = CreateObject("Scripting.FileSystemObject")      ' ^
    '        Dim Cmda As Object = Fso5.CreateTextFile(CmdLinkFinsh)               ' |
    '        Cmd()   ' انتقال الى سكربت انشاء كود الدوز                       ' |
    '        '=====================================                               ' |
    '        If f1 <> "" Then                                                     ' |
    '            Cmda.WriteLine(f1)                                               ' |
    '        End If                                                               ' |
    '        '=====================================                               ' |
    '        If f2 <> "" Then                                                     ' |
    '            Cmda.WriteLine(f2)                                               ' |  
    '        End If                                                               ' |
    '        '=====================================                               ' |
    '        If f3 <> "" Then                                                     ' |
    '            Cmda.WriteLine(f3)                                               ' |
    '        End If                                                               ' |
    '        '=====================================                               ' |                                                                  ' |
    '        Cmda.Close()                                                         ' |
    '        'نهاية سكربت تطبيق المباشر او الغير مباشر   -----------------------
    '    End If
    'End Sub

    'ازرار تحديد مواقع الملفات 
    Private Sub B1_Click(sender As Object, e As EventArgs) Handles B1.Click
        Dim OpenFileDialog1 As New OpenFileDialog
        OpenFileDialog1.Title = "Open File..."
        OpenFileDialog1.Multiselect = False
        OpenFileDialog1.Filter = "All Files|*.*"
        OpenFileDialog1.ShowDialog()
        TextBox1.Text = OpenFileDialog1.FileName
    End Sub
    Private Sub B2_Click(sender As Object, e As EventArgs) Handles B2.Click
        Dim OpenFileDialog1 As New OpenFileDialog
        OpenFileDialog1.Title = "Open File..."
        OpenFileDialog1.Multiselect = False
        OpenFileDialog1.Filter = "All Files|*.*"
        OpenFileDialog1.ShowDialog()
        TextBox2.Text = OpenFileDialog1.FileName
    End Sub
    Private Sub B3_Click(sender As Object, e As EventArgs) Handles B3.Click
        Dim OpenFileDialog1 As New OpenFileDialog
        OpenFileDialog1.Title = "Open File..."
        OpenFileDialog1.Multiselect = False
        OpenFileDialog1.Filter = "All Files|*.*"
        OpenFileDialog1.ShowDialog()
        TextBox3.Text = OpenFileDialog1.FileName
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

    'زر الاباوت
    Private Sub AboutToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles AboutToolStripMenuItem1.Click
        HelpNew.ShowDialog()
    End Sub

    'زر الهيلب
    Private Sub Form1_HelpButtonClicked(sender As Object, e As System.ComponentModel.CancelEventArgs) Handles MyBase.HelpButtonClicked
        Process.Start("https://www.facebook.com/profile.php?id=100006296051500")
    End Sub

    'زر النيو
    Private Sub NewToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles NewToolStripMenuItem1.Click
        r1.Checked = False
        r2.Checked = False
        '====
        a1.Checked = False
        a2.Checked = False
        '====
        s1.Checked = False
        s2.Checked = False
        '====
        h1.Checked = False
        h2.Checked = False
        '===========
        TextBox1.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        '===========
        f1 = ""
        f2 = ""
        f3 = ""
        Dim i As Integer = 0
    End Sub

    'زر الاغلاق
    Private Sub ExitToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem1.Click
        End
    End Sub

    'حفظ الى سكربت من شريط القوائم
    Private Sub SaveToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SaveToolStripMenuItem1.Click
        If ((TextBox1.Text = "" And TextBox2.Text = "") And TextBox3.Text = "") = False Then
            i += 1
            Dim SaveFileDialog1 As New SaveFileDialog
            SaveFileDialog1.Title = "Save File..."
            SaveFileDialog1.Filter = "All Files|*.*"
            SaveFileDialog1.FileName = "AE" & i
            Dim s As String = SaveFileDialog1.ShowDialog()
            Dim CmdLinkFinsh As String = SaveFileDialog1.FileName & ".bat"
            '////////////////////////////////////////////////////////
            If s = "1" Then
                Bar()
                'Write       كتابه سكربة التطبيق المباشر يعمل مو الغير مباشر كذالك   

                ' حفظ السكربت بترميز UTF-8 مع chcp 65001 حتى تعمل المسارات العربية
                Cmd()
                Dim script As New List(Of String)
                script.Add("@echo off")
                script.Add("chcp 65001 >nul")
                For Each line As String In New String() {f1, f2, f3}
                    If line <> "" Then script.Add(line)
                Next
                System.IO.File.WriteAllLines(CmdLinkFinsh, script.ToArray(), New System.Text.UTF8Encoding(False))
                'نهاية سكربت تطبيق المباشر او الغير مباشر   -----------------------
            End If
        Else
            MsgBox("Please Choose File")
        End If
    End Sub

    'تنفيذالبرنامج مباشر من شريط القوائم

    'Private Sub SaveAsToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles SaveAsToolStripMenuItem1.Click
    '    If ((TextBox1.Text = "" And TextBox2.Text = "") And TextBox3.Text = "") = False Then
    '        Dim CmdLink As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) & "\AEData\AE.cmd"


    '        'Write       كتابه سكربة التطبيق المباشر يعمل مو الغير مباشر كذالك   

    '        Dim Fso4 As Object = CreateObject("Scripting.FileSystemObject")      ' ^
    '        Dim CmdS As Object = Fso4.CreateTextFile(CmdLink)                    ' |
    '        Cmd()   ' انتقال الى سكربت انشاء كود الدوز                       ' |
    '        '=====================================                               ' |
    '        If f1 <> "" Then                                                     ' |
    '            CmdS.WriteLine(f1)                                               ' |
    '        End If                                                               ' |
    '        '=====================================                               ' |
    '        If f2 <> "" Then                                                     ' |
    '            CmdS.WriteLine(f2)                                               ' |  
    '        End If                                                               ' |
    '        '=====================================                               ' |
    '        If f3 <> "" Then                                                     ' |
    '            CmdS.WriteLine(f3)                                               ' |
    '        End If                                                               ' |
    '        '=====================================                               ' |
    '        CmdS.Close()                                                         ' |
    '        'نهاية سكربت تطبيق المباشر او الغير مباشر   -----------------------

    '        Bar()
    '        Dim pr = Process.Start(CmdLink)
    '        pr.WaitForExit()
    '        Dim del As Object = CreateObject("Scripting.FileSystemObject")
    '        del.DeleteFile(CmdLink)

    '    End If
    'End Sub

    'زر عن البرنامج
    Private Sub IndexToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles IndexToolStripMenuItem1.Click
        Form2.ShowDialog()
    End Sub






    Private Sub ChooseBackColorToolStripMenuItem_Click(sender As Object, e As EventArgs)
        ColorDialog1.ShowDialog()
        Me.BackColor = ColorDialog1.Color
    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        Process.Start("http://www.AmeerImad.com")
    End Sub





    Private Sub MoseShoriToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MoseShoriToolStripMenuItem.Click
        Form3.ShowDialog()
    End Sub

    Private Sub LinkLabel2_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Process.Start("http://www.AmeerImad.com")
    End Sub
End Class

