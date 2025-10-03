'Andrew Stein
'9/16/2022
'The purpose of this program is to count the amount of vowels and constants there are in a word the user enters. 
Option Strict On
Public Class Form1
    Private Sub btnGO_Click(sender As Object, e As EventArgs) Handles btnGO.Click
        Dim strUsersWord As String
        Dim intlength As Integer
        Dim intnumberofconstants As Integer
        Dim intnumberofvowels As Integer
        Dim chrcurrentletter As Char

        Try
            strUsersWord = txtInputWord.Text
            strUsersWord = strUsersWord.Trim
            intlength = strUsersWord.Length
            strUsersWord = strUsersWord.ToLower

            For intcounter = 1 To intlength
                chrcurrentletter = Convert.ToChar(strUsersWord.Substring(intcounter - 1, 1))

                Select Case chrcurrentletter
                    Case = Convert.ToChar("a")
                        intnumberofvowels += 1
                    Case = Convert.ToChar("e")
                        intnumberofvowels += 1
                    Case = Convert.ToChar("i")
                        intnumberofvowels += 1
                    Case = Convert.ToChar("o")
                        intnumberofvowels += 1
                    Case = Convert.ToChar("u")
                        intnumberofvowels += 1
                    Case = Convert.ToChar("y")
                        If radcounty.Checked Then
                            intnumberofvowels += 1
                        Else
                            intnumberofconstants += 1
                        End If
                    Case Else
                        intnumberofconstants += 1
                End Select
            Next
        Catch Exception As OverflowException
            MsgBox("something has gone wrong with the program, please make sure your numbers aren't to large")
        Catch Exception As FormatException
            MsgBox("something has gone wrong with the program, please make sure your data is valid")
        Catch Exception As SystemException
            MsgBox("something has gone wrong with the program")
        End Try

        lblnumberofvowels.Text = ("There are " & intnumberofvowels.ToString & " vowels in your word")
        lblnumberofconstants.Text = ("There are " & intnumberofconstants.ToString & " consonants in your word")
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        lblnumberofconstants.Text = ""
        lblnumberofvowels.Text = ""
        txtInputWord.Clear()
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Close()
    End Sub
End Class
'Input -
'Andrew

'Output-
'Vowels - 2
'Constants - 4

'Input - 
'Malachi

'Output-
'Vowels - 3
'Constants - 4
