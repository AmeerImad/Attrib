Public Class Form2
    Sub g()
        'لمعلمومات المطور
        'Dim Pro As String = System.Environment.GetCommandLineArgs()(0)
        'Dim ProName As String = System.IO.Path.GetDirectoryName(Pro)
        'Dim a As New System.IO.StreamReader(ProName + "\lang-1031.dll")
        'a.ReadLine()
        'a.ReadLine()
        'Label3.Text = a.ReadLine
        'a.Close()
    End Sub  'سكربت استعاده المحفوظ

    'زر الانتقال الى فورم اللغة
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Me.Close()


        Dim adminLink As String = (Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)) + "\AEData\Attrib(AE)"

        If My.Computer.FileSystem.FileExists(adminLink) = False Then

            Attrib.ShowInTaskbar = True
            Attrib.Show()
        End If

    End Sub

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        g()
        Attrib.ShowInTaskbar = False
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click
        Process.Start("http://www.AmeerImad.com")
    End Sub
End Class