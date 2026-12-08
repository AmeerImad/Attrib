Public NotInheritable Class HelpNew

    Sub ge()
        'لمعلمومات المطور
        Dim Pro As String = System.Environment.GetCommandLineArgs()(0)
        Dim ProName As String = System.IO.Path.GetDirectoryName(Pro)
        Dim r As New System.IO.StreamReader(ProName + "\lang-1031.dll")
        r.ReadLine()
        Label9.Text = r.ReadLine

        r.Close()
    End Sub  'سكربت استعاده المحفوظ


    'زر الاغلاق
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    'الفورم عند الاقلاع
    Private Sub Help_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label8.Text = Environment.MachineName
        ge()

    End Sub

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Process.Start("http://www.AmeerImad.com")
    End Sub

End Class
