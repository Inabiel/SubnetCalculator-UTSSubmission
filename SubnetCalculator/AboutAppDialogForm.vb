Imports System.Diagnostics
Public Class AboutAppDialogForm

    Private Sub AboutApp_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ClickableGithubLink_Click(sender As Object, e As EventArgs) Handles ClickableGithubLink.Click
        Dim githubUrl As String = "https://github.com/Inabiel"

        Try
            Dim psi As New ProcessStartInfo With {
                .FileName = githubUrl,
                .UseShellExecute = True
            }
            Process.Start(psi)
        Catch ex As Exception
            MessageBox.Show("Could not open GitHub link: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class