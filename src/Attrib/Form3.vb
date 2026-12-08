Public Class Form3


    'زر اضافه اختصار الماوس
    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton1.CheckedChanged
        If (My.Computer.Registry.ClassesRoot.OpenSubKey("Directory\Background\shell\AE")) Is Nothing Then
            'تحديد ظهور الازرار
            'DeleteShortcut.Enabled = True
            'CreateShortcutToolStripMenuItem.Enabled = False
            'الوصول الى ملف الProgramFiles
            Dim Linksystem As String = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\FilePermissions"
            'انشاء المجلد الذي وصلنا اليه
            My.Computer.FileSystem.CreateDirectory(Linksystem)


            'الحصول على مسار البرنامج من اجل الحصول على اسمه واستنساخه
            Dim Prolink As String = System.Environment.GetCommandLineArgs()(0)
            'استخراج اسم البرنامج من المسار السابق
            Dim ProName As String = System.IO.Path.GetFileName(Prolink)

            'نسخ الملفات الخاصه بالبرنامج
            If My.Computer.FileSystem.FileExists(Linksystem + "\FilePermissions(AE).exe") = False Then
                My.Computer.FileSystem.CopyFile(ProName, Linksystem + "\FilePermissions(AE).exe")
            End If
            If My.Computer.FileSystem.FileExists(Linksystem + "\lang-1031.dll") = False Then
                My.Computer.FileSystem.CopyFile("lang-1031.dll", Linksystem + "\lang-1031.dll")
            End If



            'انشاء اختصار
            Dim Namepro As String = "File Permissions" 'اسم الاختصار
            Dim iconpro As String = Linksystem + "\FilePermissions(AE).exe" 'ايقونه الاختصار
            Dim linkpro As String = Linksystem + "\FilePermissions(AE).exe" 'مكان حفظ البرنامج
            My.Computer.Registry.ClassesRoot.CreateSubKey("Directory\Background\shell\AE\command")
            'لتعين الايقونه
            My.Computer.Registry.SetValue("HKEY_CLASSES_ROOT\Directory\Background\shell\AE",
              "Icon", iconpro, Microsoft.Win32.RegistryValueKind.ExpandString)
            'لتعين الاسم
            My.Computer.Registry.SetValue("HKEY_CLASSES_ROOT\Directory\Background\shell\AE",
              "MUIVerb", Namepro, Microsoft.Win32.RegistryValueKind.String)
            'لتعين مسار البرنامج
            My.Computer.Registry.SetValue("HKEY_CLASSES_ROOT\Directory\Background\shell\AE\command", "", linkpro)
        End If
    End Sub

    'زر حذف اختصار الماوس
    Private Sub RadioButton2_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton2.CheckedChanged
        If (My.Computer.Registry.ClassesRoot.OpenSubKey("Directory\Background\shell\AE")) Is Nothing = False Then
            'تحديد ظهور الازرار
            'DeleteShortcut.Enabled = False
            'CreateShortcutToolStripMenuItem.Enabled = True
            'حذف الاختصار
            My.Computer.Registry.ClassesRoot.DeleteSubKeyTree("Directory\Background\shell\AE")
        End If
    End Sub





    'زر اضافه اختصار الماوس
    Private Sub RadioButton4_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton4.CheckedChanged
        If (My.Computer.Registry.ClassesRoot.OpenSubKey("*\shell\AE")) Is Nothing Then
            'تحديد ظهور الازرار
            ' DeleteShortcut.Enabled = True
            ' CreateShortcutToolStripMenuItem.Enabled = False

            'الوصول الى ملف الProgramFiles
            Dim Linksystem As String = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles) + "\FilePermissions"
            'انشاء المجلد الذي وصلنا اليه
            My.Computer.FileSystem.CreateDirectory(Linksystem)


            'الحصول على مسار البرنامج من اجل الحصول على اسمه واستنساخه
            Dim Prolink As String = System.Environment.GetCommandLineArgs()(0)
            'استخراج اسم البرنامج من المسار السابق
            Dim ProName As String = System.IO.Path.GetFileName(Prolink)

            'نسخ الملفات الخاصه بالبرنامج
            If My.Computer.FileSystem.FileExists(Linksystem + "\FilePermissions(AE).exe") = False Then
                My.Computer.FileSystem.CopyFile(ProName, Linksystem + "\FilePermissions(AE).exe")
            End If
            If My.Computer.FileSystem.FileExists(Linksystem + "\lang-1031.dll") = False Then
                My.Computer.FileSystem.CopyFile("lang-1031.dll", Linksystem + "\lang-1031.dll")
            End If



            'انشاء اختصار
            Dim Namepro As String = "File Permissions" 'اسم الاختصار
            Dim iconpro As String = Linksystem + "\FilePermissions(AE).exe" 'ايقونه الاختصار
            Dim linkpro As String = Linksystem + "\FilePermissions(AE).exe" 'مكان حفظ البرنامج
            My.Computer.Registry.ClassesRoot.CreateSubKey("*\shell\AE\command")
            'لتعين الايقونه
            My.Computer.Registry.SetValue("HKEY_CLASSES_ROOT\*\shell\AE",
              "Icon", iconpro, Microsoft.Win32.RegistryValueKind.ExpandString)
            'لتعين الاسم
            My.Computer.Registry.SetValue("HKEY_CLASSES_ROOT\*\shell\AE",
              "MUIVerb", Namepro, Microsoft.Win32.RegistryValueKind.String)
            'لتعين مسار البرنامج
            My.Computer.Registry.SetValue("HKEY_CLASSES_ROOT\*\shell\AE\command", "", """" & linkpro & """" & " " & """%1""")





            'لتعين الايقونه
            My.Computer.Registry.SetValue("HKEY_CLASSES_ROOT\Directory\shell\AE",
              "Icon", iconpro, Microsoft.Win32.RegistryValueKind.ExpandString)
            'لتعين الاسم
            My.Computer.Registry.SetValue("HKEY_CLASSES_ROOT\Directory\shell\AE",
              "MUIVerb", Namepro, Microsoft.Win32.RegistryValueKind.String)
            'لتعين مسار البرنامج
            My.Computer.Registry.SetValue("HKEY_CLASSES_ROOT\Directory\shell\AE\command", "", """" & linkpro & """" & " " & """%1""")


        End If
    End Sub

    'زر حذف اختصار الماوس
    Private Sub RadioButton3_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButton3.CheckedChanged
        If (My.Computer.Registry.ClassesRoot.OpenSubKey("*\shell\AE")) Is Nothing = False Then
            'تحديد ظهور الازرار
            'DeleteShortcut.Enabled = False
            'CreateShortcutToolStripMenuItem.Enabled = True
            'حذف الاختصار
            My.Computer.Registry.ClassesRoot.DeleteSubKeyTree("*\shell\AE")
            My.Computer.Registry.ClassesRoot.DeleteSubKeyTree("Directory\shell\AE")
        End If
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'لفحص مفتاح الريجستري هل موجود ام لا
        If (My.Computer.Registry.ClassesRoot.OpenSubKey("Directory\Background\shell\AE")) Is Nothing Then
            RadioButton2.Checked = True
        Else
            RadioButton1.Checked = True

        End If

        If (My.Computer.Registry.ClassesRoot.OpenSubKey("*\shell\AE")) Is Nothing Then
            RadioButton3.Checked = True
        Else
            RadioButton4.Checked = True

        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

End Class